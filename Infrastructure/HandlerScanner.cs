using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BabyQueen.Infrastructure
{
    public static class HandlerScanner
    {
        private static List<Type>? _discoveredHandlers;

        public static IServiceCollection AddHandlers(this IServiceCollection services)
        {
            _discoveredHandlers = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => !t.IsAbstract && 
                            (typeof(WsHandler).IsAssignableFrom(t) || typeof(RestHandler).IsAssignableFrom(t)) && 
                            t.GetCustomAttribute<PathAttribute>() != null)
                .ToList();

            foreach (var handlerType in _discoveredHandlers)
            {
                services.AddScoped(handlerType);
            }

            return services;
        }

        public static IEndpointRouteBuilder MapHandlers(this IEndpointRouteBuilder endpoints)
        {
            if (_discoveredHandlers == null)
            {
                throw new InvalidOperationException("AddHandlers() must be called before MapHandlers().");
            }

            foreach (var handlerType in _discoveredHandlers)
            {
                var pathAttr = handlerType.GetCustomAttribute<PathAttribute>()!;
                var basePath = pathAttr.Template.Trim('/');

                if (typeof(WsHandler).IsAssignableFrom(handlerType))
                {
                    MapWsHandler(endpoints, handlerType, basePath);
                }
                else if (typeof(RestHandler).IsAssignableFrom(handlerType))
                {
                    MapRestHandler(endpoints, handlerType, basePath);
                }
            }

            return endpoints;
        }

        private static void MapWsHandler(IEndpointRouteBuilder endpoints, Type handlerType, string basePath)
        {
            var fullPath = $"/{basePath}/ws";
            
            var mapHubMethod = typeof(HubEndpointRouteBuilderExtensions)
                .GetMethods()
                .First(m => m.Name == "MapHub" && m.IsGenericMethod && m.GetParameters().Length == 2)
                .MakeGenericMethod(handlerType);

            var routeBuilder = (IEndpointConventionBuilder)mapHubMethod.Invoke(null, new object[] { endpoints, fullPath })!;

            ApplyHandshakeSecurity(routeBuilder, handlerType);
            ApplyAuthorization(routeBuilder, handlerType, null);
        }

        private static void ApplyHandshakeSecurity(IEndpointConventionBuilder builder, Type handlerType)
        {
            // Professional Handshake Security: If an AuthGuard is used at the class level,
            // we MUST enforce authorization at the endpoint level to protect the connection.
            var hasAuthGuard = handlerType.GetCustomAttributes<UseMiddlewareAttribute>()
                .Any(a => a.MiddlewareType == typeof(Middleware.AuthGuard));

            if (hasAuthGuard)
            {
                builder.RequireAuthorization();
            }
        }

        private static void MapRestHandler(IEndpointRouteBuilder endpoints, Type handlerType, string basePath)
        {
            var methods = handlerType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(m => m.GetCustomAttribute<HttpVerbAttribute>() != null);

            foreach (var method in methods)
            {
                var verbAttr = method.GetCustomAttribute<HttpVerbAttribute>()!;
                var subPath = verbAttr.Template.Trim('/');
                var fullPath = string.IsNullOrEmpty(subPath) ? $"/{basePath}" : $"/{basePath}/{subPath}";

                var routeBuilder = (RouteHandlerBuilder)endpoints.MapMethods(fullPath, new[] { verbAttr.Verb }, async (HttpContext context) =>
                {
                    var handler = context.RequestServices.GetRequiredService(handlerType);
                    
                    if (handler is RestHandler restHandler)
                    {
                        restHandler.HttpContext = context;
                    }
                    
                    var parameters = method.GetParameters();
                    var args = new object?[parameters.Length];

                    for (int i = 0; i < parameters.Length; i++)
                    {
                        var param = parameters[i];
                        
                        // 1. Check Route Values
                        if (context.Request.RouteValues.TryGetValue(param.Name!, out var routeVal))
                        {
                            args[i] = Convert.ChangeType(routeVal, param.ParameterType);
                        }
                        // 2. Check Query String
                        else if (context.Request.Query.TryGetValue(param.Name!, out var queryVal))
                        {
                            args[i] = Convert.ChangeType(queryVal.ToString(), param.ParameterType);
                        }
                        // 3. Check JSON Body (if it's a class and not a primitive)
                        else if (!param.ParameterType.IsPrimitive && param.ParameterType != typeof(string))
                        {
                            try 
                            {
                                args[i] = await context.Request.ReadFromJsonAsync(param.ParameterType);
                            }
                            catch { /* Body might be empty or invalid, handled by validation later */ }
                        }
                        // 4. Fallback (e.g. FromServices via DI)
                        else 
                        {
                            args[i] = context.RequestServices.GetService(param.ParameterType);
                        }
                    }

                    var result = method.Invoke(handler, args);
                    await WriteResponseAsync(context, result);
                });

                // Add metadata for debugging/identification
                routeBuilder
                    .WithTags(handlerType.Name.Replace("Handler", ""))
                    .WithName($"{handlerType.Name}_{method.Name}");
                
                var returnType = method.ReturnType;
                if (returnType.IsGenericType && returnType.GetGenericTypeDefinition() == typeof(Task<>))
                {
                    returnType = returnType.GetGenericArguments()[0];
                }
                
                if (returnType != typeof(void) && returnType != typeof(Task))
                {
                    routeBuilder.Produces(200, returnType);
                }

                ApplyMiddleware(routeBuilder, handlerType, method);
                ApplyAuthorization(routeBuilder, handlerType, method);
            }
        }

        private static void ApplyMiddleware(IEndpointConventionBuilder builder, Type handlerType, MethodInfo method)
        {
            var middlewareAttrs = new List<UseMiddlewareAttribute>();
            middlewareAttrs.AddRange(handlerType.GetCustomAttributes<UseMiddlewareAttribute>());
            middlewareAttrs.AddRange(method.GetCustomAttributes<UseMiddlewareAttribute>());

            foreach (var attr in middlewareAttrs)
            {
                // We use reflection to call the generic .AddEndpointFilter<T>() method
                var methodInfo = typeof(EndpointFilterExtensions)
                    .GetMethods()
                    .FirstOrDefault(m => m.Name == "AddEndpointFilter" && m.IsGenericMethod && m.GetParameters().Length == 1);

                if (methodInfo != null)
                {
                    var genericMethod = methodInfo.MakeGenericMethod(attr.MiddlewareType);
                    genericMethod.Invoke(null, new object[] { builder });
                }
            }
        }

        private static void ApplyAuthorization(IEndpointConventionBuilder builder, Type handlerType, MethodInfo? method)
        {
            var authAttrs = new List<AuthorizeHandlerAttribute>();
            authAttrs.AddRange(handlerType.GetCustomAttributes<AuthorizeHandlerAttribute>());
            if (method != null) authAttrs.AddRange(method.GetCustomAttributes<AuthorizeHandlerAttribute>());

            if (authAttrs.Any())
            {
                var policies = authAttrs.Select(a => a.Policy).Where(p => !string.IsNullOrEmpty(p)).ToArray();
                if (policies.Length > 0)
                {
                    builder.RequireAuthorization(policies);
                }
                else
                {
                    builder.RequireAuthorization();
                }
            }
        }

        private static async Task WriteResponseAsync(HttpContext context, object? result)
        {
            if (result == null) return;

            // Handle Async Tasks
            if (result is Task task)
            {
                await task;
                var property = task.GetType().GetProperty("Result");
                if (property == null) return;
                result = property.GetValue(task);
            }

            if (result == null) return;

            // 1. Check for Binary Serialization (Content Negotiation)
            if (result is IBabyQueenSerializable serializable)
            {
                var acceptHeaders = context.Request.Headers.Accept.ToString();
                if (acceptHeaders.Contains(serializable.ContentType, StringComparison.OrdinalIgnoreCase))
                {
                    context.Response.ContentType = serializable.ContentType;
                    await context.Response.Body.WriteAsync(serializable.Serialize());
                    return;
                }
            }

            // 2. Default: JSON Serialization
            await context.Response.WriteAsJsonAsync(result);
        }
    }
}

using Microsoft.AspNetCore.SignalR;
using System.Reflection;
using System.Text.Json;
using BabyQueen.CAL;

namespace BabyQueen.Infrastructure
{
    /// <summary>
    /// Base class for all WebSocket handlers (SignalR Hubs).
    /// Implements a standardized "Execution Engine" for robust command dispatching.
    /// </summary>
    public abstract class WsHandler : Hub
    {
        /// <summary>
        /// Unified Entry Point for all WebSocket commands.
        /// Clients send: { "cmd": "method_name", "argsv": [val1, val2] }
        /// </summary>
        public async Task<WsResponse> Call(WsRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Cmd))
                    return WsResponse.Error(400, "Command (cmd) is required.");

                // 1. Find the method in the current Hub
                var method = GetType().GetMethod(request.Cmd, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

                if (method == null || method.DeclaringType == typeof(Hub) || method.DeclaringType == typeof(WsHandler))
                    return WsResponse.Error(404, $"Command '{request.Cmd}' not found.");

                // 2. Validate argument count
                var parameters = method.GetParameters();
                var incomingArgs = request.Argsv ?? System.Array.Empty<object>();

                if (parameters.Length != incomingArgs.Length)
                {
                    return WsResponse.Error(400, $"Argument count mismatch. Expected {parameters.Length}, got {incomingArgs.Length}.");
                }

                // 3. Convert arguments with type safety
                var convertedArgs = new object?[parameters.Length];
                for (int i = 0; i < parameters.Length; i++)
                {
                    try
                    {
                        var arg = incomingArgs[i];
                        if (arg == null)
                        {
                            convertedArgs[i] = null;
                            continue;
                        }

                        // If it's a JsonElement (typical for SignalR with object[]), we must deserialize it
                        if (arg is JsonElement element)
                        {
                            convertedArgs[i] = JsonSerializer.Deserialize(element.GetRawText(), parameters[i].ParameterType, new JsonSerializerOptions 
                            { 
                                PropertyNameCaseInsensitive = true 
                            });
                        }
                        else
                        {
                            // Try direct conversion for primitive types
                            convertedArgs[i] = Convert.ChangeType(arg, parameters[i].ParameterType);
                        }
                    }
                    catch (Exception ex)
                    {
                        return WsResponse.Error(400, $"Parameter type mismatch for '{parameters[i].Name}': {ex.Message}");
                    }
                }

                // 4. Invoke the method
                var result = method.Invoke(this, convertedArgs);

                // 5. Handle Async vs Sync results
                object? finalData = null;
                if (result is Task task)
                {
                    await task;
                    var resultProperty = task.GetType().GetProperty("Result");
                    finalData = resultProperty?.GetValue(task);
                }
                else
                {
                    finalData = result;
                }

                return WsResponse.Success(finalData);
            }
            catch (TargetInvocationException ex)
            {
                return WsResponse.Error(500, $"Execution Error: {ex.InnerException?.Message ?? ex.Message}");
            }
            catch (Exception ex)
            {
                return WsResponse.Error(500, $"System Error: {ex.Message}");
            }
        }
    }
}

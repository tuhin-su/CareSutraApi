using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using BabyQueen.CAL;
using Microsoft.Extensions.Logging;

namespace BabyQueen.Middleware
{
    /// <summary>
    /// A professional Global Exception Handler that ensures the API always returns 
    /// a standardized JSON response even during high-severity failures.
    /// </summary>
    public class GlobalExceptionHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(RequestDelegate next, ILogger<GlobalExceptionHandler> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred during request execution.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            
            // Industrial Secret: Don't reveal full stack traces to the public in production.
            // We use the BabyQueen.CAL.WsResponse for consistency.
            var response = new WsResponse
            {
                Status = 500,
                Msg = "Internal Server Error. Please contact support.",
                Data = new { detail = exception.Message } // In strict prod, you might remove 'detail'
            };

            context.Response.StatusCode = 500;
            return context.Response.WriteAsJsonAsync(response);
        }
    }
}

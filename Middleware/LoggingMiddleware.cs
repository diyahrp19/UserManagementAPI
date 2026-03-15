using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace UserManagementAPI.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;
            var timestamp = DateTime.UtcNow;

            await _next(context);

            var response = context.Response;
            _logger.LogInformation("Request: {method} {path} | Response: {statusCode} | Timestamp: {timestamp}",
                request.Method, request.Path, response.StatusCode, timestamp);
        }
    }
}

namespace BSUIR_Tsepkov.UI.Middleware
{
    /// <summary>
    /// Записывает в журнал запросы, ответ на которые имеет код, отличный от 2xx
    /// </summary>
    public class LogMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LogMiddleware> _logger;

        public LogMiddleware(RequestDelegate next, ILogger<LogMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            await _next(context);

            var code = context.Response.StatusCode;
            if (code < 200 || code >= 300)
            {
                _logger.LogInformation("---> request {Method} {Url} returns {StatusCode}",
                    context.Request.Method,
                    $"{context.Request.Path}{context.Request.QueryString}",
                    code);
            }
        }
    }

    public static class LogMiddlewareExtensions
    {
        public static IApplicationBuilder UseLogMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<LogMiddleware>();
        }
    }
}

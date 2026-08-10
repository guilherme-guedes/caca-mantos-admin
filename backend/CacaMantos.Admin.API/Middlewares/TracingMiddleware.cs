namespace CacaMantos.Admin.API.Middlewares
{
    public sealed class TracingMiddleware(RequestDelegate next)
    {
        private const string CorrelationHeader = "X-Correlation-Id";

        public async Task InvokeAsync(HttpContext context)
        {
            string? correlationId = context.Request.Headers[CorrelationHeader].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(correlationId))
                correlationId = Guid.NewGuid().ToString();

            context.Response.OnStarting(() =>
            {
                context.Response.Headers[CorrelationHeader] = correlationId;
                return Task.CompletedTask;
            });

            using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
            using (Serilog.Context.LogContext.PushProperty("RequestId", context.TraceIdentifier))
            {
                await next(context);
            }
        }
    }
}

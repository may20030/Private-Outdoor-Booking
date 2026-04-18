namespace QuickBookApp.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Method == "POST")
            {
                var path = context.Request.Path;
                var time = DateTime.Now;

                Console.WriteLine($"[POST] Request to {path} at {time}");
            }

            await _next(context);
        }
    }
}

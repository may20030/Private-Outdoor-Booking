namespace QuickBookApp.Middleware
{
    public class SmartIpBlockMiddleware
    {
        private readonly RequestDelegate _next;

        public static readonly Dictionary<string, int> BlockedIps = new();
        public static readonly Dictionary<string, int> AttemptCounts = new();
        private const int MaxAttemptsBeforeBlock = 3; 

        public SmartIpBlockMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var ip = context.Connection.RemoteIpAddress?.ToString();
            if (string.IsNullOrEmpty(ip))
            {
                await _next(context);
                return;
            }

            if (BlockedIps.ContainsKey(ip))
            {
                context.Response.StatusCode = 429;
                await context.Response.WriteAsync("Your IP is blocked due to repeated failed booking attempts.");
                return;
            }

            await _next(context);
        }

        public static void RegisterAttempt(string ip)
        {
            if (!AttemptCounts.ContainsKey(ip))
                AttemptCounts[ip] = 0;

            AttemptCounts[ip]++;

            if (AttemptCounts[ip] >= MaxAttemptsBeforeBlock)
            {
                BlockedIps[ip] = 1;
                Console.WriteLine($"[IP Block] {ip} has been blocked after {AttemptCounts[ip]} failed booking attempts.");
            }
        }
    }
}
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
            var path = context.Request.Path.Value;
            bool isStaticFile = path.StartsWith("/css")
                     || path.StartsWith("/js")
                     || path.StartsWith("/lib")
                     || path.StartsWith("/images")
                     || path.Contains("favicon.ico");

            if (isStaticFile)
            {
                await _next(context);
                return; 
            }
          

            Console.WriteLine("===== Incoming Request =====");
            Console.WriteLine($"Path: {context.Request.Path}");
            Console.WriteLine($"Method: {context.Request.Method}");
            Console.WriteLine($"Time: {DateTime.Now}");

            await _next(context);

            Console.WriteLine("===== Outgoing Response =====");
            Console.WriteLine($"Status Code: {context.Response.StatusCode}");
            Console.WriteLine($"Time: {DateTime.Now}");

            Console.WriteLine("============================");
        }
    }
}

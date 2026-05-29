namespace StudentAPIDemo.Middleware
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
            string logFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Logs");

            if(!Directory.Exists(logFolderPath))
            {
                Directory.CreateDirectory(logFolderPath);
            }

            string fileName = $"{DateTime.Now:yyyy-MM-dd}.txt";

            string logFilePath = Path.Combine(logFolderPath, fileName);

            string logMessage =
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n" +
                $"Request Method: {context.Request.Method}\n" +
                $"Request Path: {context.Request.Path}\n";

            await _next(context);

            logMessage +=
                $"Status Code: {context.Response.StatusCode}\n" +
                $"----------------------------------------\n";

            await File.AppendAllTextAsync(logFilePath, logMessage);
        }
    }
}

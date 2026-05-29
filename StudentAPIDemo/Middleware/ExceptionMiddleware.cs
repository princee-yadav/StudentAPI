using System.Net;
using System.Text.Json;

namespace StudentAPIDemo.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                string logFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Logs");

                if (!Directory.Exists(logFolderPath))
                {
                    Directory.CreateDirectory(logFolderPath);
                }

                string fileName = $"{DateTime.Now:yyyy-MM-dd}.txt";

                string logFilePath = Path.Combine(logFolderPath, fileName);

                string errorMessage =
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n" +
                    $"EXCEPTION OCCURRED\n" +
                    $"Message: {ex.Message}\n" +
                    $"StackTrace: {ex.StackTrace}\n" +
                    $"--------------------------------------------------\n";

                await File.AppendAllTextAsync(logFilePath, errorMessage);

                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var result = JsonSerializer.Serialize(
            new
            {
                StatusCode = context.Response.StatusCode,
                Message = "Something went wrong.",
                Details = ex.Message
            });

            return context.Response.WriteAsync(result);
        }
    }
}

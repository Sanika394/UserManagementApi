using System.Text.Json;

namespace UserManagementAPI.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception)
            {
                    context.Response.ContentType = "application/json";
                    context.Response.StatusCode = 500;
                    
                    var response = JsonSerializer.Serialize(new { message = "Internal server error" });
                    await context.Response.WriteAsync(response);
            }
        }
    }
}

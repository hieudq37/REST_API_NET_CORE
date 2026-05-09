using System.Net;
using System.Text.Json;

namespace Learn_.Net.Middlewares
{
    public class ExceptionMiddleware
    {
        //chạy bc tiếp theo
        private readonly RequestDelegate _next;  

        //ghi log
        private readonly ILogger<ExceptionMiddleware> _logger; 

        //chạy môi trường nào
        private readonly IWebHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IWebHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Lỗi hệ thống");

                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var response = new
                {
                    statusCode = context.Response.StatusCode,
                    message = "Có lỗi xảy ra trong hệ thống. Vui lòng thử lại sau.",
                    detail = _env.IsDevelopment() ? ex.Message : null
                };

                var json = JsonSerializer.Serialize(response);

                await context.Response.WriteAsync(json);
            }
        }
    }
}

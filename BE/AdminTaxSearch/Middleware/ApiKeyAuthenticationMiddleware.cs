using AdminTaxSearch.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;

namespace AdminTaxSearch.Middleware
{
    public class ApiKeyAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private const string API_KEY_HEADER = "X-API-Key";

        public ApiKeyAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext dbContext)
        {
            // Bỏ qua nếu không phải endpoint API tra cứu
            if (!context.Request.Path.StartsWithSegments("/api/lookup"))
            {
                await _next(context);
                return;
            }

            // Kiểm tra header X-API-Key
            if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var apiKeyHeader))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "API Key không được cung cấp. Vui lòng thêm header X-API-Key"
                });
                return;
            }
            var extractedApiKey = apiKeyHeader.ToString();

            // Validate API Key trong database
            var apikey = await dbContext.Apikeys
                .FirstOrDefaultAsync(a => a.Apikey1 == extractedApiKey && a.IsActive == true);

            if (apikey == null)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsJsonAsync(new
                {
                    message = "API Key không hợp lệ hoặc đã bị vô hiệu hóa"
                });
                return;
            }

            // Cập nhật thông tin sử dụng
            apikey.RequestCount = (apikey.RequestCount ?? 0) + 1;
            apikey.LastUsedDate = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();

            // Lưu thông tin vào HttpContext để sử dụng trong controller
            context.Items["UserId"] = apikey.UserId;
            context.Items["ApiKeyId"] = apikey.ApikeyId;

            await _next(context);
        }
    }

    // Extension method để đăng ký middleware dễ dàng
    public static class ApiKeyMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiKeyAuthentication(
            this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ApiKeyAuthenticationMiddleware>();
        }
    }
}
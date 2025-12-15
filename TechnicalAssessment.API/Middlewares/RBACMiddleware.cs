using System.Security.Claims;
using TechnicalAssessment.Infrastructure.Data;

namespace TechnicalAssessment.API.Middlewares
{
    public class RBACMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context, AppDbContext db)
        {
            var user = context.User;

            if (!user.Identity?.IsAuthenticated ?? true)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized");
                return;
            }

            var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var roleClaim = user.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(roleClaim))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Forbidden");
                return;
            }

            int userId = int.Parse(userIdClaim);
            string role = roleClaim;

            context.Items["CurrentUserId"] = userId;
            context.Items["CurrentUserRole"] = role;

            await next(context);
        }
    }
}

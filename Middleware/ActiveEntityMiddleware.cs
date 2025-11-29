using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using AuthAPI.Data;

namespace AuthAPI.Middleware
{
    public class ActiveEntityMiddleware
    {
        private readonly RequestDelegate _next;

        public ActiveEntityMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, AppDbContext db)
        {
            if (context.Request.Headers.TryGetValue("X-Active-Entity", out var val) &&
                context.User?.Identity?.IsAuthenticated == true)
            {
                var active = val.ToString(); // example: label:34
                var parts = active.Split(':');

                if (parts.Length == 2 && int.TryParse(parts[1], out int id))
                {
                    var userIdClaim = context.User.FindFirst("userId")?.Value;

                    if (int.TryParse(userIdClaim, out int userId))
                    {
                        bool hasAccess = false;
                        string type = parts[0].ToLowerInvariant();

                        if (type == "label")
                        {
                            hasAccess = db.UserLabelRoles.Any(r => r.UserId == userId && r.LabelId == id);
                        }
                        else if (type == "enterprise")
                        {
                            hasAccess = db.EnterpriseUserRoles.Any(r => r.UserId == userId && r.EnterpriseId == id);
                        }
                        else if (type == "artist")
                        {
                            // FIXED for your Artist model
                            hasAccess = db.Artists.Any(a => a.Id == id && a.UserId == userId);
                        }

                        if (!hasAccess)
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;
                            await context.Response.WriteAsync("Forbidden: active entity not in user memberships");
                            return;
                        }

                        // store active entity for downstream pipeline
                        context.Items["ActiveEntity"] = active;
                    }
                }
            }

            await _next(context);
        }
    }
}

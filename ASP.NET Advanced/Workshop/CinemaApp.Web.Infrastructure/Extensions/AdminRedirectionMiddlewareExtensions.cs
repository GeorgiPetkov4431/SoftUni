using CinemaApp.Web.Infrastructure.Middlewares;
using Microsoft.AspNetCore.Builder;

namespace CinemaApp.Web.Infrastructure.Extensions
{
    public static class AdminRedirectionMiddlewareExtensions
    {
        public static IApplicationBuilder UseAdminHomePageRedirection(this IApplicationBuilder app, string adminHomePagePath)
        {
            app.UseMiddleware<AdminRedirectionMiddleware>(adminHomePagePath);

            return app;
        }
    }
}

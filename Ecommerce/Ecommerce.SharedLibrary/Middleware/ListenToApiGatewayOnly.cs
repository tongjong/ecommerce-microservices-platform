using Microsoft.AspNetCore.Http;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.SharedLibrary.Middleware
{
    public class ListenToApiGatewayOnly(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var signedHeader = context.Request.Headers["Api-Gateway"];

            if (signedHeader.FirstOrDefault() is null)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("service is unavailable");
                return;
            }
            else
            {
                await next(context);
            }
        }
    }
}

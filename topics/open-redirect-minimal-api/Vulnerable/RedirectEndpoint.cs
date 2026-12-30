using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace AppSecSample;

public static class RedirectEndpoint
{
    public static void MapRedirectApi(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/redirect", (string? next) =>
        {
            if (!string.IsNullOrEmpty(next) && next.StartsWith('/'))
            {
                return Results.Redirect(next);
            }

            return Results.Redirect("/");
        });
    }
}

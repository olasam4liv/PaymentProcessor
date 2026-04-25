using Application.Documentation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Web.Api.Endpoints.Documentation;

/// <summary>
/// Maps documentation endpoints for API response codes and integration guides.
/// </summary>
public class DocumentationEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/documentation").WithTags("Documentation");

        group.ExcludeFromDescription();
    }
}

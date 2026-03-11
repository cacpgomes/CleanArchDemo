using CleanArchDemo.Application.Interfaces;
using CleanArchDemo.Core.Entities;

namespace CleanArchDemo.API.Endpoints
{
    public static class PresentationEndpoints
    {
        public static void AddPresentationEndpoints(this WebApplication app)
        {
            var presentationGroup = app.MapGroup("/api/presentations").WithTags("Presentations");
            presentationGroup.MapGet("/", GetPresentationsAsync).WithName("GetPresentations");
            presentationGroup.MapPost("/", AddPresentationAsync).WithName("AddPresentation");
        }

        private static async Task<IResult> AddPresentationAsync(IPresentationService presentationService, Presentation presentation)
        {
            await presentationService.AddPresentationAsync(presentation);
            return TypedResults.Created($"/api/presentations/{presentation.Id}", presentation);
        }

        private static async Task<IResult> GetPresentationsAsync(IPresentationService presentationService)
        {
            var presentations = await presentationService.GetPresentationsAsync();
            return TypedResults.Ok(presentations);
        }
    }
}

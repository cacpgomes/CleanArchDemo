using CleanArchDemo.Application.Interfaces;
using CleanArchDemo.Core.Entities;
// Business Logic in the Application layer
namespace CleanArchDemo.Application.Services
{
    public class PresentationService(IPresentationRepository presentationRepository) : IPresentationService
    {
        private readonly IPresentationRepository _presentationRepository = presentationRepository;

        public async Task<IEnumerable<Presentation>> GetPresentationsAsync()
        {
            return await _presentationRepository.GetAllAsync();
        }
        public async Task AddPresentationAsync(Presentation presentation)
        {
            await _presentationRepository.AddAsync(presentation);
        }
    }
}

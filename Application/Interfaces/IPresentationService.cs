using CleanArchDemo.Core.Entities;

namespace CleanArchDemo.Application.Interfaces
{
    public interface IPresentationService
    {
        public Task<IEnumerable<Presentation>> GetPresentationsAsync();
        public Task AddPresentationAsync(Presentation presentation);
    }
}

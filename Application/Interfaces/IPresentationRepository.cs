using CleanArchDemo.Core.Entities;

namespace CleanArchDemo.Application.Interfaces
{
    public interface IPresentationRepository
    {
        Task<Presentation?> GetByIdAsync(int id);
        Task<IEnumerable<Presentation>> GetAllAsync();
        Task AddAsync(Presentation presentation);
    }
}

using CleanArchDemo.Core.Entities;
using Microsoft.EntityFrameworkCore;
using CleanArchDemo.Application.Interfaces;

namespace CleanArchDemo.Infrastructure.Data
{
    public class PresentationRepository(AppDbContext context) : IPresentationRepository
    {
        private readonly AppDbContext _context = context;

        public async Task AddAsync(Presentation presentation)
        {
            _context.Presentations.Add(presentation);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Presentation>> GetAllAsync() => await _context.Presentations.ToListAsync();
        public async Task<Presentation?> GetByIdAsync(int id) => await _context.Presentations.FindAsync(id);
    }
}

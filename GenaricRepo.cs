
using Microsoft.EntityFrameworkCore;

namespace HospitalApiff.GenaricRepos
{
    public class GenaricRepo<T> : IGenaric<T> where T : class
    {
        protected AppDbContext _context;

        public GenaricRepo(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(T entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();

        }

        public async Task<List<T>> GetAllasync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        public async Task<T> GetbyIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        public async void UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}

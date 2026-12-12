using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    public class DisciplinesService
    {
        private readonly ScheduleDbContext _context;
        public DisciplinesService(ScheduleDbContext context) => _context = context;

        public async Task<List<Disciplines>> GetAllAsync()
            => await _context.Disciplines.AsNoTracking().ToListAsync();

        public async Task<Disciplines?> GetByIdAsync(int id)
            => await _context.Disciplines.FindAsync(id);

        public async Task<Disciplines> CreateAsync(Disciplines model)
        {
            _context.Disciplines.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<bool> UpdateAsync(int id, Disciplines model)
        {
            if (id != model.Id) return false;
            if (!await _context.Disciplines.AnyAsync(d => d.Id == id)) return false;
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Disciplines.FindAsync(id);
            if (item == null) return false;
            _context.Disciplines.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
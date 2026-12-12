using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    public class SubstitutionService
    {
        private readonly ScheduleDbContext _context;
        public SubstitutionService(ScheduleDbContext context) => _context = context;

        public async Task<List<Substitution>> GetAllAsync()
            => await _context.Substitutions.AsNoTracking().ToListAsync();

        public async Task<Substitution?> GetByIdAsync(int id)
            => await _context.Substitutions.FindAsync(id);

        public async Task<Substitution> CreateAsync(Substitution model)
        {
            _context.Substitutions.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<bool> UpdateAsync(int id, Substitution model)
        {
            if (id != model.Id) return false;
            if (!await _context.Substitutions.AnyAsync(s => s.Id == id)) return false;
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Substitutions.FindAsync(id);
            if (item == null) return false;
            _context.Substitutions.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
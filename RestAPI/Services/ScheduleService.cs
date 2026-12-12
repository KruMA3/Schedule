using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    public class ScheduleService
    {
        private readonly ScheduleDbContext _context;
        public ScheduleService(ScheduleDbContext context) => _context = context;

        public async Task<List<Schedule>> GetAllAsync()
            => await _context.Schedules.AsNoTracking().ToListAsync();

        public async Task<Schedule?> GetByIdAsync(int id)
            => await _context.Schedules.FindAsync(id);

        public async Task<Schedule> CreateAsync(Schedule model)
        {
            _context.Schedules.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<bool> UpdateAsync(int id, Schedule model)
        {
            if (id != model.Id) return false;
            if (!await _context.Schedules.AnyAsync(s => s.Id == id)) return false;
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Schedules.FindAsync(id);
            if (item == null) return false;
            _context.Schedules.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
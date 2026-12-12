using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    public class RoomsService
    {
        private readonly ScheduleDbContext _context;
        public RoomsService(ScheduleDbContext context) => _context = context;

        public async Task<List<Rooms>> GetAllAsync()
            => await _context.Rooms.AsNoTracking().ToListAsync();

        public async Task<Rooms?> GetByIdAsync(int id)
            => await _context.Rooms.FindAsync(id);

        public async Task<Rooms> CreateAsync(Rooms model)
        {
            _context.Rooms.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<bool> UpdateAsync(int id, Rooms model)
        {
            if (id != model.Id) return false;
            if (!await _context.Rooms.AnyAsync(r => r.Id == id)) return false;
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Rooms.FindAsync(id);
            if (item == null) return false;
            _context.Rooms.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    public class GroupService
    {
        private readonly ScheduleDbContext _context;
        public GroupService(ScheduleDbContext context) => _context = context;

        public async Task<List<Group>> GetAllAsync()
            => await _context.Group.AsNoTracking().ToListAsync();

        public async Task<Group?> GetByIdAsync(int id)
            => await _context.Group.FindAsync(id);

        public async Task<Group> CreateAsync(Group model)
        {
            _context.Group.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<bool> UpdateAsync(int id, Group model)
        {
            if (id != model.Id) return false;
            if (!await _context.Group.AnyAsync(g => g.Id == id)) return false;
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Group.FindAsync(id);
            if (item == null) return false;
            _context.Group.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    public class TeacherService
    {
        private readonly ScheduleDbContext _context;
        public TeacherService(ScheduleDbContext context) => _context = context;

        public async Task<List<Teacher>> GetAllAsync()
            => await _context.Teachers.AsNoTracking().ToListAsync();

        public async Task<Teacher?> GetByIdAsync(int id)
            => await _context.Teachers.FindAsync(id);

        public async Task<Teacher> CreateAsync(Teacher model)
        {
            _context.Teachers.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<bool> UpdateAsync(int id, Teacher model)
        {
            if (id != model.Id) return false;
            if (!await _context.Teachers.AnyAsync(t => t.Id == id)) return false;
            _context.Entry(model).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Teachers.FindAsync(id);
            if (item == null) return false;
            _context.Teachers.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
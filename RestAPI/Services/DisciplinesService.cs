using RestAPI.Data;
using Microsoft.EntityFrameworkCore;
using Share.Models;

namespace RestAPI.Services
{
    public class DisciplinesService
    {
        private readonly ScheduleDbContext _context;

        public DisciplinesService(ScheduleDbContext context)
        {
            _context = context;
        }

        public async Task<List<Disciplines>> GetAllAsync()
        {
            return await _context.Disciplines
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

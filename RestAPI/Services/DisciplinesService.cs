using RestAPI.Data;
using Microsoft.EntityFrameworkCore;
using Share.Models;

namespace RestAPI.Services
{
    public class DisciplinesService
    {
        private readonly RestAPI.Data.ScheduleDbContext _context;

        public DisciplinesService(RestAPI.Data.ScheduleDbContext context)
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

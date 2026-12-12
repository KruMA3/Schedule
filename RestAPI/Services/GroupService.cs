using RestAPI.Data;
using Microsoft.EntityFrameworkCore;
using Share.Models;

namespace RestAPI.Services
{
    public class GroupService
    {
        private readonly ScheduleDbContext _context;

        public GroupService(ScheduleDbContext context)
        {
            _context = context;
        }

        public async Task<List<Group>> GetAllAsync()
        {
            return await _context.Group
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

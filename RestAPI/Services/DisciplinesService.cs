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
        {
            return await _context.Disciplines
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Disciplines?> GetByIdAsync(int id)
        {
            return await _context.Disciplines
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Disciplines> CreateAsync(Disciplines model)
        {
            _context.Disciplines.Add(model);
            await _context.SaveChangesAsync();

            return model;
        }

        public async Task<bool> UpdateAsync(int id, Disciplines model)
        {
            var existingDiscipline = await _context.Disciplines
                .FindAsync(id);

            if (existingDiscipline == null)
                return false;

            existingDiscipline.Name = model.Name;
            existingDiscipline.Code = model.Code;
            existingDiscipline.Description = model.Description;
            existingDiscipline.AssessmentCriteria = model.AssessmentCriteria;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var discipline = await _context.Disciplines.FindAsync(id);

            if (discipline == null)
                return false;

            _context.Disciplines.Remove(discipline);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
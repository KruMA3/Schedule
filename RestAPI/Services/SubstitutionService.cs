
using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для управления заменами занятий.
    /// </summary>
    public class SubstitutionService
    {
        private readonly ScheduleDbContext _context;

        public SubstitutionService(ScheduleDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получает список всех замен.
        /// </summary>
        public async Task<List<Substitution>> GetAllAsync()
        {
            return await _context.Substitution
                .AsNoTracking()
                .Include(s => s.SubstitutionRooms)
                    .ThenInclude(sr => sr.Room)
                .Include(s => s.SubstitutionTeachers)
                    .ThenInclude(st => st.TeacherSubjects)
                .ToListAsync();
        }

        /// <summary>
        /// Получает замену по идентификатору.
        /// </summary>
        public async Task<Substitution?> GetByIdAsync(int id)
        {
            return await _context.Substitution
                .AsNoTracking()
                .Include(s => s.SubstitutionRooms)
                    .ThenInclude(sr => sr.Room)
                .Include(s => s.SubstitutionTeachers)
                    .ThenInclude(st => st.TeacherSubjects)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        /// <summary>
        /// Создаёт новую замену.
        /// </summary>
        public async Task<Substitution> CreateAsync(Substitution model)
        {
            var item = new Substitution
            {
                NumberPair = model.NumberPair,
                AcademicTerm = model.AcademicTerm,
                GroupScope = model.GroupScope,
                DayOfWeek = model.DayOfWeek,
                TypeWeek = model.TypeWeek,
                Date = model.Date,
                PairType = model.PairType

            };

            foreach (var room in model.SubstitutionRooms)
            {
                item.SubstitutionRooms.Add(new SubstitutionRooms
                {
                    RoomId = room.RoomId
                });
            }

            foreach (var teacher in model.SubstitutionTeachers)
            {
                item.SubstitutionTeachers.Add(new SubstitutionTeachers
                {
                    TeacherSubjectsId = teacher.TeacherSubjectsId
                });
            }

            _context.Substitution.Add(item);

            await _context.SaveChangesAsync();

            return item;
        }

        /// <summary>
        /// Обновляет существующую замену.
        /// </summary>
        public async Task<bool> UpdateAsync(int id, Substitution model)
        {
            if (id != model.Id)
                return false;

            var item = await _context.Substitution
                .Include(s => s.SubstitutionRooms)
                .Include(s => s.SubstitutionTeachers)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (item == null)
                return false;

            item.NumberPair = model.NumberPair;
            item.AcademicTerm = model.AcademicTerm;
            item.GroupScope = model.GroupScope;
            item.DayOfWeek = model.DayOfWeek;
            item.TypeWeek = model.TypeWeek;
            item.Date = model.Date;
            item.PairType = model.PairType;


            _context.SubstitutionRooms.RemoveRange(item.SubstitutionRooms);
            item.SubstitutionRooms.Clear();

            foreach (var room in model.SubstitutionRooms)
            {
                item.SubstitutionRooms.Add(new SubstitutionRooms
                {
                    RoomId = room.RoomId,
                    SubstitutionId = item.Id
                });
            }

            _context.SubstitutionTeachers.RemoveRange(item.SubstitutionTeachers);
            item.SubstitutionTeachers.Clear();

            foreach (var teacher in model.SubstitutionTeachers)
            {
                item.SubstitutionTeachers.Add(new SubstitutionTeachers
                {
                    TeacherSubjectsId = teacher.TeacherSubjectsId,
                    SubstitutionId = item.Id
                });
            }

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Удаляет замену.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Substitution
                .Include(s => s.SubstitutionRooms)
                .Include(s => s.SubstitutionTeachers)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (item == null)
                return false;

            _context.SubstitutionRooms.RemoveRange(item.SubstitutionRooms);
            _context.SubstitutionTeachers.RemoveRange(item.SubstitutionTeachers);

            _context.Substitution.Remove(item);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}

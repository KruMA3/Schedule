
using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using RestAPI.Models.Export;
using Share.Models;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для управления расписанием.
    /// </summary>
    public class ScheduleService
    {
        private readonly ScheduleDbContext _context;
        private readonly ILogger<ScheduleService> _logger;

        public ScheduleService(
            ScheduleDbContext context,
            ILogger<ScheduleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех занятий.
        /// </summary>
        public async Task<List<Schedule>> GetAllAsync()
        {
            return await _context.Schedule
                .AsNoTracking()
                .Include(s => s.ScheduleRooms)
                    .ThenInclude(sr => sr.Room)
                .Include(s => s.ScheduleTeachers)
                    .ThenInclude(st => st.TeacherSubjects)
                .ToListAsync();
        }

        /// <summary>
        /// Получает занятие по идентификатору.
        /// </summary>
        public async Task<Schedule?> GetByIdAsync(int id)
        {
            return await _context.Schedule
                .AsNoTracking()
                .Include(s => s.ScheduleRooms)
                    .ThenInclude(sr => sr.Room)
                .Include(s => s.ScheduleTeachers)
                    .ThenInclude(st => st.TeacherSubjects)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        /// <summary>
        /// Создаёт новое занятие.
        /// </summary>
        public async Task<Schedule> CreateAsync(Schedule model)
        {
            var item = new Schedule
            {
                NumberPair = model.NumberPair,
                AcademicTerm = model.AcademicTerm,
                GroupScope = model.GroupScope,
                DayOfWeek = model.DayOfWeek,
                TypeWeek = model.TypeWeek,
                Date = model.Date,
                PairType = model.PairType
            };

            foreach (var room in model.ScheduleRooms)
            {
                item.ScheduleRooms.Add(new ScheduleRooms
                {
                    RoomId = room.RoomId
                });
            }

            foreach (var teacher in model.ScheduleTeachers)
            {
                item.ScheduleTeachers.Add(new ScheduleTeachers
                {
                    TeacherSubjectsId = teacher.TeacherSubjectsId
                });
            }

            _context.Schedule.Add(item);

            await _context.SaveChangesAsync();

            return item;
        }

        /// <summary>
        /// Обновляет существующее занятие.
        /// </summary>
        public async Task<bool> UpdateAsync(int id, Schedule model)
        {
            var item = await _context.Schedule
                .Include(s => s.ScheduleRooms)
                .Include(s => s.ScheduleTeachers)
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

            _context.ScheduleRooms.RemoveRange(item.ScheduleRooms);
            item.ScheduleRooms.Clear();

            foreach (var room in model.ScheduleRooms)
            {
                item.ScheduleRooms.Add(new ScheduleRooms
                {
                    RoomId = room.RoomId,
                    ScheduleId = item.Id
                });
            }

            _context.ScheduleTeachers.RemoveRange(item.ScheduleTeachers);
            item.ScheduleTeachers.Clear();

            foreach (var teacher in model.ScheduleTeachers)
            {
                item.ScheduleTeachers.Add(new ScheduleTeachers
                {
                    TeacherSubjectsId = teacher.TeacherSubjectsId,
                    ScheduleId = item.Id
                });
            }

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Удаляет занятие.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Schedule
                .Include(s => s.ScheduleRooms)
                .Include(s => s.ScheduleTeachers)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (item == null)
                return false;

            _context.ScheduleRooms.RemoveRange(item.ScheduleRooms);
            _context.ScheduleTeachers.RemoveRange(item.ScheduleTeachers);

            _context.Schedule.Remove(item);

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Получает краткую информацию о занятии по идентификатору.
        /// </summary>
        public async Task<object?> GetInfoByIdAsync(int id)
        {
            return await _context.Schedule
                .AsNoTracking()
                .Where(s => s.Id == id)
                .Select(s => new
                {
                    ScheduleId = s.Id,

                    DisciplineName = s.ScheduleTeachers
                        .Select(st => st.TeacherSubjects.Disciplines.Name)
                        .FirstOrDefault(),

                    Date = s.Date,

                    StartTiem = s.ScheduleRooms
                        .Select(sr => (TimeSpan?)sr.Room.Sectors.StartTime)
                        .FirstOrDefault(),

                    EndTime = s.ScheduleRooms
                        .Select(sr => (TimeSpan?)sr.Room.Sectors.EndTime)
                        .FirstOrDefault(),
                })
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Получает список занятий за выбранный период для экспорта в PDF.
        /// </summary>
        public async Task<List<ScheduleCell>> GetForPdfAsync(
            DateOnly from,
            DateOnly to)
        {
            if (from > to)
            {
                throw new ArgumentException(
                    "Начальная дата не может быть позже конечной.");
            }

            var startDate = from.ToDateTime(TimeOnly.MinValue);
            var endDateExclusive = to.AddDays(1).ToDateTime(TimeOnly.MinValue);

            var schedules = await _context.Schedule
                .AsNoTracking()
                .Where(s => s.Date >= startDate && s.Date < endDateExclusive)
                .Include(s => s.ScheduleRooms)
                    .ThenInclude(sr => sr.Room)
                .Include(s => s.ScheduleTeachers)
                    .ThenInclude(st => st.TeacherSubjects)
                        .ThenInclude(ts => ts.Group)
                .Include(s => s.ScheduleTeachers)
                    .ThenInclude(st => st.TeacherSubjects)
                        .ThenInclude(ts => ts.Disciplines)
                .Include(s => s.ScheduleTeachers)
                    .ThenInclude(st => st.TeacherSubjects)
                        .ThenInclude(ts => ts.Teacher)
                .ToListAsync();

            _logger.LogInformation(
                "Найдено записей Schedule за период {From} - {To}: {Count}",
                from,
                to,
                schedules.Count);

            var cells = new List<ScheduleCell>();

            foreach (var schedule in schedules)
            {
                var roomNumbers = schedule.ScheduleRooms
                    .Where(sr => sr.Room != null)
                    .Select(sr => sr.Room.Number)
                    .Where(number => !string.IsNullOrEmpty(number))
                    .Distinct()
                    .OrderBy(number => number)
                    .ToList();

                var groups = schedule.ScheduleTeachers
                    .Where(st => st.TeacherSubjects?.Group != null)
                    .GroupBy(st => st.TeacherSubjects!.GroupId);

                if (!groups.Any())
                {
                    _logger.LogWarning(
                        "Занятие с ID {ScheduleId} не имеет связанной группы.",
                        schedule.Id);

                    continue;
                }

                foreach (var group in groups)
                {
                    var teacherSubjects = group
                        .Select(st => st.TeacherSubjects!)
                        .ToList();

                    var firstTeacherSubject = teacherSubjects.First();

                    var cell = new ScheduleCell
                    {
                        ScheduleId = schedule.Id,
                        GroupId = group.Key,
                        GroupName = firstTeacherSubject.Group.Name,

                        Date = DateOnly.FromDateTime(schedule.Date),
                        DayOfWeek = schedule.DayOfWeek,
                        PairNumber = schedule.NumberPair,

                        TypeWeek = schedule.TypeWeek,
                        PairType = schedule.PairType,
                        GroupScope = schedule.GroupScope,
                        AcademicTerm = schedule.AcademicTerm,

                        DisciplineNames = teacherSubjects
                            .Where(ts => ts.Disciplines != null)
                            .Select(ts => ts.Disciplines.Name)
                            .Where(name => !string.IsNullOrEmpty(name))
                            .Distinct()
                            .ToList(),

                        TeacherNames = teacherSubjects
                            .Where(ts => ts.Teacher != null)
                            .Select(ts => string.Join(" ",
                                new[]
                                {
                                    ts.Teacher.LastName,
                                    ts.Teacher.FirstName,
                                    ts.Teacher.MiddleName
                                }.Where(name => !string.IsNullOrEmpty(name))))
                            .Where(name => !string.IsNullOrEmpty(name))
                            .Distinct()
                            .ToList(),

                        RoomNumbers = roomNumbers.ToList()
                    };

                    cells.Add(cell);
                }
            }

            _logger.LogInformation(
                "Сформировано ячеек для PDF: {Count}",
                cells.Count);

            return cells
                .OrderBy(cell => cell.Date)
                .ThenBy(cell => cell.PairNumber)
                .ThenBy(cell => cell.GroupName)
                .ToList();
        }

        /// <summary>
        /// Получает список всех учебных групп для экспорта расписания.
        /// </summary>
        public async Task<List<Group>> GetAllGroupsForPdfAsync()
        {
            var groups = await _context.Group
                .AsNoTracking()
                .OrderBy(group => group.Name)
                .ToListAsync();

            _logger.LogInformation(
                "Получено групп для PDF: {Count}",
                groups.Count);

            return groups;
        }
    }
}

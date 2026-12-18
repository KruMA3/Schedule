
using Microsoft.EntityFrameworkCore;
using RestAPI.Data;
using Share.Models;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace RestAPI.Services
{
    /// <summary>
    /// Сервис для получения и синхронизации преподавателей.
    /// </summary>
    public class TeacherService
    {
        private readonly ScheduleDbContext _context;
        private readonly HttpClient _httpClient;
        private readonly ILogger<TeacherService> _logger;

        private const string EmployeesApiUrl =
            "http://10.111.66.32:5150/api/Employees";

        // Локальный идентификатор роли "Преподаватель".
        private const int TeacherRoleId = 3;

        /// <summary>
        /// Инициализирует сервис преподавателей.
        /// </summary>
        public TeacherService(
            ScheduleDbContext context,
            HttpClient httpClient,
            ILogger<TeacherService> logger)
        {
            _context = context;
            _httpClient = httpClient;
            _logger = logger;
        }

        /// <summary>
        /// Получает список всех преподавателей.
        /// </summary>
        /// <returns>Список преподавателей.</returns>
        public async Task<List<Teacher>> GetAllAsync()
        {
            return await _context.Teacher
                .AsNoTracking()
                .Include(t => t.Role)
                .ToListAsync();
        }

        /// <summary>
        /// Получает преподавателя по локальному идентификатору.
        /// </summary>
        /// <param name="id">Локальный идентификатор преподавателя.</param>
        /// <returns>Преподаватель или null, если он не найден.</returns>
        public async Task<Teacher?> GetByIdAsync(int id)
        {
            return await _context.Teacher
                .AsNoTracking()
                .Include(t => t.Role)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        /// <summary>
        /// Синхронизирует преподавателей с внешней системой.
        /// Добавляет новых преподавателей и обновляет существующих.
        /// </summary>
        /// <returns>Результат синхронизации.</returns>
        public async Task<TeacherSyncResult> SynchronizeAsync()
        {
            var employees = await _httpClient
                .GetFromJsonAsync<List<ExternalEmployee>>(EmployeesApiUrl);

            if (employees == null)
            {
                throw new InvalidOperationException(
                    "Внешний API вернул пустой ответ.");
            }

            var externalTeachers = employees
                .Where(e => e.Position == "Преподаватель")
                .ToList();

            int added = 0;
            int updated = 0;
            int skipped = 0;

            foreach (var employee in externalTeachers)
            {
                if (string.IsNullOrWhiteSpace(employee.FullName))
                {
                    skipped++;
                    _logger.LogWarning(
                        "Сотрудник с ExternalId {ExternalId} пропущен: ФИО отсутствует.",
                        employee.Id);
                    continue;
                }

                var nameParts = employee.FullName
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if (nameParts.Length < 2)
                {
                    skipped++;
                    _logger.LogWarning(
                        "Сотрудник с ExternalId {ExternalId} пропущен: некорректное ФИО.",
                        employee.Id);
                    continue;
                }

                string lastName = nameParts[0];
                string firstName = string.Join(' ', nameParts.Skip(1));

                // Ищем преподавателя по идентификатору внешней системы.
                var teacher = await _context.Teacher
                    .FirstOrDefaultAsync(t => t.ExternalId == employee.Id);

                if (teacher == null)
                {
                    teacher = new Teacher
                    {
                        ExternalId = employee.Id,
                        LastName = lastName,
                        FirstName = firstName,
                        MiddleName = string.Empty,
                        RoleId = TeacherRoleId
                    };

                    await _context.Teacher.AddAsync(teacher);
                    added++;
                }
                else
                {
                    teacher.LastName = lastName;
                    teacher.FirstName = firstName;
                    teacher.MiddleName = string.Empty;
                    teacher.RoleId = TeacherRoleId;

                    updated++;
                }
            }

            // Сохраняем все изменения в БД.
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Синхронизация преподавателей завершена. Добавлено: {Added}, обновлено: {Updated}, пропущено: {Skipped}.",
                added, updated, skipped);

            return new TeacherSyncResult
            {
                Added = added,
                Updated = updated,
                Skipped = skipped
            };
        }

        /// <summary>
        /// Модель сотрудника, получаемого из внешнего API.
        /// </summary>
        private class ExternalEmployee
        {
            /// <summary>
            /// Идентификатор сотрудника во внешней системе.
            /// </summary>
            [JsonPropertyName("employeeId")]
            public int Id { get; set; }

            /// <summary>
            /// Полное имя сотрудника.
            /// </summary>
            [JsonPropertyName("fullname")]
            public string FullName { get; set; } = string.Empty;

            /// <summary>
            /// Должность сотрудника.
            /// </summary>
            [JsonPropertyName("position")]
            public string Position { get; set; } = string.Empty;
        }
    }

    /// <summary>
    /// Результат синхронизации преподавателей.
    /// </summary>
    public class TeacherSyncResult
    {
        /// <summary>
        /// Количество добавленных преподавателей.
        /// </summary>
        public int Added { get; set; }

        /// <summary>
        /// Количество обновлённых преподавателей.
        /// </summary>
        public int Updated { get; set; }

        /// <summary>
        /// Количество пропущенных записей.
        /// </summary>
        public int Skipped { get; set; }
    }
}

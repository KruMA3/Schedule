using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Share.Models;
using WPF.Models.Generation;

namespace WPF.Services
{
    /// <summary>
    /// HTTP-клиент для взаимодействия WPF-приложения с REST API.
    /// </summary>
    public class ApiClient
    {
        private readonly HttpClient _http;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            Converters = { new JsonStringEnumConverter() },
            PropertyNameCaseInsensitive = true
        };

        public ApiClient(string baseUrl = "https://localhost:7079")
        {
            _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
            Logger.Info($"ApiClient создан, baseUrl={baseUrl}");
        }

        // ==================== Универсальные обёртки ====================

        private async Task<T?> GetAsync<T>(string url, string name)
        {
            try
            {
                var resp = await _http.GetAsync(url);
                if (!resp.IsSuccessStatusCode)
                {
                    var body = await resp.Content.ReadAsStringAsync();
                    Logger.Warn($"{name} — {(int)resp.StatusCode} {resp.StatusCode}: {body}");
                    throw new HttpRequestException(ExtractMessage(body, (int)resp.StatusCode));
                }
                var result = await resp.Content.ReadFromJsonAsync<T>(JsonOptions);
                Logger.Info($"{name} — OK");
                return result;
            }
            catch (Exception ex)
            {
                Logger.Error($"{name} — ошибка", ex);
                throw;
            }
        }

        private async Task<T?> PostAsync<T>(string url, object model, string name)
        {
            try
            {
                var resp = await _http.PostAsJsonAsync(url, model, JsonOptions);
                if (!resp.IsSuccessStatusCode)
                {
                    var body = await resp.Content.ReadAsStringAsync();
                    Logger.Warn($"{name} — {(int)resp.StatusCode} {resp.StatusCode}: {body}");
                    throw new HttpRequestException(ExtractMessage(body, (int)resp.StatusCode));
                }
                var result = await resp.Content.ReadFromJsonAsync<T>(JsonOptions);
                Logger.Info($"{name} — OK");
                return result;
            }
            catch (Exception ex)
            {
                Logger.Error($"{name} — ошибка", ex);
                throw;
            }
        }

        private async Task<bool> PutAsync(string url, object model, string name)
        {
            try
            {
                var resp = await _http.PutAsJsonAsync(url, model, JsonOptions);
                if (!resp.IsSuccessStatusCode)
                {
                    var body = await resp.Content.ReadAsStringAsync();
                    Logger.Warn($"{name} — {(int)resp.StatusCode} {resp.StatusCode}: {body}");
                    throw new HttpRequestException(ExtractMessage(body, (int)resp.StatusCode));
                }
                Logger.Info($"{name} — OK");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error($"{name} — ошибка", ex);
                throw;
            }
        }

        private async Task DeleteAsync(string url, string name)
        {
            try
            {
                var resp = await _http.DeleteAsync(url);
                if (!resp.IsSuccessStatusCode)
                {
                    var body = await resp.Content.ReadAsStringAsync();
                    Logger.Warn($"{name} — {(int)resp.StatusCode} {resp.StatusCode}: {body}");
                    throw new HttpRequestException(ExtractMessage(body, (int)resp.StatusCode));
                }
                Logger.Info($"{name} — OK");
            }
            catch (Exception ex)
            {
                Logger.Error($"{name} — ошибка", ex);
                throw;
            }
        }

        private static string ExtractMessage(string body, int status)
        {
            try
            {
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("message", out var m))
                    return m.GetString() ?? $"Ошибка {(status)}";
            }
            catch { }
            return string.IsNullOrWhiteSpace(body) ? $"Ошибка {(status)}" : body;
        }

        // ==================== Disciplines ====================

        public Task<List<Disciplines>?> GetDisciplinesAsync()
            => GetAsync<List<Disciplines>>("api/Disciplines", "GET api/Disciplines");

        public Task<Disciplines?> CreateDisciplineAsync(Disciplines model)
            => PostAsync<Disciplines>("api/Disciplines", model, "POST api/Disciplines");

        public Task<bool> UpdateDisciplineAsync(int id, Disciplines model)
            => PutAsync($"api/Disciplines/{id}", model, $"PUT api/Disciplines/{id}");

        public Task DeleteDisciplineAsync(int id)
            => DeleteAsync($"api/Disciplines/{id}", $"DELETE api/Disciplines/{id}");

        // ==================== Group ====================

        public Task<List<Group>?> GetGroupsAsync()
            => GetAsync<List<Group>>("api/Group", "GET api/Group");

        public Task<Group?> CreateGroupAsync(Group model)
            => PostAsync<Group>("api/Group", model, "POST api/Group");

        public Task<bool> UpdateGroupAsync(int id, Group model)
            => PutAsync($"api/Group/{id}", model, $"PUT api/Group/{id}");

        public Task DeleteGroupAsync(int id)
            => DeleteAsync($"api/Group/{id}", $"DELETE api/Group/{id}");

        // ==================== Rooms ====================

        public Task<List<Rooms>?> GetRoomsAsync()
            => GetAsync<List<Rooms>>("api/Rooms", "GET api/Rooms");

        public Task<Rooms?> CreateRoomAsync(Rooms model)
            => PostAsync<Rooms>("api/Rooms", model, "POST api/Rooms");

        public Task<bool> UpdateRoomAsync(int id, Rooms model)
            => PutAsync($"api/Rooms/{id}", model, $"PUT api/Rooms/{id}");

        public Task DeleteRoomAsync(int id)
            => DeleteAsync($"api/Rooms/{id}", $"DELETE api/Rooms/{id}");

        // ==================== TypeRooms ====================

        public Task<List<TypeRooms>?> GetTypeRoomsAsync()
            => GetAsync<List<TypeRooms>>("api/TypeRooms", "GET api/TypeRooms");

        public Task<TypeRooms?> CreateTypeRoomAsync(TypeRooms model)
            => PostAsync<TypeRooms>("api/TypeRooms", model, "POST api/TypeRooms");

        public Task<bool> UpdateTypeRoomAsync(int id, TypeRooms model)
            => PutAsync($"api/TypeRooms/{id}", model, $"PUT api/TypeRooms/{id}");

        public Task DeleteTypeRoomAsync(int id)
            => DeleteAsync($"api/TypeRooms/{id}", $"DELETE api/TypeRooms/{id}");

        // ==================== Teacher ====================

        public Task<List<Teacher>?> GetTeachersAsync()
            => GetAsync<List<Teacher>>("api/Teacher", "GET api/Teacher");

        public Task<Teacher?> GetTeacherByIdAsync(int id)
            => GetAsync<Teacher>($"api/Teacher/{id}", $"GET api/Teacher/{id}");

        public Task<TeacherSyncResult?> SynchronizeTeachersAsync()
            => PostAsync<TeacherSyncResult>("api/Teacher/synchronize", new { }, "POST api/Teacher/synchronize");

        // ==================== Schedule ====================

        public Task<List<Schedule>?> GetScheduleAsync()
            => GetAsync<List<Schedule>>("api/Schedule", "GET api/Schedule");

        public Task<Schedule?> CreateScheduleAsync(Schedule model)
            => PostAsync<Schedule>("api/Schedule", model, "POST api/Schedule");

        public Task<bool> UpdateScheduleAsync(int id, Schedule model)
            => PutAsync($"api/Schedule/{id}", model, $"PUT api/Schedule/{id}");

        public Task DeleteScheduleAsync(int id)
            => DeleteAsync($"api/Schedule/{id}", $"DELETE api/Schedule/{id}");

        // ==================== Substitution ====================

        public Task<List<Substitution>?> GetSubstitutionsAsync()
            => GetAsync<List<Substitution>>("api/Substitution", "GET api/Substitution");

        public Task<Substitution?> CreateSubstitutionAsync(Substitution model)
            => PostAsync<Substitution>("api/Substitution", model, "POST api/Substitution");

        public Task<bool> UpdateSubstitutionAsync(int id, Substitution model)
            => PutAsync($"api/Substitution/{id}", model, $"PUT api/Substitution/{id}");

        public Task DeleteSubstitutionAsync(int id)
            => DeleteAsync($"api/Substitution/{id}", $"DELETE api/Substitution/{id}");

        // ==================== Roles ====================

        public Task<List<Roles>?> GetRolesAsync()
            => GetAsync<List<Roles>>("api/Roles", "GET api/Roles");

        // ==================== Sectors ====================

        public Task<List<Sectors>?> GetSectorsAsync()
            => GetAsync<List<Sectors>>("api/Sectors", "GET api/Sectors");

        public Task<Sectors?> CreateSectorAsync(Sectors model)
            => PostAsync<Sectors>("api/Sectors", model, "POST api/Sectors");

        public Task<bool> UpdateSectorAsync(int id, Sectors model)
            => PutAsync($"api/Sectors/{id}", model, $"PUT api/Sectors/{id}");

        public Task DeleteSectorAsync(int id)
            => DeleteAsync($"api/Sectors/{id}", $"DELETE api/Sectors/{id}");

        // ==================== TeacherSubjects ====================

        public Task<List<TeacherSubjects>?> GetTeacherSubjectsAsync()
            => GetAsync<List<TeacherSubjects>>("api/TeacherSubjects", "GET api/TeacherSubjects");

        public Task<List<TeacherSubjects>?> GetTeacherSubjectsByTeacherAsync(int teacherId)
            => GetAsync<List<TeacherSubjects>>($"api/TeacherSubjects/teacher/{teacherId}",
                $"GET api/TeacherSubjects/teacher/{teacherId}");

        public Task<TeacherSubjects?> CreateTeacherSubjectAsync(TeacherSubjects model)
            => PostAsync<TeacherSubjects>("api/TeacherSubjects", model, "POST api/TeacherSubjects");

        public Task<bool> UpdateTeacherSubjectAsync(int id, TeacherSubjects model)
            => PutAsync($"api/TeacherSubjects/{id}", model, $"PUT api/TeacherSubjects/{id}");

        public Task DeleteTeacherSubjectAsync(int id)
            => DeleteAsync($"api/TeacherSubjects/{id}", $"DELETE api/TeacherSubjects/{id}");

        // ==================== Генерация расписания ====================

        public Task<GenerationResult?> GenerateScheduleAsync(GenerateScheduleRequestDto request)
            => PostAsync<GenerationResult>("api/ScheduleGeneration/generate", request,
                "POST api/ScheduleGeneration/generate");

        public Task<object?> ValidateScheduleAsync(object request)
            => PostAsync<object>("api/ScheduleGeneration/validate", request,
                "POST api/ScheduleGeneration/validate");
    }

    /// <summary>
    /// Результат синхронизации преподавателей.
    /// </summary>
    public class TeacherSyncResult
    {
        public int Added { get; set; }
        public int Updated { get; set; }
        public int Skipped { get; set; }
    }
}
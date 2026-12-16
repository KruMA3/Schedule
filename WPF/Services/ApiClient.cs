using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Share.Models;

namespace WPF.Services
{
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

        private async Task<T?> SendAsync<T>(Func<Task<T?>> action, string name)
        {
            try
            {
                var result = await action();
                Logger.Info($"{name} — OK");
                return result;
            }
            catch (Exception ex)
            {
                Logger.Error($"{name} — ошибка", ex);
                throw;
            }
        }

        private async Task<bool> SendBoolAsync(Func<Task<bool>> action, string name)
        {
            try
            {
                var result = await action();
                Logger.Info($"{name} — {(result ? "OK" : "неуспех")}");
                return result;
            }
            catch (Exception ex)
            {
                Logger.Error($"{name} — ошибка", ex);
                throw;
            }
        }

        private async Task SendVoidAsync(Func<Task> action, string name)
        {
            try
            {
                await action();
                Logger.Info($"{name} — OK");
            }
            catch (Exception ex)
            {
                Logger.Error($"{name} — ошибка", ex);
                throw;
            }
        }

        public Task<List<Disciplines>?> GetDisciplinesAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<Disciplines>>("api/Disciplines", JsonOptions),
                "GET api/Disciplines");

        public Task<Disciplines?> CreateDisciplineAsync(Disciplines model)
            => SendAsync(async () =>
            {
                var resp = await _http.PostAsJsonAsync("api/Disciplines", model, JsonOptions);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadFromJsonAsync<Disciplines>(JsonOptions);
            }, "POST api/Disciplines");

        public Task<bool> UpdateDisciplineAsync(int id, Disciplines model)
            => SendBoolAsync(async () =>
                (await _http.PutAsJsonAsync($"api/Disciplines/{id}", model, JsonOptions)).IsSuccessStatusCode,
                $"PUT api/Disciplines/{id}");

        public Task DeleteDisciplineAsync(int id)
            => SendVoidAsync(() => _http.DeleteAsync($"api/Disciplines/{id}"),
                $"DELETE api/Disciplines/{id}");

        public Task<List<Group>?> GetGroupsAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<Group>>("api/Group", JsonOptions),
                "GET api/Group");

        public Task<Group?> CreateGroupAsync(Group model)
            => SendAsync(async () =>
            {
                var resp = await _http.PostAsJsonAsync("api/Group", model, JsonOptions);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadFromJsonAsync<Group>(JsonOptions);
            }, "POST api/Group");

        public Task<bool> UpdateGroupAsync(int id, Group model)
            => SendBoolAsync(async () =>
                (await _http.PutAsJsonAsync($"api/Group/{id}", model, JsonOptions)).IsSuccessStatusCode,
                $"PUT api/Group/{id}");

        public Task DeleteGroupAsync(int id)
            => SendVoidAsync(() => _http.DeleteAsync($"api/Group/{id}"),
                $"DELETE api/Group/{id}");

        public Task<List<Rooms>?> GetRoomsAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<Rooms>>("api/Rooms", JsonOptions),
                "GET api/Rooms");

        public Task<Rooms?> CreateRoomAsync(Rooms model)
            => SendAsync(async () =>
            {
                var resp = await _http.PostAsJsonAsync("api/Rooms", model, JsonOptions);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadFromJsonAsync<Rooms>(JsonOptions);
            }, "POST api/Rooms");

        public Task<bool> UpdateRoomAsync(int id, Rooms model)
            => SendBoolAsync(async () =>
                (await _http.PutAsJsonAsync($"api/Rooms/{id}", model, JsonOptions)).IsSuccessStatusCode,
                $"PUT api/Rooms/{id}");

        public Task DeleteRoomAsync(int id)
            => SendVoidAsync(() => _http.DeleteAsync($"api/Rooms/{id}"),
                $"DELETE api/Rooms/{id}");

        public Task<List<Teacher>?> GetTeachersAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<Teacher>>("api/Teacher", JsonOptions),
                "GET api/Teacher");

        public Task<Teacher?> CreateTeacherAsync(Teacher model)
            => SendAsync(async () =>
            {
                var resp = await _http.PostAsJsonAsync("api/Teacher", model, JsonOptions);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadFromJsonAsync<Teacher>(JsonOptions);
            }, "POST api/Teacher");

        public Task<bool> UpdateTeacherAsync(int id, Teacher model)
            => SendBoolAsync(async () =>
                (await _http.PutAsJsonAsync($"api/Teacher/{id}", model, JsonOptions)).IsSuccessStatusCode,
                $"PUT api/Teacher/{id}");

        public Task DeleteTeacherAsync(int id)
            => SendVoidAsync(() => _http.DeleteAsync($"api/Teacher/{id}"),
                $"DELETE api/Teacher/{id}");

        public Task<List<Schedule>?> GetScheduleAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<Schedule>>("api/Schedule", JsonOptions),
                "GET api/Schedule");

        public Task<Schedule?> CreateScheduleAsync(Schedule model)
            => SendAsync(async () =>
            {
                var resp = await _http.PostAsJsonAsync("api/Schedule", model, JsonOptions);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadFromJsonAsync<Schedule>(JsonOptions);
            }, "POST api/Schedule");

        public Task<bool> UpdateScheduleAsync(int id, Schedule model)
            => SendBoolAsync(async () =>
                (await _http.PutAsJsonAsync($"api/Schedule/{id}", model, JsonOptions)).IsSuccessStatusCode,
                $"PUT api/Schedule/{id}");

        public Task DeleteScheduleAsync(int id)
            => SendVoidAsync(() => _http.DeleteAsync($"api/Schedule/{id}"),
                $"DELETE api/Schedule/{id}");

        // ---------- Substitution ----------
        public Task<List<Substitution>?> GetSubstitutionsAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<Substitution>>("api/Substitution", JsonOptions),
                "GET api/Substitution");

        public Task<Substitution?> CreateSubstitutionAsync(Substitution model)
            => SendAsync(async () =>
            {
                var resp = await _http.PostAsJsonAsync("api/Substitution", model, JsonOptions);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadFromJsonAsync<Substitution>(JsonOptions);
            }, "POST api/Substitution");

        public Task<bool> UpdateSubstitutionAsync(int id, Substitution model)
            => SendBoolAsync(async () =>
                (await _http.PutAsJsonAsync($"api/Substitution/{id}", model, JsonOptions)).IsSuccessStatusCode,
                $"PUT api/Substitution/{id}");

        public Task DeleteSubstitutionAsync(int id)
            => SendVoidAsync(() => _http.DeleteAsync($"api/Substitution/{id}"),
                $"DELETE api/Substitution/{id}");

        public Task<List<Roles>?> GetRolesAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<Roles>>("api/Roles", JsonOptions),
                "GET api/Roles");

        public Task<List<Sectors>?> GetSectorsAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<Sectors>>("api/Sectors", JsonOptions),
                "GET api/Sectors");

        public Task<Sectors?> CreateSectorAsync(Sectors model)
            => SendAsync(async () =>
            {
                var resp = await _http.PostAsJsonAsync("api/Sectors", model, JsonOptions);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadFromJsonAsync<Sectors>(JsonOptions);
            }, "POST api/Sectors");

        public Task<bool> UpdateSectorAsync(int id, Sectors model)
            => SendBoolAsync(async () =>
                (await _http.PutAsJsonAsync($"api/Sectors/{id}", model, JsonOptions)).IsSuccessStatusCode,
                $"PUT api/Sectors/{id}");

        public Task DeleteSectorAsync(int id)
            => SendVoidAsync(() => _http.DeleteAsync($"api/Sectors/{id}"),
                $"DELETE api/Sectors/{id}");

        public Task<List<TeacherSubjects>?> GetTeacherSubjectsAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<TeacherSubjects>>("api/TeacherSubjects", JsonOptions),
                "GET api/TeacherSubjects");

        public Task<TeacherSubjects?> CreateTeacherSubjectAsync(TeacherSubjects model)
            => SendAsync(async () =>
            {
                var resp = await _http.PostAsJsonAsync("api/TeacherSubjects", model, JsonOptions);
                resp.EnsureSuccessStatusCode();
                return await resp.Content.ReadFromJsonAsync<TeacherSubjects>(JsonOptions);
            }, "POST api/TeacherSubjects");

        public Task<bool> UpdateTeacherSubjectAsync(int id, TeacherSubjects model)
            => SendBoolAsync(async () =>
                (await _http.PutAsJsonAsync($"api/TeacherSubjects/{id}", model, JsonOptions)).IsSuccessStatusCode,
                $"PUT api/TeacherSubjects/{id}");

        public Task DeleteTeacherSubjectAsync(int id)
            => SendVoidAsync(() => _http.DeleteAsync($"api/TeacherSubjects/{id}"),
                $"DELETE api/TeacherSubjects/{id}");

        public Task<List<TypeRooms>?> GetTypeRoomsAsync()
            => SendAsync(() => _http.GetFromJsonAsync<List<TypeRooms>>("api/TypeRooms", JsonOptions),
                "GET api/TypeRooms");
    }
}
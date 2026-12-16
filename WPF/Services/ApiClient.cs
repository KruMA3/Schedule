using System.Net.Http;
using System.Net.Http.Json;
using Share.Models;

namespace WPF.Services
{
    public class ApiClient
    {
        private readonly HttpClient _http;

        public ApiClient(string baseUrl = "https://localhost:7079")
        {
            _http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        }

        public Task<List<Disciplines>?> GetDisciplinesAsync()
            => _http.GetFromJsonAsync<List<Disciplines>>("api/Disciplines");

        public async Task<Disciplines?> CreateDisciplineAsync(Disciplines model)
        {
            var resp = await _http.PostAsJsonAsync("api/Disciplines", model);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<Disciplines>();
        }

        public async Task<bool> UpdateDisciplineAsync(int id, Disciplines model)
            => (await _http.PutAsJsonAsync($"api/Disciplines/{id}", model)).IsSuccessStatusCode;

        public Task DeleteDisciplineAsync(int id)
            => _http.DeleteAsync($"api/Disciplines/{id}");

        public Task<List<Group>?> GetGroupsAsync()
            => _http.GetFromJsonAsync<List<Group>>("api/Group");

        public async Task<Group?> CreateGroupAsync(Group model)
        {
            var resp = await _http.PostAsJsonAsync("api/Group", model);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<Group>();
        }

        public async Task<bool> UpdateGroupAsync(int id, Group model)
            => (await _http.PutAsJsonAsync($"api/Group/{id}", model)).IsSuccessStatusCode;

        public Task DeleteGroupAsync(int id)
            => _http.DeleteAsync($"api/Group/{id}");

        public Task<List<Rooms>?> GetRoomsAsync()
            => _http.GetFromJsonAsync<List<Rooms>>("api/Rooms");

        public async Task<Rooms?> CreateRoomAsync(Rooms model)
        {
            var resp = await _http.PostAsJsonAsync("api/Rooms", model);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<Rooms>();
        }

        public async Task<bool> UpdateRoomAsync(int id, Rooms model)
            => (await _http.PutAsJsonAsync($"api/Rooms/{id}", model)).IsSuccessStatusCode;

        public Task DeleteRoomAsync(int id)
            => _http.DeleteAsync($"api/Rooms/{id}");

        public Task<List<Teacher>?> GetTeachersAsync()
            => _http.GetFromJsonAsync<List<Teacher>>("api/Teacher");

        public async Task<Teacher?> CreateTeacherAsync(Teacher model)
        {
            var resp = await _http.PostAsJsonAsync("api/Teacher", model);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<Teacher>();
        }

        public async Task<bool> UpdateTeacherAsync(int id, Teacher model)
            => (await _http.PutAsJsonAsync($"api/Teacher/{id}", model)).IsSuccessStatusCode;

        public Task DeleteTeacherAsync(int id)
            => _http.DeleteAsync($"api/Teacher/{id}");

        public Task<List<Schedule>?> GetScheduleAsync()
            => _http.GetFromJsonAsync<List<Schedule>>("api/Schedule");

        public async Task<Schedule?> CreateScheduleAsync(Schedule model)
        {
            var resp = await _http.PostAsJsonAsync("api/Schedule", model);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<Schedule>();
        }

        public async Task<bool> UpdateScheduleAsync(int id, Schedule model)
            => (await _http.PutAsJsonAsync($"api/Schedule/{id}", model)).IsSuccessStatusCode;

        public Task DeleteScheduleAsync(int id)
            => _http.DeleteAsync($"api/Schedule/{id}");

        public Task<List<Substitution>?> GetSubstitutionsAsync()
            => _http.GetFromJsonAsync<List<Substitution>>("api/Substitution");

        public async Task<Substitution?> CreateSubstitutionAsync(Substitution model)
        {
            var resp = await _http.PostAsJsonAsync("api/Substitution", model);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<Substitution>();
        }

        public async Task<bool> UpdateSubstitutionAsync(int id, Substitution model)
            => (await _http.PutAsJsonAsync($"api/Substitution/{id}", model)).IsSuccessStatusCode;

        public Task DeleteSubstitutionAsync(int id)
            => _http.DeleteAsync($"api/Substitution/{id}");

        public Task<List<Roles>?> GetRolesAsync()
            => _http.GetFromJsonAsync<List<Roles>>("api/Roles");

        public Task<List<Sectors>?> GetSectorsAsync()
            => _http.GetFromJsonAsync<List<Sectors>>("api/Sectors");

        public async Task<Sectors?> CreateSectorAsync(Sectors model)
        {
            var resp = await _http.PostAsJsonAsync("api/Sectors", model);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<Sectors>();
        }

        public async Task<bool> UpdateSectorAsync(int id, Sectors model)
            => (await _http.PutAsJsonAsync($"api/Sectors/{id}", model)).IsSuccessStatusCode;

        public Task DeleteSectorAsync(int id)
            => _http.DeleteAsync($"api/Sectors/{id}");

        public Task<List<TeacherSubjects>?> GetTeacherSubjectsAsync()
            => _http.GetFromJsonAsync<List<TeacherSubjects>>("api/TeacherSubjects");

        public async Task<TeacherSubjects?> CreateTeacherSubjectAsync(TeacherSubjects model)
        {
            var resp = await _http.PostAsJsonAsync("api/TeacherSubjects", model);
            resp.EnsureSuccessStatusCode();
            return await resp.Content.ReadFromJsonAsync<TeacherSubjects>();
        }

        public async Task<bool> UpdateTeacherSubjectAsync(int id, TeacherSubjects model)
            => (await _http.PutAsJsonAsync($"api/TeacherSubjects/{id}", model)).IsSuccessStatusCode;

        public Task DeleteTeacherSubjectAsync(int id)
            => _http.DeleteAsync($"api/TeacherSubjects/{id}");

        public Task<List<TypeRooms>?> GetTypeRoomsAsync()
            => _http.GetFromJsonAsync<List<TypeRooms>>("api/TypeRooms");
    }
}
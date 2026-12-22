using System.Text.Json.Serialization;

namespace Share.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public int RoleId { get; set; }

        [JsonIgnore]
        public Roles Role { get; set; } = null!;
    }
}
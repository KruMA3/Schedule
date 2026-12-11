using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.Models
{
    public class TeacherSubjects
    {
        public int Id { get; set; }
        public string SubjectsId { get; set; }
        public string TeacherId { get; set; }
        public int GroupId { get; set; }
    }
}

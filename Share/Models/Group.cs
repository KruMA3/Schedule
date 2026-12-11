using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specialty { get; set; }
        public DateTime EnrollmentYear { get; set; }
        public int Year { get; set; }
        public int GroupNumber { get; set; }
        public int Count { get; set;  }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Share.Models
{
    public class AcademicTerm
    {
        public string Id { get; set; }
        public string AcademicYears { get; set; }
        public  int NumberSemester { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}

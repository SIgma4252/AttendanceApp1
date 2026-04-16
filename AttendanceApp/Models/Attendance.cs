using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttendanceApp.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ModuleId { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
        public virtual Student Student { get; set; }
        public virtual Module Module { get; set; }
    }
}

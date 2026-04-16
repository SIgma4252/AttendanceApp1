using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttendanceApp.Models
{
    public class Module
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public int TeacherId { get; set; }
        public virtual User Teacher { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Core.Models
{
    public class WorkSchedule
    {
        public int Id { get; set; }

        public DateOnly WorkDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public int MedicalEmployeeId { get; set; }
        public MedicalEmployee MedicalEmployee { get; set; } = null!;
    }
}

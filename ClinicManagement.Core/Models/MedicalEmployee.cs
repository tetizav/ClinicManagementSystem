using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Core.Models
{
    public class MedicalEmployee
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public int WorkStartYear { get; set; }

        public List<MedicalProcedure> Procedures { get; set; } = new();
        public List<WorkSchedule> WorkSchedules { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
        
    }
}

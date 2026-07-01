using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Core.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        public int MedicalEmployeeId { get; set; }
        public MedicalEmployee MedicalEmployee { get; set; } = null!;

        public int OfficeId { get; set; }
        public Office Office { get; set; } = null!;

        public int MedicalProcedureId { get; set; }
        public MedicalProcedure MedicalProcedure { get; set; } = null!;
    }
}

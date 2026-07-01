using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Core.Models
{
    public class Office
    {
        public int Id { get; set; }
        public string Number { get; set; } = "";

        public List<Appointment> Appointments { get; set; } = new();
        public List<MedicalProcedure> Procedures { get; set; } = new();
    }
}

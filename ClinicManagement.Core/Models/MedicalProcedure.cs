using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Core.Models
{
    public class MedicalProcedure
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";
        public int DurationMinutes { get; set; }

        public List<MedicalEmployee> Employees { get; set; } = new();
        public List<Office> Offices { get; set; } = new();
    }
}

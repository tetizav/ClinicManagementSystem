using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClinicManagement.Core.Models
{
    public class AuthorizedPerson
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";
        public bool CanReceiveHealthInfo { get; set; }
        public bool CanReceiveDocumentation { get; set; }

        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;
    }
}

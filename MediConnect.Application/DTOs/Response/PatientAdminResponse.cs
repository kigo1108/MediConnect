using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class PatientAdminResponse
    {
        public Guid PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public int TotalAppointments { get; set; }

        public bool IsLocked { get; set; }
        public DateTime CreatedAt { get; set; }




    }
}

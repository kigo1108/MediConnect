using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class WaitingPatientResponse
    {
        public Guid AppointmentId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int? QueueNumber { get; set; }
        public TimeSpan AppointmentTime { get; set; } // Giờ dự kiến khám
    }
}

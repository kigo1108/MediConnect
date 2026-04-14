using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Request
{
    public class RescheduleRequest
    {
        public Guid AppointmentId { get; set; }
        public DateTime NewAppointmentDate { get; set; }
    }
}

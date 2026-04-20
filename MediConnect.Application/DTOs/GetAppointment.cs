using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection.Emit;
using System.Text;

namespace MediConnect.Application.DTOs
{
    public class GetAppointment
    {
        public string PatientName { get; set; }=string.Empty;
        public string DepartmentName { get; set; }=string.Empty;
        public string? DoctorName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public Guid AppointmentId { get; set; }
        public int? QueueNumber { get; set; }
        public string Status { get; set; }
    }
}

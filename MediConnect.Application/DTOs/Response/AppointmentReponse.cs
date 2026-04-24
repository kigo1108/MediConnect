using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Response
{
    public class AppointmentReponse
    {

       public Guid AppointmentId { get; set; }
        public Guid PatientId {  get; set; }
        public Guid? DoctorId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}

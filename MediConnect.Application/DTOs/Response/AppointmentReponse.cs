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
        public string PatientName { get; set; }
        public string DoctorName {  get; set; }
        public string DepartmentName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}

using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.DTOs.Request
{
    public class CreateAppointmentRequest
    {
        //public Guid PatientId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid? DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
    }
}

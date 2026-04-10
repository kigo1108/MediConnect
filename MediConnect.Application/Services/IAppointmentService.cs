using MediConnect.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Services
{
    public interface IAppointmentService
    {
        Task CheckInPatientAsync(Guid appointmentId, int queueNumber);
        Task<Guid> CreareAppoimentAsync(Guid PatientId, CreateAppointmentRequest request);
    }
}

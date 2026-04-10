using MediConnect.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Services
{
    public interface IAppointmentService
    {
        Task<List<GetAppointment>> GetAllAppointment(Guid Id);
        Task<int> CheckInPatientAsync(Guid appointmentId);
        Task<Guid> CreareAppoimentAsync(Guid PatientId, CreateAppointmentRequest request);
    }
}

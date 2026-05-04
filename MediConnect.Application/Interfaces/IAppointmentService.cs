using MediConnect.Application.DTOs;
using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IAppointmentService
    {
        Task<List<GetAppointment>> GetAllAppointment(Guid Id);
        Task<int> CheckInPatientAsync(Guid appointmentId, Guid currentPatientId);
        Task<Guid> CreateAppoimentAsync(Guid PatientId, CreateAppointmentRequest request);
        Task<List<WaitingPatientResponse>> GetWaitingPatientsForDoctorAsync(Guid doctorId);
        Task<List<MedicalHistoryResponse>> GetPatientMedicalHistoryAsync(Guid patientId);
        Task<bool> RescheduleAppointmentAsync(Guid patientId, RescheduleRequest request);
        Task<AppointmentReponse> GetAppointmentByIdAsync(Guid appointmentId);
        Task<bool> CancelAppointmentAsync(Guid patientId, Guid appointmentId);
    }
}

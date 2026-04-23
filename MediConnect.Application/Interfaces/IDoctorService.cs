using MediConnect.Application.DTOs;
using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Interfaces
{
    public interface IDoctorService
    {
        Task<List<DoctorResponse>> GetAllDoctorsAsync();
        //Task<Guid> CreateDoctorAsync(AssignRoleRequest request);
        Task<MedicalResponse> CompleteExaminationAsync(Guid DoctorID, CreateMedicalRecordRequest request);
        Task<bool> MarkMedicalRecordAsync(Guid medicalRecordId);
        Task<bool> UpdateDoctorAsync(UpdateDoctorRequest request);
        Task<bool> UpdateMedicalRecordAsync(Guid doctorId, UpdateMedicalRecord request);
        Task<List<object>> GetPatientHistorySummaryAsync(Guid patientId);
        Task<GetMedicalRecordReponse> GetMedicalRecordDetailForDoctorAsync(Guid medicalRecordId);
        Task<List<MedicalResponse>> GetMedicalRecordsByStatusAsync(Guid doctorId, bool isDraft);
        Task<bool> UpdateDoctorProfileAsync(Guid doctorId, UpdateDoctorProfileRequest request);
        Task<DoctorProfileResponse> GetMyProfileAsync(Guid doctorId);



    }
}

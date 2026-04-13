using MediConnect.Application.DTOs;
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
    }
}

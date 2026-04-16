using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace MediConnect.Application.Services
{
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IUnitOfWork _unitOfWork;
        public PatientService(IGenericRepository<Patient> patientRepository,  IUnitOfWork unitOfWork )
        {
            _patientRepository = patientRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PatientReponse> GetMyProfile(Guid Id)
        {
            var patient = await _patientRepository.GetByIdAsync(Id);
            return new PatientReponse
            {
                FullName=patient.FullName,
                DateOfBirth =patient.DateOfBirth,
                NationalId = patient.NationalId,
                PhoneNumber = patient.PhoneNumber,
                sex = patient.IsMale == true ? "Nam" : "Nữ"
            };
            
        }

        public async Task<bool> UpdateProfilePatientAsync(Guid Id, UpdatePatientProfileRequest request)
        {
            var patient = await _patientRepository.GetByIdAsync(Id);
            if (patient == null)
            {
                
                throw new KeyNotFoundException($"không tìm thấy bệnh nhân có id: {Id}");
                return false;
            }
            patient.UpdatePatient(request.date, request.nationalId, request.phoneNumber, request.isMale );
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
    
}

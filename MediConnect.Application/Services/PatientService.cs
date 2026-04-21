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
        private readonly IGenericRepository<MedicalRecord> _medicalRecordRepository;
        private readonly IGenericRepository<Medicine> _medicineRepository;
        private readonly IUnitOfWork _unitOfWork;
        public PatientService(IGenericRepository<Patient> patientRepository,  IUnitOfWork unitOfWork, IGenericRepository<MedicalRecord> medicalRecordRepository, IGenericRepository<Medicine> medicineRepository)
        {
            _patientRepository = patientRepository;
            _unitOfWork = unitOfWork;
                _medicalRecordRepository = medicalRecordRepository;
            _medicineRepository = medicineRepository;
        }

        public async Task<GetMedicalRecordReponse> GetMedicalRecordAsync(Guid id,Guid MedicalRecordId)
        {
            var records = await _medicalRecordRepository.FindAsync(m => m.Id == MedicalRecordId && m.Status == RecordStatus.Completed,
            m => m.Appointment,
            m => m.Appointment.Patient,
            m => m.PrescriptionDetails,
            m => m.RecordAttachment);

            var record = records.FirstOrDefault();
            if (record == null)
            {
                throw new KeyNotFoundException("Không tìm thấy Bệnh án này!");
            }

            if (record.Appointment.PatientId !=id) {throw new UnauthorizedAccessException("Bạn không có quyền truy cập vào Bệnh án này!"); }


            var reponse = new GetMedicalRecordReponse
            {
                DoctorName = record.DoctorName,
                PatientName = record.Appointment.Patient.FullName,
                Date = record.CreatedAt,
                Symptoms = record.Symptoms,
                Diagnosis = record.Diagnosis,


                Attachments = record.RecordAttachment.Select(a => new GetMedicalRecordReponse.MedicalRecordAttachmentRequest
                {
                    FileUrl = a.FileUrl,
                    Description = a.Description
                }).ToList(),

                Medicines = new List<GetMedicalRecordReponse.PrescriptionItemRequest>()
            };
            if (record.PrescriptionDetails != null && record.PrescriptionDetails.Any())
            {
                foreach (var detail in record.PrescriptionDetails)
                {
                    var medicine = await _medicineRepository.GetByIdAsync(detail.MedicineId);
                    reponse.Medicines.Add(new GetMedicalRecordReponse.PrescriptionItemRequest
                    {
                        MedicineName = medicine != null ? medicine.Name : "Thuốc không xác định",
                        Quantity = detail.Quantity,
                        Instructions = detail.Instructions,
                        TotalPrice = detail.TotalPrice.ToString("N0") + " VNĐ"
                    });
                }
            }
            return reponse;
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

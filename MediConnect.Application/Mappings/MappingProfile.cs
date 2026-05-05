using AutoMapper;
using MediConnect.Application.DTOs;
using MediConnect.Application.DTOs.Response;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MediConnect.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Doctor, DoctorResponse>()
                .ForMember(dest => dest.specialName, opt => opt.MapFrom(src => src.Specialty))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name ?? "Chưa phân khoa"));

            CreateMap<User, UserResponse>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));

            CreateMap<Patient, PatientAdminResponse>()
                .ForMember(dest => dest.PatientId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.TotalAppointments, opt => opt.MapFrom(src => src.Appointments !=null ? src.Appointments.Count :0 ))
                .ForMember(dest => dest.IsLocked, opt => opt.MapFrom(src => src.User != null ? src.User.IsLocked : false))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.User != null ? src.User.CreatedAt : DateTime.UtcNow));

            CreateMap<Appointment, GetAppointment>()
                .ForMember(d => d.PatientName, opt => opt.MapFrom(s => s.Patient.FullName ?? "N/A"))
                .ForMember(d => d.DepartmentName, opt => opt.MapFrom(s =>s.Department.Name ?? "không có khoa"))
                .ForMember(d => d.DoctorName, opt => opt.MapFrom(s =>s.Doctor.FullName ?? "Chưa Xắp xếp Bác sĩ"))
                .ForMember(dest => dest.AppointmentId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));


            CreateMap<Appointment, WaitingPatientResponse>()
                .ForMember(dest => dest.AppointmentId, opt => opt.MapFrom(src => src.Id))
                .ForMember(d => d.PatientName, opt => opt.MapFrom(s => s.Patient.FullName ?? "N/A"))
                .ForMember(dest => dest.AppointmentTime, opt => opt.MapFrom(src => src.AppointmentDate.TimeOfDay));

            CreateMap<Appointment, MedicalHistoryResponse>()
                .ForMember(d => d.AppointmentId, opt => opt.MapFrom(s => s.Id))
                .ForMember(d => d.DepartmentName, opt => opt.MapFrom(s => s.Department != null
                    ? (s.Department.IsDeleted ? $"{s.Department.Name} (Đã xóa)" : s.Department.Name)
                    : "Khoa không xác định"))
                .ForMember(d => d.MedicalRecordId, opt => opt.MapFrom(s => s.MedicalRecord != null ? s.MedicalRecord.Id : Guid.Empty))
                .ForMember(d => d.DoctorName, opt => opt.MapFrom(s => s.Doctor != null ? s.Doctor.FullName : "chưa xắp xếp"))
                .ForMember(d => d.Symptoms, opt => opt.MapFrom(s => s.MedicalRecord != null ? s.MedicalRecord.Symptoms : "N/A"))
                .ForMember(d => d.Diagnosis, opt => opt.MapFrom(s => s.MedicalRecord != null ? s.MedicalRecord.Diagnosis : "N/A"));

            CreateMap<MedicalRecord, MedicalResponse>()
                .ForMember(dest => dest.id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Appointment.Patient.FullName ?? "N/A"))
                .ForMember(dest => dest.RecordStatus, opt => opt.MapFrom(src => src.Status));

            CreateMap<Doctor, DoctorProfileResponse>()
                .ForMember(dest => dest.Number, opt => opt.MapFrom(src => src.PhoneNumber));


            CreateMap<Invoice, InvoiceResponse>()
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.MedicalrRecord.Appointment.Patient.FullName ?? "N/A"))
                .ForMember(dest => dest.IsPaid, opt => opt.MapFrom(src => src.PaymentStatus))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.MedicalrRecord.CreatedAt));


            CreateMap<Patient, PatientReponse>()
                .ForMember(dest => dest.sex, opt => opt.MapFrom(src => src.IsMale == true ? "Nam" : "Nữ"));


            CreateMap<Medicine, MedicineResponse>();


            CreateMap<Department, DepartmentResponse>();


            CreateMap<Appointment, AppointmentReponse>()
                .ForMember(dest => dest.AppointmentId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient != null ? src.Patient.FullName : "N/A"))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor != null ? src.Doctor.FullName : "N/A"))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.Name : "N/A"));
            CreateMap<Doctor, DoctorResponse>()
                .ForMember(dest => dest.specialName, opt => opt.MapFrom(src => src.Specialty)) // Đổi tên thuộc tính theo DTO
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.Name : "Chưa phân khoa"));


            CreateMap<DoctorSchedule, ScheduleResponse>()
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor != null ? src.Doctor.FullName : "N/A"));



        }
    }
}

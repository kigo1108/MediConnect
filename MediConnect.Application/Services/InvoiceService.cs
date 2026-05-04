using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;

namespace MediConnect.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IGenericRepository<Invoice> _invoiceRepository;
        private readonly IGenericRepository<MedicalRecord> _medicalRecordRepository;
        private readonly IGenericRepository<User> _userRepository;
        private readonly INotificationService _notificationService;
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceService(IGenericRepository<Invoice> invoiceReposytory, IUnitOfWork unitOfWork,
            IGenericRepository<MedicalRecord> medicalRecordRepository, INotificationService notificationService,
            IGenericRepository<User> userRepository)
        {
            _invoiceRepository = invoiceReposytory;
            _medicalRecordRepository = medicalRecordRepository;
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _userRepository = userRepository;
        }

        public async Task<bool> ConfirmPaymentAsync(Guid invoiceId)
        {
            var invoices = await _invoiceRepository.FindAsync(
                i => i.Id == invoiceId,
                i => i.MedicalrRecord!,                    // Nạp bệnh án
                i => i.MedicalrRecord.Appointment!,        // Nạp lịch hẹn
                i => i.MedicalrRecord.Appointment.Patient! // Nạp bệnh nhân
            );
            var invoice = invoices.FirstOrDefault();
            if (invoice == null) return false;

            invoice.MarkAsPaid();

            await _unitOfWork.SaveChangesAsync();
            await _notificationService.SendNotificationAsync(invoice.MedicalrRecord.Appointment.PatientId,"Hóa Đơn",$"Hóa Đơn {invoiceId} của bạn đã được thanh toán thành công",
                "Invoice");

            return true;
        }

        public async Task<List<InvoiceResponse>> GetInvoicesByPatientAsync(Guid patientId, bool onlyUnpaid = false)
        {
            // 1. Tìm các MedicalRecords của bệnh nhân
            var medicalRecords = await _medicalRecordRepository.FindAsync(
                m => m.Appointment.PatientId == patientId,
                m => m.Appointment,
                m => m.Appointment.Patient
            );

            var recordIds = medicalRecords.Select(m => m.Id).ToList();

            // 2. Lọc ngay từ Database dựa trên tham số truyền vào
            var invoices = await _invoiceRepository.FindAsync(
                i => recordIds.Contains(i.MedicalRecordId) && (!onlyUnpaid || i.PaymentStatus == "Unpaid")
            );
            return invoices.Select(i =>
            {
                // Tìm bệnh án tương ứng để lấy thông tin bệnh nhân và ngày tạo
                var record = medicalRecords.FirstOrDefault(m => m.Id == i.MedicalRecordId);

                return new InvoiceResponse
                {
                    Id = i.Id,
                    MedicalRecordId = i.MedicalRecordId,
                    // Kiểm tra null để tránh lỗi crash nếu không tìm thấy record
                    PatientName = record?.Appointment?.Patient?.FullName ?? "N/A",
                    ConsultationFee = i.ConsultationFee,
                    MedicineFee = i.MedicineFee,
                    SubclinicalFee = i.SubclinicalFee,
                    // Gán trạng thái thanh toán từ Entity sang DTO
                    IsPaid = i.PaymentStatus,
                    CreatedAt = record?.CreatedAt ?? DateTime.MinValue
                };
            }).OrderByDescending(i => i.CreatedAt).ToList();
        }

      


        // 1. Dành cho BỆNH NHÂN: Gửi yêu cầu thanh toán
        public async Task<bool> RequestPaymentAsync(Guid invoiceId)
        {
            var invoices = await _invoiceRepository.FindAsync(
                i => i.Id == invoiceId,
                i => i.MedicalrRecord!,                    // Nạp bệnh án
                i => i.MedicalrRecord.Appointment!,        // Nạp lịch hẹn
                i => i.MedicalrRecord.Appointment.Patient! // Nạp bệnh nhân
            );
            var invoice = invoices.FirstOrDefault();
            if (invoice == null) return false;

            // Chuyển trạng thái sang Pending
            invoice.SetPending();
            
            await _invoiceRepository.UpdateAsync(invoice);
            await _unitOfWork.SaveChangesAsync();
            var admins = await _userRepository.FindAsync(a => a.Roles.Contains("Admin"));

            //TỐI ƯU HIỆU NĂNG: GỬI THÔNG BÁO SONG SONG CÙNG LÚC
            var notificationTasks = admins.Select(admin =>
                _notificationService.SendNotificationAsync(
                    admin.Id,
                    "Yêu cầu thanh toán",
                    $"Bệnh nhân {invoice.MedicalrRecord.Appointment.Patient.FullName} vừa gửi yêu cầu thanh toán cho hóa đơn {invoiceId}. Vui lòng kiểm tra và xác nhận.",
                    "Invoice"
                )
            );

            // Chạy tất cả các task gửi thông báo cùng một thời điểm
            await Task.WhenAll(notificationTasks);
            return true;
        }

         //2. Dành cho ADMIN / THU NGÂN: Lấy danh sách đang chờ duyệt
        public async Task<List<InvoiceResponse>> GetPendingInvoicesAsync()
        {
            // Lọc trực tiếp những hóa đơn có chữ "Pending"
            var pendingInvoices = await _invoiceRepository.FindAsync(
                i => i.PaymentStatus == "Pending",
                i => i.MedicalrRecord,
                i => i.MedicalrRecord.Appointment,
                i => i.MedicalrRecord.Appointment.Patient
            );

            return pendingInvoices.Select(i => new InvoiceResponse
            {
                Id = i.Id,
                MedicalRecordId = i.MedicalRecordId,
                PatientName = i.MedicalrRecord.Appointment.Patient.FullName,
                ConsultationFee = i.ConsultationFee,
                MedicineFee = i.MedicineFee,
                SubclinicalFee = i.SubclinicalFee,
                IsPaid = i.PaymentStatus, // Sẽ mang giá trị "Pending"
                CreatedAt = i.MedicalrRecord.CreatedAt // Lấy ngày tạo từ MedicalRecord để xếp theo thứ tự yêu cầu
            }).OrderBy(i => i.CreatedAt).ToList(); // Xếp ai yêu cầu trước thì lên đầu
        }
    }
    }

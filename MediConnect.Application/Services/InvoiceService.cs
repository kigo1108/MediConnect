using AutoMapper;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Helpers;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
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
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceService(IGenericRepository<Invoice> invoiceReposytory, IUnitOfWork unitOfWork,
            IGenericRepository<MedicalRecord> medicalRecordRepository, INotificationService notificationService,
            IGenericRepository<User> userRepository, IMapper mapper, IConfiguration config)
        {
            _invoiceRepository = invoiceReposytory;
            _medicalRecordRepository = medicalRecordRepository;
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _userRepository = userRepository;
            _mapper = mapper;
            _config = config;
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
                i => recordIds.Contains(i.MedicalRecordId) && (!onlyUnpaid || i.PaymentStatus == "Unpaid"),
                i => i.MedicalrRecord,
                i => i.MedicalrRecord.Appointment,
                i => i.MedicalrRecord.Appointment.Patient
            );
            var mappedInvoices = _mapper.Map<List<InvoiceResponse>>(invoices);
            return mappedInvoices.OrderByDescending(i => i.CreatedAt).ToList();
        }

      


        public async Task<string> CreatePaymentUrlAsync(Guid invoiceId, string ipAddress)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);
            if (invoice == null || invoice.PaymentStatus == "Paid") throw new InvalidCastException("Hóa đơn không hợp lệ hoặc đã thanh toán.");
            var vnpay = new VnPayLibrary();

            //nạp cấu hình từ appsettings
            vnpay.AddRequestData("vnp_Version", "2.1.0");
            vnpay.AddRequestData("vnp_Command", "pay");
            vnpay.AddRequestData("vnp_TmnCode", _config["VnPay:TmnCode"]);
            vnpay.AddRequestData("vnp_Amount", ((long)(invoice.TotalAmount * 100)).ToString());
            vnpay.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            vnpay.AddRequestData("vnp_CurrCode", "VND");
            vnpay.AddRequestData("vnp_IpAddr", ipAddress);
            vnpay.AddRequestData("vnp_Locale", "vn");
            vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan hoa don {invoice.Id}");
            vnpay.AddRequestData("vnp_OrderType", "other"); // Loại hàng hóa y tế
            vnpay.AddRequestData("vnp_ReturnUrl", _config["VnPay:ReturnUrl"]);
            string uniqueTxnRef = $"{invoice.Id}_{DateTime.Now.Ticks}";
            vnpay.AddRequestData("vnp_TxnRef", uniqueTxnRef);

            string paymentUrl = vnpay.CreateRequestUrl(_config["VnPay:BaseUrl"], _config["VnPay:HashSecret"]);
            return paymentUrl;

        }

        public async Task<bool> ProcessVnPayReturnAsync(IQueryCollection collections)
        {
            var vnpay = new VnPayLibrary();
            foreach (var (key, value) in collections)
            {
                if (!string.IsNullOrEmpty(key) && key.StartsWith("vnp_"))
                {
                    vnpay.AddResponseData(key, value.ToString());
                }
            }

            string vnp_TxnRef = vnpay.GetResponseData("vnp_TxnRef");
            string vnp_SecureHash = collections.FirstOrDefault(p => p.Key == "vnp_SecureHash").Value.ToString();
            string vnp_ResponseCode = vnpay.GetResponseData("vnp_ResponseCode");

            bool checkSignature = vnpay.ValidateSignature(vnp_SecureHash, _config["VnPay:HashSecret"]);

            if (!checkSignature) return false; // Có kẻ gian sửa URL!

            if (vnp_ResponseCode == "00") // 00 là thanh toán thành công
            {
                string originalInvoiceIdStr = vnp_TxnRef.Split('_')[0];

                var invoiceId = Guid.Parse(originalInvoiceIdStr);
                var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);

                if (invoice != null && invoice.PaymentStatus != "Paid")
                {
                    invoice.MarkAsPaid();
                    await _unitOfWork.SaveChangesAsync();
                    return true;
                }
            }
            return false;
        }
    }
    }
    

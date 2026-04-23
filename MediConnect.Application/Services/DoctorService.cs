using MediConnect.Application.DTOs;
using MediConnect.Application.DTOs.Request;
using MediConnect.Application.DTOs.Response;
using MediConnect.Application.Interfaces;
using MediConnect.Domain.Entities;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Text;

namespace MediConnect.Application.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Department> _departmentRepository;
        private readonly IGenericRepository<Appointment> _appointmentRepository;
        private readonly IGenericRepository<MedicalRecord> _medicalRecordRepository;
        private readonly IGenericRepository<Medicine> _medicineRepository;
        private readonly IGenericRepository<PrescriptionDetail> _prescriptionDetailRepository;
        private readonly IGenericRepository<MedicalRecordAttachment> _medicalRecordAttachmentRepository;
        private readonly IGenericRepository<Invoice> _invoiceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DoctorService(IGenericRepository<Doctor> doctorRepository, IGenericRepository<Department> departmentRepository, IUnitOfWork unitOfWork,
            IGenericRepository<Appointment> appointmentRepository, IGenericRepository<MedicalRecord> medicalRecordRepository, IGenericRepository<Invoice> invoiceRepository,
            IGenericRepository<Medicine> medicineRepository, IGenericRepository<PrescriptionDetail> predtailRepository, IGenericRepository<MedicalRecordAttachment> medicalRecordAttachmentRepository)
        {
            _doctorRepository = doctorRepository;
            _departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
            _invoiceRepository = invoiceRepository;
            _appointmentRepository = appointmentRepository;
            _medicalRecordRepository = medicalRecordRepository;
            _medicineRepository = medicineRepository;
            _prescriptionDetailRepository = predtailRepository;
            _medicalRecordAttachmentRepository = medicalRecordAttachmentRepository;
        }

        public async Task<MedicalResponse> CompleteExaminationAsync(Guid DoctorID, CreateMedicalRecordRequest request)
        {
            await _unitOfWork.BeginTransactionAsync();
            try
            {
                var appointments = await _appointmentRepository.FindAsync(
                                    a => a.Id == request.AppointmentId,
                                    a => a.Doctor, // Nạp thông tin bác sĩ
                                    a => a.Patient // Nạp thông tin bệnh nhân
                                );
                var appointment = appointments.FirstOrDefault();
                if (appointment == null)
                {
                    throw new KeyNotFoundException("Không tìm thấy cuộc hẹn này trong hệ thống!");
                }
                if (appointment.DoctorId != DoctorID)
                {
                    throw new InvalidOperationException("Bạn không có quyền ghi bệnh án này");
                }
                appointment.StartConsultation();
                var medicalRecord = new MedicalRecord(
                        request.AppointmentId,
                        appointment.Doctor.FullName,
                        request.Symptoms,
                        request.Diagnosis
                    );
                await _medicalRecordRepository.AddAsync(medicalRecord);
                // 2. KÊ ĐƠN THUỐC VÀ TRỪ KHO
                decimal totalPrescriptionPrice = 0; // Biến tính tổng tiền thuốc

                if (request.Medicines != null && request.Medicines.Any())
                {
                    foreach (var item in request.Medicines)
                    {
                        // 2.1. Lấy thuốc từ database lên kiểm tra
                        var medicine = await _medicineRepository.GetByIdAsync(item.MedicineId);
                        if (medicine == null)
                            throw new KeyNotFoundException($"Không tìm thấy thuốc có ID: {item.MedicineId}");
                        if (!medicine.IsActive)
                            throw new InvalidOperationException($"Thuốc {medicine.Name} hiện không được phép sử dụng trong bệnh viện.");

                        // 2.2. Trừ kho (Nếu hết thuốc, hàm này sẽ văng lỗi InvalidOperationException)
                        medicine.DecreaseStock(item.Quantity);

                        // 2.3. Tạo Chi tiết Đơn thuốc
                        var detail = new PrescriptionDetail(
                            medicalRecord.Id, // Link tới bệnh án vừa tạo
                            medicine.Id,      // Link tới thuốc
                            item.Quantity,
                            item.Instructions,
                            medicine.UnitPrice
                        );

                        await _prescriptionDetailRepository.AddAsync(detail);

                        // 2.4. Cộng dồn tiền thuốc (Để sau này ra Bill)
                        totalPrescriptionPrice += detail.TotalPrice;
                    }
                }
                // 3. Gắn ảnh lâm sàng nếu có
                if (request.Attachments != null && request.Attachments.Any())
                {
                    foreach (var att in request.Attachments)
                    {
                        var attachment = new MedicalRecordAttachment(medicalRecord.Id, att.FileUrl, att.Description);
                        await _medicalRecordAttachmentRepository.AddAsync(attachment);
                    }
                }
                appointment.Complete();
                // xuất hoad đơn viện phí khám
                decimal consultationFee = 200000; // Giả sử phí khám là 200k
                // phí chụp chiếu 150K 1 ảnh
                decimal subclinicalFee = (request.Attachments?.Count ?? 0) * 150000;

                // Tạo hóa đơn và lưu xuống database
                var invoice = new Invoice(
                    medicalRecord.Id,
                    consultationFee,
                    totalPrescriptionPrice,
                    subclinicalFee
                );
                await _invoiceRepository.AddAsync(invoice);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();
                return new MedicalResponse

                {

                    id = medicalRecord.Id,

                    AppointmentId = medicalRecord.AppointmentId,

                    DoctorName = appointment.Doctor.FullName,

                    PatientName = appointment.Patient.FullName,

                    Symptoms = medicalRecord.Symptoms,

                    Diagnosis = medicalRecord.Diagnosis,


                    RecordStatus = medicalRecord.Status

                };
            }
            catch (Exception)
            {
                await _unitOfWork.RollBackTransactionAsync();
                throw;
            }
        }





        public async Task<List<DoctorResponse>> GetAllDoctorsAsync()
        {
            var doctors = await _doctorRepository.FindAsync(
                d => true,
                d => d.Department);
            return doctors.Select(d => new DoctorResponse
            {
                Id = d.Id,
                DoctorId = d.DoctoId,
                FullName = d.FullName,
                specialName = d.Specialty,
                DepartmentName = d.Department != null ? d.Department.Name : "Chưa phân khoa"
            }).ToList();

        }

        public async Task<bool> UpdateDoctorAsync(UpdateDoctorRequest request)
        {
            var doctor = await _doctorRepository.GetByIdAsync(request.Id);
            if (doctor == null) throw new KeyNotFoundException("Không tìm thấy bác sĩ này trong hệ thống!");
            var department = await _departmentRepository.GetByIdAsync(request.DepartmentId);
            if (department == null) throw new KeyNotFoundException("Không tìm thấy Khoa này trong hệ thống!");
            doctor.Update(request.Specialty, request.DepartmentId);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
        public async Task<bool> MarkMedicalRecordAsync(Guid medicalRecordId)
        {
            var medicalRecord = await _medicalRecordRepository.GetByIdAsync(medicalRecordId);
            if (medicalRecord == null) throw new KeyNotFoundException("Không tìm thấy bệnh án này trong hệ thống!");
            if (medicalRecord.Status != RecordStatus.Draft) throw new InvalidOperationException("Chỉ được phép khóa bệnh án ở trạng thái nháp");
            medicalRecord.LockRecord();
            await _medicalRecordRepository.UpdateAsync(medicalRecord);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
            public async Task<bool> UpdateMedicalRecordAsync(Guid doctorId, UpdateMedicalRecord request)
            {
                // 1. Khởi động Transaction để bảo toàn dữ liệu
                await _unitOfWork.BeginTransactionAsync();
                try
                {
                    var medicalRecord = await _medicalRecordRepository.GetByIdAsync(request.Id);
                    if (medicalRecord == null) throw new KeyNotFoundException("Không tìm thấy bệnh án này trong hệ thống!");
                    if (medicalRecord.Status != RecordStatus.Draft) throw new InvalidOperationException("Chỉ được phép sửa bệnh án ở trạng thái nháp");
                    var doctor = await _doctorRepository.GetByIdAsync(doctorId);
                    if (doctor == null) throw new KeyNotFoundException("Không tìm thấy bác sĩ này trong hệ thống!");
                    medicalRecord.UpdateDiagnosis(doctor.FullName, request.Diagnosis, request.Prescription);

                    // Xử lý cập nhật đơn thuốc nếu có thay đổi
                    decimal totalPrescriptionPrice = 0;


                    // Xóa chi tiết đơn thuốc cũ
                    foreach (var detail in medicalRecord.PrescriptionDetails.ToList())
                    {
                        //trả lại thuốc vào kho
                        var medicine = await _medicineRepository.GetByIdAsync(detail.MedicineId);
                        if (medicine != null) medicine.UpdateStock(detail.Quantity);
                        await _prescriptionDetailRepository.DeleteAsync(detail.MedicineId);

                    }

                    // Thêm đơn thuốc mới nếu có
                    if (request.Medicines != null && request.Medicines.Any())
                    {
                        foreach (var item in request.Medicines)
                        {
                            var medicine = await _medicineRepository.GetByIdAsync(item.MedicineId);
                            if (medicine == null || !medicine.IsActive) throw new Exception($"Thuốc {item.MedicineId} không khả dụng.");

                            medicine.DecreaseStock(item.Quantity);
                            var detail = new PrescriptionDetail(
                                medicalRecord.Id,
                                medicine.Id,
                                item.Quantity,
                                item.Instructions,
                                medicine.UnitPrice
                            );
                            await _prescriptionDetailRepository.AddAsync(detail);
                            totalPrescriptionPrice += detail.TotalPrice;
                        }
                    }

                    // Xóa ảnh cũ
                    foreach (var att in medicalRecord.RecordAttachment.ToList())
                    {
                        await _medicalRecordAttachmentRepository.DeleteAsync(att.Id);
                    }

                    // Thêm ảnh lâm sàng mới nếu có
                    if (request.Attachments != null && request.Attachments.Any())
                    {
                        // Thêm ảnh mới
                        foreach (var att in request.Attachments)
                        {
                            var attachment = new MedicalRecordAttachment(medicalRecord.Id, att.FileUrl, att.Description);
                            await _medicalRecordAttachmentRepository.AddAsync(attachment);
                        }
                    }

                    // Cập Nhật lại Hóa Đơn
                    var invoices = await _invoiceRepository.FindAsync(i => i.MedicalRecordId == medicalRecord.Id);
                    var invoice = invoices.FirstOrDefault();
                    if (invoice != null)
                    {
                        decimal consultationFee = 200000; // Giả sử phí khám là 200k
                        decimal subclinicalFee = (request.Attachments?.Count ?? 0) * 150000;

                        invoice.UpdateTotalAmout(consultationFee, totalPrescriptionPrice, subclinicalFee);
                    }

                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();
                    return true;
                }
                catch (Exception)
                {
                    await _unitOfWork.RollBackTransactionAsync();
                    throw;
                }
            }
        

        public async Task<List<object>> GetPatientHistorySummaryAsync(Guid patientId)
        {
            var appointments = await _appointmentRepository.FindAsync(
                a => a.PatientId == patientId && a.Status == AppointmentStatus.Completed,
                a => a.MedicalRecord
            );
            return appointments
                .Where(a => a.MedicalRecord != null)
                .OrderByDescending(a => a.AppointmentDate)
                .Select(a => new
                {
                    MedicalRecordId = a.MedicalRecord.Id,
                    Date = a.AppointmentDate,
                    DoctorName = a.MedicalRecord.DoctorName,
                    Diagnosis = a.MedicalRecord.Diagnosis
                })
                .ToList<object>();
        }

        public async Task<GetMedicalRecordReponse> GetMedicalRecordDetailForDoctorAsync(Guid medicalRecordId)
        {
            var records = await _medicalRecordRepository.FindAsync(m => m.Id == medicalRecordId,
                m => m.Appointment,
                m => m.Appointment.Patient,
                m => m.PrescriptionDetails,
                m => m.RecordAttachment);

            var record = records.FirstOrDefault();
            if (record == null) throw new KeyNotFoundException("Không tìm thấy Bệnh án này!");

            // ĐÃ BỎ DÒNG CHECK QUYỀN PATIENT ID Ở ĐÂY ĐỂ BÁC SĨ XEM ĐƯỢC

            var response = new GetMedicalRecordReponse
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
                    response.Medicines.Add(new GetMedicalRecordReponse.PrescriptionItemRequest
                    {
                        MedicineId = detail.MedicineId,
                        MedicineName = medicine != null ? medicine.Name : "Thuốc không xác định",
                        Quantity = detail.Quantity,
                        Instructions = detail.Instructions,
                        TotalPrice = detail.TotalPrice.ToString("N0") + " VNĐ"
                    });
                }
            }
            return response;
        }

        public async Task<List<MedicalResponse>> GetMedicalRecordsByStatusAsync(Guid doctorId, bool isDraft)
        {
            var targetStatus = isDraft ? RecordStatus.Draft : RecordStatus.Completed;

            // 1. Nạp thêm các bảng liên quan (Medicines và Attachments)
            var records = await _medicalRecordRepository.FindAsync(
                r => r.Status == targetStatus && r.Appointment.DoctorId == doctorId,
                r => r.Appointment,
                r => r.Appointment.Patient,
                r => r.PrescriptionDetails, // Nạp chi tiết đơn thuốc
                r => r.RecordAttachment      // Nạp ảnh đính kèm
            );

            var responseList = new List<MedicalResponse>();

            foreach (var r in records)
            {
                var response = new MedicalResponse
                {
                    id = r.Id,
                    AppointmentId = r.AppointmentId,
                    DoctorName = r.DoctorName,
                    PatientName = r.Appointment.Patient?.FullName ?? "N/A",
                    Symptoms = r.Symptoms,
                    Diagnosis = r.Diagnosis,
                    RecordStatus = r.Status,
                    // Map danh sách ảnh
                    Attachments = r.RecordAttachment.Select(a => new MedicalResponse.AttachmentItemResponse
                    {
                        FileUrl = a.FileUrl,
                        Description = a.Description
                    }).ToList()
                };

                // 2. Lấy tên thuốc từ MedicineRepository cho từng bệnh án
                if (r.PrescriptionDetails != null)
                {
                    foreach (var detail in r.PrescriptionDetails)
                    {
                        var medicine = await _medicineRepository.GetByIdAsync(detail.MedicineId);
                        response.Medicines.Add(new MedicalResponse.MedicineItemResponse
                        {
                            MedicineName = medicine?.Name ?? "Thuốc không xác định",
                            Quantity = detail.Quantity,
                            Instructions = detail.Instructions
                        });
                    }
                }

                responseList.Add(response);
            }

            return responseList;
        }


        //hàm cập nhật thông tin cá nhân của bác sĩ, hiện tại chỉ cho phép cập nhật số điện thoại, ảnh đại diện và tiểu sử
        public async Task<bool> UpdateDoctorProfileAsync(Guid doctorId, UpdateDoctorProfileRequest request)
        {
            var doctor = await _doctorRepository.GetByIdAsync(doctorId);
            if (doctor == null) throw new KeyNotFoundException("Không tìm thấy bác sĩ này trong hệ thống!");
            doctor.UpdateProfile(request.PhoneNumber, request.Avatar, request.Biography);

            await _doctorRepository.UpdateAsync(doctor);
            return true;
        }

        public async Task<DoctorProfileResponse> GetMyProfileAsync(Guid doctorId)
        {
            var doctor = await _doctorRepository.GetByIdAsync(doctorId);
            if (doctor == null) throw new KeyNotFoundException("Không tìm thấy bác sĩ này trong hệ thống!");
            return new DoctorProfileResponse
            {
                FullName = doctor.FullName,
                Number = doctor.PhoneNumber,
                Biography = doctor.Biography,
                Avatar = doctor.Avatar,
            };
        }
    }
}

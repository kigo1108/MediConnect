//using MediConnect.Application.DTOs.Request;
//using MediConnect.Application.Interfaces;
//using MediConnect.Application.Services;
//using MediConnect.Domain.Entities;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace MediConnect.Application.Test
//{
//    public class AppointmentServiceTests
//    {
//        private readonly Mock<IGenericRepository<Appointment>> _mockAppRepo;
//        private readonly Mock<IGenericRepository<Patient>> _mockPatientRepo;
//        private readonly Mock<IGenericRepository<Department>> _mockDeptRepo;
//        private readonly Mock<IGenericRepository<Doctor>> _mockDoctorRepo;
//        private readonly Mock<IGenericRepository<DoctorSchedule>> _mockScheduleRepo;
//        private readonly Mock<IUnitOfWork> _mockUnitOfWork;

//        // Service thật mà chúng ta muốn đem ra test
//        private readonly AppointmentService _appointmentService;

//        public AppointmentServiceTests()
//        {
//            // Khởi tạo các "diễn viên đóng thế"
//            _mockAppRepo = new Mock<IGenericRepository<Appointment>>();
//            _mockPatientRepo = new Mock<IGenericRepository<Patient>>();
//            _mockDeptRepo = new Mock<IGenericRepository<Department>>();
//            _mockDoctorRepo = new Mock<IGenericRepository<Doctor>>();
//            _mockScheduleRepo = new Mock<IGenericRepository<DoctorSchedule>>();
//            _mockUnitOfWork = new Mock<IUnitOfWork>();

//            // Bơm các "diễn viên" này vào Service thật
//            _appointmentService = new AppointmentService(
//                _mockAppRepo.Object,
//                _mockPatientRepo.Object,
//                _mockDeptRepo.Object,
//                _mockUnitOfWork.Object,
//                _mockDoctorRepo.Object,
//                _mockScheduleRepo.Object);
//        }

//        // Bắt đầu viết Test Case
//        [Fact] // Biển báo cho Visual Studio biết đây là 1 bài Test
//        public async Task CreateAppointment_WhenDateInPast_ShouldThrowInvalidOperationException()
//        {
//            // 1. ARRANGE (Chuẩn bị dữ liệu)
//            var patientId = Guid.NewGuid();
//            var request = new CreateAppointmentRequest
//            {
//                DepartmentId = Guid.NewGuid(),
//                DoctorId = Guid.NewGuid(),
//                // Cố tình đặt ngày hẹn lùi lại 1 ngày so với hiện tại (Ngày quá khứ)
//                AppointmentDate = DateTime.UtcNow.AddDays(-1)
//            };

//            // 2. ACT & 3. ASSERT (Hành động & Xác nhận)
//            // Lệnh này có nghĩa là: "Tôi cá 100% rằng khi chạy hàm này, nó sẽ ném ra lỗi InvalidOperationException"
//            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
//                _appointmentService.CreareAppoimentAsync(patientId, request));

//            // Xác nhận xem câu báo lỗi có đúng từng chữ một không?
//            Assert.Equal("Lỗi nghiệp vụ: Ngày hẹn không được phép là ngày trong quá khứ!", exception.Message);
//        }
//        [Fact]
//        public async Task CheckInPatient_WhenAppointmentNotFound_ShouldThrowKeyNotFoundException()
//        {
//            // 1. ARRANGE
//            var appointmentId = Guid.NewGuid();
//            var currentPatientId = Guid.NewGuid();

//            // DẠY MOCK REPO: "Nếu có ai gọi GetByIdAsync với bất kỳ ID nào (It.IsAny), hãy trả về null nhé!"
//            _mockAppRepo.Setup(repo => repo.GetByIdAsync(It.IsAny<Guid>()))
//                        .ReturnsAsync((Appointment)null);

//            // 2. ACT & 3. ASSERT
//            var exception = await Assert.ThrowsAsync<KeyNotFoundException>(() =>
//                _appointmentService.CheckInPatientAsync(appointmentId, currentPatientId));

//            Assert.Equal("Không tìm thấy lịch hẹn", exception.Message);
//        }
//        [Fact]
//        public async Task CheckInPatient_WhenNotOwner_ShouldThrowUnauthorizedAccessException()
//        {
//            // 1. ARRANGE
//            var appointmentId = Guid.NewGuid();
//            var currentPatientId = Guid.NewGuid(); // ID của ông A đang đăng nhập
//            var realOwnerId = Guid.NewGuid(); // ID của ông B (Chủ nhân thật của lịch hẹn)

//            // Khởi tạo một Lịch hẹn giả của ông B
//            var fakeAppointment = new Appointment(
//                realOwnerId, // Khác với currentPatientId!
//                Guid.NewGuid(),
//                Guid.NewGuid(),
//                DateTime.UtcNow.AddDays(1)
//            );

//            // DẠY MOCK REPO: "Nếu có ai gọi GetByIdAsync với đúng cái appointmentId này, hãy nhả cái fakeAppointment ra!"
//            _mockAppRepo.Setup(repo => repo.GetByIdAsync(appointmentId))
//                        .ReturnsAsync(fakeAppointment);

//            // 2. ACT & 3. ASSERT
//            var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
//                _appointmentService.CheckInPatientAsync(appointmentId, currentPatientId));

//            Assert.Equal("Cảnh báo bảo mật: Bạn không có quyền Check-in cho lịch khám của người khác!", exception.Message);
//        }

//        [Fact]
//        public async Task CheckInPatient_WhenOthersExist_ShouldReturnNextQueueNumber()
//        {
//            // ==========================================
//            // 1. ARRANGE (DÀN CẢNH)
//            // ==========================================
//            var currentPatientId = Guid.NewGuid();
//            var departmentId = Guid.NewGuid();
//            var appointmentId = Guid.NewGuid();

//            // A. Tạo ông Bệnh nhân đang đứng trước mặt Lễ tân để Check-in
//            var currentAppointment = new Appointment(
//                currentPatientId, departmentId, Guid.NewGuid(), DateTime.Now.AddDays(1));

//            // B. Tạo 2 ông Bệnh nhân ẢO đã đến từ trước và đang ngồi chờ
//            var patient1 = new Appointment(Guid.NewGuid(), departmentId, Guid.NewGuid(), DateTime.Now.AddDays(1));
//            patient1.CheckIn(1); // Ép ông này lấy số 1

//            var patient2 = new Appointment(Guid.NewGuid(), departmentId, Guid.NewGuid(), DateTime.Now.AddDays(1));
//            patient2.CheckIn(2); // Ép ông này lấy số 2

//            // Gói 2 ông này vào một cái List (Danh sách)
//            var existingPatientsList = new List<Appointment> { patient1, patient2 };

//            // C. DẠY MOCK REPO KỊCH BẢN:
//            // C1: Khi tìm ID của ông đang Check-in -> Trả về currentAppointment
//            _mockAppRepo.Setup(repo => repo.GetByIdAsync(appointmentId))
//                        .ReturnsAsync(currentAppointment);

//            // C2: Khi gọi FindAsync (Tìm danh sách) -> Bỏ qua mọi điều kiện phức tạp bên trong, TRẢ VỀ LUÔN CÁI LIST 2 ÔNG KIA!
//            // (Lưu ý: It.IsAny<Expression<Func<Appointment, bool>>>() là bùa chú để bypass cái biểu thức Lambda t=>t...)
//            _mockAppRepo.Setup(repo => repo.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Appointment, bool>>>()))
//                        .ReturnsAsync(existingPatientsList);

//            // ==========================================
//            // 2. ACT (HÀNH ĐỘNG)
//            // ==========================================
//            var result = await _appointmentService.CheckInPatientAsync(appointmentId, currentPatientId);

//            // ==========================================
//            // 3. ASSERT (XÁC NHẬN)
//            // ==========================================
//            // Tôi cá 100% rằng hệ thống sẽ trả về số 3!
//            Assert.Equal(3, result);
//        }
//        [Fact]
//        public async Task CheckInPatient_WhenNoOneExists_ShouldReturnNumberOne()
//        {
//            // 1. ARRANGE
//            var currentPatientId = Guid.NewGuid();
//            var appointmentId = Guid.NewGuid();

//            var currentAppointment = new Appointment(
//                currentPatientId, Guid.NewGuid(), Guid.NewGuid(), DateTime.Now.AddDays(1));

//            // Tạo một cái List RỖNG (Chưa có ai)
//            var emptyList = new List<Appointment>();

//            _mockAppRepo.Setup(repo => repo.GetByIdAsync(appointmentId))
//                        .ReturnsAsync(currentAppointment);

//            // Dạy Mock Repo trả về List Rỗng
//            _mockAppRepo.Setup(repo => repo.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Appointment, bool>>>()))
//                        .ReturnsAsync(emptyList);

//            // 2. ACT
//            var result = await _appointmentService.CheckInPatientAsync(appointmentId, currentPatientId);

//            // 3. ASSERT
//            Assert.Equal(1, result); // Chắc chắn phải là số 1
//        }
//    }
//}

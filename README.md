# MediConnect

Backend REST API quản lý lịch khám bệnh, bệnh án điện tử và thanh toán viện phí, xây dựng bằng **ASP.NET Core (.NET 10)** theo kiến trúc **Clean Architecture**.

## Đối tượng & Chức năng chính

- **Bệnh nhân (`Patient`):** Đăng ký tài khoản, xác thực OTP qua email, quản lý hồ sơ, xem khoa/bác sĩ/ca trực, đặt lịch, đổi/hủy lịch, check-in lấy số thứ tự, xem bệnh án, thanh toán hóa đơn qua VNPay và nhận thông báo real-time.
- **Bác sĩ (`Doctor`):** Xem lịch trực, theo dõi hàng chờ bệnh nhân trong ngày, ghi và cập nhật bệnh án nháp, kê đơn thuốc (tự động trừ tồn kho), đính kèm kết quả cận lâm sàng, khóa bệnh án hoàn tất và xem lịch sử khám của bệnh nhân.
- **Quản trị viên (`Admin`):** Xem thống kê lịch khám và doanh thu trên dashboard, cấp quyền bác sĩ, khóa/mở tài khoản bệnh nhân, quản lý chuyên khoa (xóa mềm và khôi phục), xếp/sửa/hủy ca trực bác sĩ và quản lý kho thuốc.

## Điểm kỹ thuật chính

- **Kiến trúc 4 tầng:** Tách biệt `Domain`, `Application`, `Infrastructure`, `WebApi`, kết hợp Generic Repository, Unit of Work và AutoMapper.
- **Xử lý đồng thời:** Dùng transaction `IsolationLevel.Serializable` khi đặt lịch và check-in để tránh đặt vượt slot khám hoặc cấp trùng số thứ tự.
- **Xác thực & Phân quyền:** JWT Bearer kết hợp BCrypt hash mật khẩu; OTP xác thực email lưu tạm trên `IMemoryCache` (hiệu lực 5 phút) và gửi qua SMTP (`MailKit`).
- **Thanh toán VNPay:** Tạo link thanh toán v2.1.0 ký HMAC-SHA512 và xử lý kết quả trả về từ cổng VNPay.
- **Real-time & Tác vụ nền:** Đẩy thông báo qua SignalR (`/NotificationHub`, hỗ trợ JWT qua query string) và chạy job Hangfire lúc 23:59 hằng ngày để hủy các lịch hẹn quá hạn.
- **Upload & Xử lý lỗi:** Upload ảnh/PDF (tối đa 5MB, lưu tại `wwwroot/uploads`) và gom lỗi tập trung qua `ExceptionMiddleware`.

## Công nghệ sử dụng

- **Backend:** C#, .NET 10, ASP.NET Core Web API
- **Database & ORM:** MariaDB / MySQL, Entity Framework Core 9 (`Pomelo.EntityFrameworkCore.MySql`)
- **Thư viện & Dịch vụ:** AutoMapper, JWT Bearer, BCrypt.Net-Next, MailKit, SignalR, Hangfire, Serilog, Swashbuckle (Swagger)
- **Test & Triển khai:** xUnit, Moq, Docker, Docker Compose

## Cấu trúc thư mục

```text
MediConnect/
├── MediConnect.Domain/          # Entities, Enums, Constants (AppRoles)
├── MediConnect.Application/     # Services, Interfaces, DTOs, Mappings, VnPayLibrary, NotificationHub
├── MediConnect.Infrastructure/  # ApplicationDbContext, Migrations, Repository, UnitOfWork, FileService
├── MediConnect.WebApi/          # 11 Controllers, Middlewares, Extensions, Program.cs
└── Test/                        # Unit Test project (xUnit, Moq)
```

## Tác giả

- Lê Phương Nam — [github.com/kigo1108](https://github.com/kigo1108) — `kigo0108@gmail.com`

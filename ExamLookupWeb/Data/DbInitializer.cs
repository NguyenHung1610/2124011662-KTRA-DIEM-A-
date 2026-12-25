using System.Security.Cryptography;
using System.Text;
using ExamLookupWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamLookupWeb.Data;

/// <summary>
/// Lớp khởi tạo Migration và Seed dữ liệu mẫu tự động khi chạy ứng dụng
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Băm mật khẩu bằng SHA256 phục vụ xác thực tài khoản quản trị
    /// </summary>
    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Tự động áp dụng Migration để tạo database SQLite nếu chưa tồn tại
        await context.Database.MigrateAsync();

        // Seed tài khoản Admin mặc định
        if (!await context.AdminUsers.AnyAsync())
        {
            context.AdminUsers.Add(new AdminUser
            {
                Email = "admin@gmail.com",
                PasswordHash = HashPassword("Admin@123"),
                FullName = "Quản trị viên Trung tâm CFI"
            });
            await context.SaveChangesAsync();
        }

        // Seed danh sách sinh viên mẫu phục vụ kiểm thử tra cứu ngay
        if (!await context.StudentExamRecords.AnyAsync())
        {
            var sampleRecords = new List<StudentExamRecord>
            {
                new()
                {
                    StudentCode = "2121050001",
                    FullName = "Nguyễn Văn An",
                    DateOfBirth = new DateTime(2003, 5, 15),
                    ClassName = "DCCTCT66A1",
                    ExamType = "Chuẩn đầu ra Công nghệ Thông tin",
                    ExamDate = new DateTime(2026, 12, 10),
                    ExamShift = "Ca 1 (07:30 - 09:30)",
                    ExamRoom = "Phòng máy 301 - Nhà C12",
                    CandidateNumber = "CFI001",
                    ScheduleStatus = "Đã hoàn thành thi",
                    Note = "Mang theo Thẻ sinh viên hoặc CCCD bản gốc",
                    HasResult = true,
                    TheoryScore = 8.5,
                    PracticeScore = 9.0
                },
                new()
                {
                    StudentCode = "2121050002",
                    FullName = "Trần Thị Minh Ánh",
                    DateOfBirth = new DateTime(2003, 8, 20),
                    ClassName = "DCCTCT66A2",
                    ExamType = "Chuẩn đầu ra Công nghệ Thông tin",
                    ExamDate = new DateTime(2026, 12, 10),
                    ExamShift = "Ca 1 (07:30 - 09:30)",
                    ExamRoom = "Phòng máy 301 - Nhà C12",
                    CandidateNumber = "CFI002",
                    ScheduleStatus = "Đã hoàn thành thi",
                    Note = "Mang theo Thẻ sinh viên hoặc CCCD bản gốc",
                    HasResult = true,
                    TheoryScore = 7.0,
                    PracticeScore = 7.5
                },
                new()
                {
                    StudentCode = "2121050003",
                    FullName = "Lê Hoàng Bách",
                    DateOfBirth = new DateTime(2003, 11, 2),
                    ClassName = "DCCTPM66B",
                    ExamType = "Chuẩn đầu ra Công nghệ Thông tin",
                    ExamDate = new DateTime(2026, 12, 10),
                    ExamShift = "Ca 2 (09:45 - 11:45)",
                    ExamRoom = "Phòng máy 302 - Nhà C12",
                    CandidateNumber = "CFI003",
                    ScheduleStatus = "Đã hoàn thành thi",
                    Note = "Có mặt trước giờ thi 15 phút để làm thủ tục",
                    HasResult = true,
                    TheoryScore = 4.5,
                    PracticeScore = 3.5
                },
                new()
                {
                    StudentCode = "2124011662",
                    FullName = "Phạm Quốc Cường",
                    DateOfBirth = new DateTime(2003, 1, 10),
                    ClassName = "DCCTKH66A",
                    ExamType = "Chuẩn đầu ra Công nghệ Thông tin",
                    ExamDate = new DateTime(2026, 12, 10),
                    ExamShift = "Ca 2 (09:45 - 11:45)",
                    ExamRoom = "Phòng máy 302 - Nhà C12",
                    CandidateNumber = "CFI004",
                    ScheduleStatus = "Đã hoàn thành thi",
                    Note = "Có mặt trước giờ thi 15 phút để làm thủ tục",
                    HasResult = true,
                    TheoryScore = 9.0,
                    PracticeScore = 8.5
                },
                new()
                {
                    StudentCode = "2221050105",
                    FullName = "Hoàng Ngọc Diệp",
                    DateOfBirth = new DateTime(2004, 3, 25),
                    ClassName = "DCKTKT67A",
                    ExamType = "Chuẩn đầu ra Công nghệ Thông tin",
                    ExamDate = new DateTime(2027, 1, 15),
                    ExamShift = "Ca 3 (13:30 - 15:30)",
                    ExamRoom = "Phòng máy 401 - Nhà C12",
                    CandidateNumber = "CFI005",
                    ScheduleStatus = "Đủ điều kiện dự thi",
                    Note = "Thí sinh kiểm tra kỹ thông tin cá nhân trước ngày thi",
                    HasResult = false,
                    TheoryScore = null,
                    PracticeScore = null
                },
                new()
                {
                    StudentCode = "2221050108",
                    FullName = "Đỗ Minh Đức",
                    DateOfBirth = new DateTime(2004, 7, 12),
                    ClassName = "DCMining67A",
                    ExamType = "Chứng chỉ Ứng dụng CNTT Cơ bản",
                    ExamDate = new DateTime(2026, 12, 18),
                    ExamShift = "Ca 1 (07:30 - 09:30)",
                    ExamRoom = "Phòng máy 305 - Nhà C12",
                    CandidateNumber = "CB012",
                    ScheduleStatus = "Đã hoàn thành thi",
                    Note = "Nhận chứng chỉ tại Văn phòng Trung tâm CFI sau 15 ngày",
                    HasResult = true,
                    TheoryScore = 8.0,
                    PracticeScore = 8.0
                },
                new()
                {
                    StudentCode = "2221050119",
                    FullName = "Vũ Thu Hà",
                    DateOfBirth = new DateTime(2004, 9, 5),
                    ClassName = "DCQLDD67B",
                    ExamType = "Chứng chỉ Ứng dụng CNTT Nâng cao",
                    ExamDate = new DateTime(2026, 12, 20),
                    ExamShift = "Ca 4 (15:45 - 17:45)",
                    ExamRoom = "Phòng máy 306 - Nhà C12",
                    CandidateNumber = "NC009",
                    ScheduleStatus = "Đã hoàn thành thi",
                    Note = "Mang theo chứng chỉ CNTT Cơ bản đối chiếu",
                    HasResult = true,
                    TheoryScore = 6.5,
                    PracticeScore = 7.0
                },
                new()
                {
                    StudentCode = "2121050088",
                    FullName = "Bùi Tuấn Kiệt",
                    DateOfBirth = new DateTime(2003, 12, 30),
                    ClassName = "DCDT66A",
                    ExamType = "Chuẩn đầu ra Công nghệ Thông tin",
                    ExamDate = new DateTime(2026, 12, 10),
                    ExamShift = "Ca 3 (13:30 - 15:30)",
                    ExamRoom = "Phòng máy 303 - Nhà C12",
                    CandidateNumber = "CFI088",
                    ScheduleStatus = "Vắng thi",
                    Note = "Liên hệ văn phòng CFI để đăng ký thi đợt bổ sung",
                    HasResult = true,
                    TheoryScore = 0.0,
                    PracticeScore = 0.0
                }
            };

            context.StudentExamRecords.AddRange(sampleRecords);
            await context.SaveChangesAsync();
        }
    }
}

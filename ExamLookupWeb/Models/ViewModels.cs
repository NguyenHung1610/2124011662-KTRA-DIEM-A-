using System.ComponentModel.DataAnnotations;

namespace ExamLookupWeb.Models;

/// <summary>
/// Dữ liệu gửi lên khi sinh viên tra cứu trên trang chủ
/// </summary>
public class LookupRequestViewModel
{
    [Required(ErrorMessage = "Vui lòng chọn thông tin cần tra cứu")]
    public string LookupCategory { get; set; } = "Result"; // "Result" (Kết quả thi) hoặc "Schedule" (Lịch thi)

    [Required(ErrorMessage = "Vui lòng chọn loại kỳ thi")]
    public string ExamType { get; set; } = "Chuẩn đầu ra Công nghệ Thông tin";

    [Required(ErrorMessage = "Vui lòng nhập Mã sinh viên")]
    [StringLength(20, ErrorMessage = "Mã sinh viên không hợp lệ")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập Ngày tháng năm sinh")]
    public string DateOfBirthInput { get; set; } = string.Empty;
}

/// <summary>
/// ViewModel cho trang Đăng nhập quản trị
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập Email tài khoản")]
    [EmailAddress(ErrorMessage = "Định dạng Email không hợp lệ")]
    [Display(Name = "Tài khoản Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập Mật khẩu")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ghi nhớ đăng nhập")]
    public bool RememberMe { get; set; }
}

/// <summary>
/// Danh sách các loại kỳ thi hỗ trợ trong hệ thống
/// </summary>
public static class ExamCatalog
{
    public static readonly List<string> ExamTypes = new()
    {
        "Chuẩn đầu ra Công nghệ Thông tin",
        "Chứng chỉ Ứng dụng CNTT Cơ bản",
        "Chứng chỉ Ứng dụng CNTT Nâng cao"
    };
}

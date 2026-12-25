using System.ComponentModel.DataAnnotations;

namespace ExamLookupWeb.Models;

/// <summary>
/// Tài khoản quản trị viên hệ thống
/// </summary>
public class AdminUser
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập email/tài khoản")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [StringLength(100)]
    public string FullName { get; set; } = "Quản trị viên CFI";
}

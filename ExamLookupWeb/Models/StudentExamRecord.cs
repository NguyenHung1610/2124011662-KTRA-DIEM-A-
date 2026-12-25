using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExamLookupWeb.Models;

/// <summary>
/// Bản ghi thông tin dự thi của sinh viên (gồm cả Lịch thi và Kết quả thi)
/// </summary>
public class StudentExamRecord
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập Mã sinh viên")]
    [StringLength(20, ErrorMessage = "Mã sinh viên tối đa 20 ký tự")]
    [Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập Họ và tên")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn Ngày sinh")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày sinh")]
    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập Lớp hành chính")]
    [StringLength(50)]
    [Display(Name = "Lớp")]
    public string ClassName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn Loại kỳ thi")]
    [StringLength(150)]
    [Display(Name = "Loại kỳ thi")]
    public string ExamType { get; set; } = "Chuẩn đầu ra Công nghệ Thông tin";

    // --- Thông tin Lịch thi ---
    [Required(ErrorMessage = "Vui lòng chọn Ngày thi")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày thi")]
    public DateTime ExamDate { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập Ca thi")]
    [StringLength(50)]
    [Display(Name = "Ca thi")]
    public string ExamShift { get; set; } = "Ca 1 (07:30 - 09:30)";

    [Required(ErrorMessage = "Vui lòng nhập Phòng thi")]
    [StringLength(50)]
    [Display(Name = "Phòng thi")]
    public string ExamRoom { get; set; } = "Phòng máy A301 - Nhà C12";

    [Required(ErrorMessage = "Vui lòng nhập Số báo danh")]
    [StringLength(30)]
    [Display(Name = "Số báo danh")]
    public string CandidateNumber { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Trạng thái lịch thi")]
    public string ScheduleStatus { get; set; } = "Đủ điều kiện dự thi";

    [StringLength(250)]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; } = "Mang theo Thẻ sinh viên hoặc CCCD khi vào phòng thi";

    // --- Thông tin Kết quả thi ---
    [Display(Name = "Đã có điểm kết quả")]
    public bool HasResult { get; set; } = true;

    [Range(0, 10, ErrorMessage = "Điểm lý thuyết phải từ 0 đến 10")]
    [Display(Name = "Điểm lý thuyết")]
    public double? TheoryScore { get; set; }

    [Range(0, 10, ErrorMessage = "Điểm thực hành phải từ 0 đến 10")]
    [Display(Name = "Điểm thực hành")]
    public double? PracticeScore { get; set; }

    /// <summary>
    /// Tổng điểm trung bình (Lý thuyết + Thực hành) / 2, làm tròn 2 chữ số thập phân
    /// </summary>
    [NotMapped]
    [Display(Name = "Tổng điểm")]
    public double? TotalScore => (HasResult && TheoryScore.HasValue && PracticeScore.HasValue)
        ? Math.Round((TheoryScore.Value + PracticeScore.Value) / 2.0, 2)
        : null;

    /// <summary>
    /// Điều kiện Đạt chuẩn đầu ra: Đã có điểm, Tổng điểm >= 5.0 và không có điểm thành phần nào dưới 4.0
    /// </summary>
    [NotMapped]
    [Display(Name = "Kết quả")]
    public bool IsPassed => TotalScore.HasValue
        && TotalScore.Value >= 5.0
        && TheoryScore!.Value >= 4.0
        && PracticeScore!.Value >= 4.0;
}

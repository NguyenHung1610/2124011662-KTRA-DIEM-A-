using System.Diagnostics;
using System.Globalization;
using ExamLookupWeb.Data;
using ExamLookupWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamLookupWeb.Controllers;

/// <summary>
/// Controller phục vụ cổng tra cứu công khai cho sinh viên
/// </summary>
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Trang chủ hiển thị cổng tra cứu lịch thi và kết quả thi
    /// </summary>
    [HttpGet]
    public IActionResult Index()
    {
        ViewBag.ExamTypes = ExamCatalog.ExamTypes;
        return View(new LookupRequestViewModel());
    }

    /// <summary>
    /// API xử lý tra cứu bằng Ajax (POST kèm Anti-Forgery Token)
    /// Hỗ trợ định dạng ngày sinh dd/MM/yyyy, d/M/yyyy hoặc yyyy-MM-dd
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Lookup([FromForm] LookupRequestViewModel request)
    {
        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault() ?? "Vui lòng nhập đầy đủ thông tin tra cứu.";

            return Json(new
            {
                success = false,
                statusLabel = "Thiếu thông tin",
                message = firstError
            });
        }

        // Chuẩn hóa dữ liệu đầu vào
        var studentCode = request.StudentCode.Trim();
        var dobRaw = request.DateOfBirthInput.Trim();

        string[] supportedFormats = ["dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd"];
        if (!DateTime.TryParseExact(dobRaw, supportedFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDob))
        {
            return Json(new
            {
                success = false,
                statusLabel = "Sai định dạng",
                message = "Ngày tháng năm sinh không đúng định dạng (ví dụ hợp lệ: 15/05/2003)."
            });
        }

        // Tìm các bản ghi khớp Mã SV, Ngày sinh và Loại kỳ thi
        var records = await _context.StudentExamRecords
            .AsNoTracking()
            .Where(r => r.StudentCode.ToLower() == studentCode.ToLower()
                        && r.DateOfBirth.Date == parsedDob.Date
                        && r.ExamType == request.ExamType)
            .OrderByDescending(r => r.ExamDate)
            .ToListAsync();

        if (records.Count == 0)
        {
            return Json(new
            {
                success = false,
                statusLabel = "Không tìm thấy",
                message = $"Không tìm thấy dữ liệu cho Mã sinh viên \"{studentCode}\" (Ngày sinh: {parsedDob:dd/MM/yyyy}) ở kỳ thi \"{request.ExamType}\". Vui lòng kiểm tra lại thông tin!"
            });
        }

        var isResultLookup = string.Equals(request.LookupCategory, "Result", StringComparison.OrdinalIgnoreCase);

        var items = records.Select(r => new
        {
            id = r.Id,
            studentCode = r.StudentCode,
            fullName = r.FullName,
            dateOfBirth = r.DateOfBirth.ToString("dd/MM/yyyy"),
            className = r.ClassName,
            examType = r.ExamType,
            // Dữ liệu lịch thi
            examDate = r.ExamDate.ToString("dd/MM/yyyy"),
            examShift = r.ExamShift,
            examRoom = r.ExamRoom,
            candidateNumber = r.CandidateNumber,
            scheduleStatus = r.ScheduleStatus,
            note = string.IsNullOrWhiteSpace(r.Note) ? "Không có ghi chú" : r.Note,
            // Dữ liệu kết quả thi
            hasResult = r.HasResult,
            theoryScore = r.TheoryScore?.ToString("0.00", CultureInfo.InvariantCulture),
            practiceScore = r.PracticeScore?.ToString("0.00", CultureInfo.InvariantCulture),
            totalScore = r.TotalScore?.ToString("0.00", CultureInfo.InvariantCulture),
            isPassed = r.IsPassed,
            resultText = !r.HasResult ? "Chưa công bố điểm" : (r.IsPassed ? "Đạt" : "Chưa đạt")
        });

        return Json(new
        {
            success = true,
            statusLabel = "Đã tìm thấy",
            lookupCategory = isResultLookup ? "Result" : "Schedule",
            count = records.Count,
            data = items
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

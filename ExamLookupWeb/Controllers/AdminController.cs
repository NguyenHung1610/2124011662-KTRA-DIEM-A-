using ExamLookupWeb.Data;
using ExamLookupWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExamLookupWeb.Controllers;

/// <summary>
/// Controller Quản trị CRUD Kết quả thi & Lịch thi sinh viên (Yêu cầu đăng nhập)
/// </summary>
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Danh sách bản ghi sinh viên kèm bộ lọc tìm kiếm theo Mã SV / Họ tên và Loại kỳ thi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? examType)
    {
        var query = _context.StudentExamRecords.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(x =>
                x.StudentCode.ToLower().Contains(keyword) ||
                x.FullName.ToLower().Contains(keyword) ||
                x.ClassName.ToLower().Contains(keyword));
        }

        if (!string.IsNullOrWhiteSpace(examType))
        {
            query = query.Where(x => x.ExamType == examType);
        }

        var records = await query
            .OrderByDescending(x => x.ExamDate)
            .ThenBy(x => x.StudentCode)
            .ToListAsync();

        ViewBag.Search = search;
        ViewBag.SelectedExamType = examType;
        ViewBag.ExamTypes = ExamCatalog.ExamTypes;

        return View(records);
    }

    /// <summary>
    /// Trang thêm mới bản ghi Lịch thi & Kết quả thi
    /// </summary>
    [HttpGet]
    public IActionResult Create()
    {
        ViewBag.ExamTypes = ExamCatalog.ExamTypes;
        var defaultModel = new StudentExamRecord
        {
            DateOfBirth = new DateTime(2004, 1, 1),
            ExamDate = DateTime.Today.AddDays(7),
            HasResult = true,
            TheoryScore = 7.0,
            PracticeScore = 7.5
        };
        return View(defaultModel);
    }

    /// <summary>
    /// Lưu bản ghi sinh viên mới vào SQLite
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentExamRecord model)
    {
        NormalizeScoreFields(model);

        if (!ModelState.IsValid)
        {
            ViewBag.ExamTypes = ExamCatalog.ExamTypes;
            return View(model);
        }

        model.StudentCode = model.StudentCode.Trim();
        model.FullName = model.FullName.Trim();
        model.ClassName = model.ClassName.Trim();
        model.CandidateNumber = model.CandidateNumber.Trim();

        _context.StudentExamRecords.Add(model);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã thêm thành công dữ liệu dự thi của sinh viên {model.FullName} ({model.StudentCode}).";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Trang chỉnh sửa bản ghi Lịch thi & Kết quả thi
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var record = await _context.StudentExamRecords.FindAsync(id);
        if (record == null)
        {
            return NotFound();
        }

        ViewBag.ExamTypes = ExamCatalog.ExamTypes;
        return View(record);
    }

    /// <summary>
    /// Cập nhật thông tin Lịch thi & Kết quả thi
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentExamRecord model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        NormalizeScoreFields(model);

        if (!ModelState.IsValid)
        {
            ViewBag.ExamTypes = ExamCatalog.ExamTypes;
            return View(model);
        }

        var existing = await _context.StudentExamRecords.FindAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.StudentCode = model.StudentCode.Trim();
        existing.FullName = model.FullName.Trim();
        existing.DateOfBirth = model.DateOfBirth;
        existing.ClassName = model.ClassName.Trim();
        existing.ExamType = model.ExamType;
        existing.ExamDate = model.ExamDate;
        existing.ExamShift = model.ExamShift.Trim();
        existing.ExamRoom = model.ExamRoom.Trim();
        existing.CandidateNumber = model.CandidateNumber.Trim();
        existing.ScheduleStatus = model.ScheduleStatus.Trim();
        existing.Note = model.Note?.Trim();
        existing.HasResult = model.HasResult;
        existing.TheoryScore = model.TheoryScore;
        existing.PracticeScore = model.PracticeScore;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã cập nhật dữ liệu của sinh viên {existing.FullName} ({existing.StudentCode}).";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Xóa bản ghi sinh viên (POST từ Modal xác nhận chống CSRF)
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var record = await _context.StudentExamRecords.FindAsync(id);
        if (record == null)
        {
            TempData["ErrorMessage"] = "Không tìm thấy bản ghi cần xóa.";
            return RedirectToAction(nameof(Index));
        }

        var studentInfo = $"{record.FullName} ({record.StudentCode})";
        _context.StudentExamRecords.Remove(record);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Đã xóa bản ghi của sinh viên {studentInfo}.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Kiểm tra hợp lệ điểm số khi đánh dấu "Đã có điểm kết quả"
    /// </summary>
    private void NormalizeScoreFields(StudentExamRecord model)
    {
        if (!model.HasResult)
        {
            model.TheoryScore = null;
            model.PracticeScore = null;
            return;
        }

        if (!model.TheoryScore.HasValue)
        {
            ModelState.AddModelError(nameof(StudentExamRecord.TheoryScore), "Vui lòng nhập Điểm lý thuyết (hoặc bỏ tích 'Đã có điểm kết quả').");
        }

        if (!model.PracticeScore.HasValue)
        {
            ModelState.AddModelError(nameof(StudentExamRecord.PracticeScore), "Vui lòng nhập Điểm thực hành (hoặc bỏ tích 'Đã có điểm kết quả').");
        }
    }
}

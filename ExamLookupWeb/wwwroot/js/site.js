/**
 * Xử lý tra cứu Lịch thi / Kết quả thi bằng Fetch Ajax trên trang chủ
 * Giữ cố định các ID: #lookupForm, #lookupResultWrapper, #lookupStatusBadge, #lookupResultBody, #btnSubmitLookup
 */
document.addEventListener("DOMContentLoaded", function () {
    const lookupForm = document.getElementById("lookupForm");
    if (!lookupForm) return;

    const resultWrapper = document.getElementById("lookupResultWrapper");
    const statusBadge = document.getElementById("lookupStatusBadge");
    const resultBody = document.getElementById("lookupResultBody");
    const submitBtn = document.getElementById("btnSubmitLookup");
    const dobPicker = document.getElementById("dobDatePicker");
    const dobTextInput = document.getElementById("DateOfBirthInput");

    // Đồng bộ khi người dùng chọn từ lịch date picker sang ô dd/MM/yyyy
    if (dobPicker && dobTextInput) {
        dobPicker.addEventListener("change", function () {
            if (dobPicker.value) {
                const parts = dobPicker.value.split("-");
                if (parts.length === 3) {
                    dobTextInput.value = `${parts[2]}/${parts[1]}/${parts[0]}`;
                }
            }
        });
    }

    // Tự động chèn dấu '/' khi gõ ngày sinh dd/MM/yyyy
    if (dobTextInput) {
        dobTextInput.addEventListener("input", function (e) {
            let val = e.target.value.replace(/[^\d/]/g, "");
            if (val.length === 2 && !val.includes("/")) {
                val += "/";
            } else if (val.length === 5 && val.split("/").length === 2) {
                val += "/";
            }
            if (val.length > 10) {
                val = val.substring(0, 10);
            }
            e.target.value = val;
        });
    }

    // Nút điền nhanh dữ liệu mẫu để demo
    document.querySelectorAll(".js-fill-sample").forEach(function (btn) {
        btn.addEventListener("click", function () {
            const code = btn.getAttribute("data-code");
            const dob = btn.getAttribute("data-dob");
            const category = btn.getAttribute("data-category") || "Result";
            const examType = btn.getAttribute("data-exam") || "Chuẩn đầu ra Công nghệ Thông tin";

            const codeEl = document.getElementById("StudentCode");
            const dobEl = document.getElementById("DateOfBirthInput");
            const catEl = document.getElementById("LookupCategory");
            const examEl = document.getElementById("ExamType");

            if (codeEl) codeEl.value = code;
            if (dobEl) dobEl.value = dob;
            if (catEl) catEl.value = category;
            if (examEl) examEl.value = examType;
        });
    });

    lookupForm.addEventListener("submit", async function (e) {
        e.preventDefault();

        const studentCode = document.getElementById("StudentCode").value.trim();
        const dobValue = document.getElementById("DateOfBirthInput").value.trim();

        if (!studentCode || !dobValue) {
            renderAlert("Thiếu thông tin", "Vui lòng nhập đầy đủ Mã sinh viên và Ngày tháng năm sinh trước khi tra cứu.", "warning");
            return;
        }

        const originalBtnHtml = submitBtn.innerHTML;
        submitBtn.disabled = true;
        submitBtn.innerHTML = `<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>Đang tra cứu...`;

        try {
            const formData = new FormData(lookupForm);
            const response = await fetch(lookupForm.action, {
                method: "POST",
                body: formData,
                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                }
            });

            if (!response.ok) {
                throw new Error("Không thể kết nối tới máy chủ tra cứu.");
            }

            const result = await response.json();

            if (!result.success) {
                renderAlert(result.statusLabel || "Không tìm thấy", result.message, "warning");
                return;
            }

            if (result.lookupCategory === "Result") {
                renderExamResults(result.statusLabel, result.data);
            } else {
                renderExamSchedules(result.statusLabel, result.data);
            }
        } catch (err) {
            renderAlert("Lỗi kết nối", err.message || "Đã xảy ra lỗi trong quá trình tra cứu. Vui lòng thử lại!", "danger");
        } finally {
            submitBtn.disabled = false;
            submitBtn.innerHTML = originalBtnHtml;
        }
    });

    function escapeHtml(str) {
        if (str === null || str === undefined) return "";
        return String(str)
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#039;");
    }

    function renderAlert(badgeText, message, type) {
        resultWrapper.classList.remove("d-none");
        statusBadge.className = type === "danger" ? "badge-soft-danger" : "badge-soft-warning";
        statusBadge.textContent = badgeText;

        const alertClass = type === "danger" ? "alert-danger" : "alert-warning";
        resultBody.innerHTML = `
            <div class="alert ${alertClass} border-0 rounded-4 mb-0 d-flex align-items-center gap-3 p-3">
                <div class="fs-4">${type === "danger" ? "⚠️" : "🔎"}</div>
                <div>
                    <div class="fw-bold mb-1">${escapeHtml(badgeText)}</div>
                    <div>${escapeHtml(message)}</div>
                </div>
            </div>
        `;
        resultWrapper.scrollIntoView({ behavior: "smooth", block: "nearest" });
    }

    function renderExamResults(label, items) {
        resultWrapper.classList.remove("d-none");
        statusBadge.className = "badge-soft-success";
        statusBadge.textContent = `${label} (${items.length})`;

        let html = "";
        items.forEach(function (item) {
            let statusBadgeHtml = "";
            if (!item.hasResult) {
                statusBadgeHtml = `<span class="badge-soft-warning">Chưa công bố điểm</span>`;
            } else if (item.isPassed) {
                statusBadgeHtml = `<span class="badge-soft-success">✓ Đạt chuẩn đầu ra</span>`;
            } else {
                statusBadgeHtml = `<span class="badge-soft-danger">✕ Chưa đạt</span>`;
            }

            html += `
                <div class="result-item-card mb-3">
                    <div class="d-flex flex-wrap justify-content-between align-items-center gap-2 pb-3 mb-3 border-bottom">
                        <div>
                            <div class="text-primary fw-bold small text-uppercase">${escapeHtml(item.examType)}</div>
                            <h5 class="fw-bold mb-0 mt-1">${escapeHtml(item.fullName)} <span class="text-muted fw-normal">(${escapeHtml(item.studentCode)})</span></h5>
                        </div>
                        <div>${statusBadgeHtml}</div>
                    </div>

                    <div class="row g-3 mb-3">
                        <div class="col-6 col-md-3">
                            <div class="text-muted small">Mã sinh viên</div>
                            <div class="fw-semibold">${escapeHtml(item.studentCode)}</div>
                        </div>
                        <div class="col-6 col-md-3">
                            <div class="text-muted small">Ngày sinh</div>
                            <div class="fw-semibold">${escapeHtml(item.dateOfBirth)}</div>
                        </div>
                        <div class="col-6 col-md-3">
                            <div class="text-muted small">Lớp hành chính</div>
                            <div class="fw-semibold">${escapeHtml(item.className)}</div>
                        </div>
                        <div class="col-6 col-md-3">
                            <div class="text-muted small">Ngày thi / SBD</div>
                            <div class="fw-semibold">${escapeHtml(item.examDate)} - <span class="text-primary">${escapeHtml(item.candidateNumber)}</span></div>
                        </div>
                    </div>

                    ${item.hasResult ? `
                    <div class="row g-3">
                        <div class="col-4">
                            <div class="score-pill">
                                <div class="score-pill-label">Điểm lý thuyết</div>
                                <div class="score-pill-value">${escapeHtml(item.theoryScore)}</div>
                            </div>
                        </div>
                        <div class="col-4">
                            <div class="score-pill">
                                <div class="score-pill-label">Điểm thực hành</div>
                                <div class="score-pill-value">${escapeHtml(item.practiceScore)}</div>
                            </div>
                        </div>
                        <div class="col-4">
                            <div class="score-pill" style="background:#effdf5; border-color:#bbf7d0;">
                                <div class="score-pill-label">Tổng điểm</div>
                                <div class="score-pill-value" style="color:${item.isPassed ? "#15803d" : "#b91c1c"};">${escapeHtml(item.totalScore)}</div>
                            </div>
                        </div>
                    </div>
                    ` : `
                    <div class="alert alert-info border-0 rounded-3 mb-0">
                        Bài thi ngày <strong>${escapeHtml(item.examDate)}</strong> hiện đang trong quá trình chấm và vào điểm. Vui lòng quay lại tra cứu sau!
                    </div>
                    `}
                </div>
            `;
        });

        resultBody.innerHTML = html;
        resultWrapper.scrollIntoView({ behavior: "smooth", block: "nearest" });
    }

    function renderExamSchedules(label, items) {
        resultWrapper.classList.remove("d-none");
        statusBadge.className = "badge-soft-success";
        statusBadge.textContent = `${label} (${items.length})`;

        let html = `
            <div class="table-responsive">
                <table class="table table-hover align-middle mb-0">
                    <thead class="table-light">
                        <tr>
                            <th>Thí sinh</th>
                            <th>Ngày thi</th>
                            <th>Ca thi</th>
                            <th>Phòng thi</th>
                            <th>Số báo danh</th>
                            <th>Trạng thái</th>
                            <th>Ghi chú</th>
                        </tr>
                    </thead>
                    <tbody>
        `;

        items.forEach(function (item) {
            html += `
                <tr>
                    <td>
                        <div class="fw-bold text-dark">${escapeHtml(item.fullName)}</div>
                        <div class="small text-muted">MSV: ${escapeHtml(item.studentCode)} | Lớp: ${escapeHtml(item.className)}</div>
                    </td>
                    <td><span class="fw-bold text-primary">${escapeHtml(item.examDate)}</span></td>
                    <td>${escapeHtml(item.examShift)}</td>
                    <td><span class="fw-semibold">${escapeHtml(item.examRoom)}</span></td>
                    <td><span class="badge bg-primary rounded-pill px-3 py-2">${escapeHtml(item.candidateNumber)}</span></td>
                    <td><span class="badge-soft-info">${escapeHtml(item.scheduleStatus)}</span></td>
                    <td class="small text-muted">${escapeHtml(item.note)}</td>
                </tr>
            `;
        });

        html += `
                    </tbody>
                </table>
            </div>
        `;

        resultBody.innerHTML = html;
        resultWrapper.scrollIntoView({ behavior: "smooth", block: "nearest" });
    }
});

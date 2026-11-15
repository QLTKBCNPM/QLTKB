
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using QLTKB.Data;
using QLTKB.Models;

namespace QLTKB.Controllers
{
    [Authorize(Roles = "SinhVien")]
    public class DangKyHocPhanController : Controller
    {
        private readonly QLTKBContext _context;

        public DangKyHocPhanController(QLTKBContext context)
        {
            _context = context;
        }

        // Danh sách nhóm lớp học phần có thể đăng ký
        public async Task<IActionResult> Index()
        {
            var tenDangNhap = User.Identity?.Name;

            if (string.IsNullOrEmpty(tenDangNhap))
                return Forbid();

            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);

            if (taiKhoan == null)
                return Forbid();

            var sinhVien = await _context.SinhVien
                .FirstOrDefaultAsync(s => s.TaiKhoanID == taiKhoan.TaiKhoanID);

            if (sinhVien == null)
                return NotFound("Không tìm thấy thông tin sinh viên.");

            var danhSach = await _context.NhomLopHocPhan
                .Include(n => n.LopHocPhan)
                .Where(n => n.TrangThai == true
                    && n.LopHocPhan != null
                    && n.LopHocPhan.TrangThai == true)
                .OrderBy(n => n.MaNhom)
                .ToListAsync();

            var nhomDaDangKy = await _context.DangKyHocPhan
                .Where(d => d.SinhVienID == sinhVien.SinhVienID
                    && d.TrangThai == true)
                .Select(d => d.NhomLopHocPhanID)
                .ToListAsync();

            ViewBag.NhomDaDangKy = nhomDaDangKy;

            return View(danhSach);
        }

        // Xử lý đăng ký nhóm lớp học phần
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(int id)
        {
            var tenDangNhap = User.Identity?.Name;

            if (string.IsNullOrEmpty(tenDangNhap))
                return Forbid();

            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);

            if (taiKhoan == null)
                return Forbid();

            var sinhVien = await _context.SinhVien
                .FirstOrDefaultAsync(s => s.TaiKhoanID == taiKhoan.TaiKhoanID);

            if (sinhVien == null)
                return NotFound("Không tìm thấy thông tin sinh viên.");

            var nhom = await _context.NhomLopHocPhan
                .Include(n => n.LopHocPhan)
                .FirstOrDefaultAsync(n => n.NhomLopHocPhanID == id);

            if (nhom == null || !nhom.TrangThai
                || nhom.LopHocPhan == null
                || !nhom.LopHocPhan.TrangThai)
            {
                TempData["ThongBao"] = "Nhóm lớp học phần không còn mở đăng ký.";
                return RedirectToAction(nameof(Index));
            }

            var dangKyCu = await _context.DangKyHocPhan
                .FirstOrDefaultAsync(d =>
                    d.SinhVienID == sinhVien.SinhVienID
                    && d.NhomLopHocPhanID == id);

            if (dangKyCu != null)
            {
                if (dangKyCu.TrangThai)
                {
                    TempData["ThongBao"] = "Bạn đã đăng ký nhóm lớp học phần này rồi.";
                    return RedirectToAction(nameof(Index));
                }

                dangKyCu.TrangThai = true;
                dangKyCu.NgayDangKy = DateTime.Now;
            }
            else
            {
                var dangKy = new DangKyHocPhan
                {
                    SinhVienID = sinhVien.SinhVienID,
                    NhomLopHocPhanID = id,
                    NgayDangKy = DateTime.Now,
                    TrangThai = true
                };

                _context.DangKyHocPhan.Add(dangKy);
            }

            await _context.SaveChangesAsync();

            TempData["ThongBao"] = "Đăng ký học phần thành công.";

            return RedirectToAction(nameof(Index));

        }

        // Danh sách nhóm lớp học phần sinh viên đã đăng ký
        public async Task<IActionResult> NhomLopHocPhan()
        {
            var tenDangNhap = User.Identity?.Name;

            if (string.IsNullOrEmpty(tenDangNhap))
                return Forbid();

            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);

            if (taiKhoan == null)
                return Forbid();

            var sinhVien = await _context.SinhVien
                .FirstOrDefaultAsync(s => s.TaiKhoanID == taiKhoan.TaiKhoanID);

            if (sinhVien == null)
                return NotFound("Không tìm thấy thông tin sinh viên.");

            var danhSach = await _context.DangKyHocPhan
                .Where(d => d.SinhVienID == sinhVien.SinhVienID
                            && d.TrangThai == true)
                .Include(d => d.NhomLopHocPhan)
                    .ThenInclude(n => n.LopHocPhan)
                        .ThenInclude(lp => lp.HocPhan)
                .Include(d => d.NhomLopHocPhan)
                    .ThenInclude(n => n.LichHocs)
                .OrderBy(d => d.NhomLopHocPhan!.MaNhom)
                .ToListAsync();

            return View(danhSach);
        }

        // Thời khóa biểu của sinh viên
        public async Task<IActionResult> ThoiKhoaBieu()
        {
            var tenDangNhap = User.Identity?.Name;

            if (string.IsNullOrEmpty(tenDangNhap))
                return Forbid();

            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(t => t.TenDangNhap == tenDangNhap);

            if (taiKhoan == null)
                return Forbid();

            var sinhVien = await _context.SinhVien
                .FirstOrDefaultAsync(s => s.TaiKhoanID == taiKhoan.TaiKhoanID);

            if (sinhVien == null)
                return NotFound("Không tìm thấy thông tin sinh viên.");

            var danhSachDangKy = await _context.DangKyHocPhan
                .Where(d => d.SinhVienID == sinhVien.SinhVienID
                            && d.TrangThai == true)
                .Include(d => d.NhomLopHocPhan)
                    .ThenInclude(n => n.LichHocs)
                .Include(d => d.NhomLopHocPhan)
                    .ThenInclude(n => n.LopHocPhan)
                .ToListAsync();

            var thoiKhoaBieu = danhSachDangKy
                .Where(d => d.NhomLopHocPhan != null)
                .SelectMany(d => d.NhomLopHocPhan!.LichHocs)
                .OrderBy(l => l.ThuTrongTuan)
                .ThenBy(l => l.TietBatDau)
                .ToList();

            return View(thoiKhoaBieu);
        }

    }
}


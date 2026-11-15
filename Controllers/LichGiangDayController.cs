using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLTKB.Data;

namespace QLTKB.Controllers
{
    [Authorize(Roles = "GiangVien")]
    public class LichGiangDayController : Controller
    {
        private readonly QLTKBContext _context;

        public LichGiangDayController(QLTKBContext context)
        {
            _context = context;
        }

        // Xem lịch giảng dạy của giảng viên đang đăng nhập
        public async Task<IActionResult> Index()
        {
            // Lấy tên đăng nhập
            var tenDangNhap = User.Identity?.Name;

            if (string.IsNullOrEmpty(tenDangNhap))
                return Forbid();

            // Tìm tài khoản
            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(t =>
                    t.TenDangNhap == tenDangNhap);

            if (taiKhoan == null)
                return Forbid();

            // Tìm thông tin giảng viên tương ứng với tài khoản
            var giangVien = await _context.GiangVien
                .FirstOrDefaultAsync(g =>
                    g.TaiKhoanID == taiKhoan.TaiKhoanID);

            if (giangVien == null)
                return NotFound();

            // Lấy lịch học thuộc các nhóm lớp học phần
            // do giảng viên này phụ trách
            var danhSachLich = await _context.LichHoc
                .Where(l =>
                    l.NhomLopHocPhan != null &&
                    l.NhomLopHocPhan.GiangVienID ==
                    giangVien.GiangVienID)
                .Include(l => l.NhomLopHocPhan)
                    .ThenInclude(n => n.LopHocPhan)
                        .ThenInclude(lp => lp.HocPhan)
                .Include(l => l.NhomLopHocPhan)
                    .ThenInclude(n => n.PhongHoc)
                .OrderBy(l => l.ThuTrongTuan)
                .ThenBy(l => l.TietBatDau)
                .ToListAsync();

            return View(danhSachLich);
        }
    }
}

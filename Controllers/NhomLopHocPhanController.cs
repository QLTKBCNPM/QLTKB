using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using QLTKB.Data;
using QLTKB.Models;

namespace QLTKB.Controllers
{
    [Authorize(Roles = "Admin,GiangVien")]
    public class NhomLopHocPhanController : Controller
    {
        private readonly QLTKBContext _context;

        public NhomLopHocPhanController(QLTKBContext context)
        {
            _context = context;
        }

        // Danh sách nhóm lớp học phần dành cho Admin
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.NhomLopHocPhan
                .Include(n => n.LopHocPhan)
                    .ThenInclude(l => l.HocPhan)
                .Include(n => n.LopHocPhan)
                    .ThenInclude(l => l.HocKy)
                .Include(n => n.GiangVien)
                    .ThenInclude(g => g.TaiKhoan)
                .Include(n => n.PhongHoc)
                .ToListAsync();

            return View(danhSach);
        }

        // Nạp dữ liệu cho các danh sách chọn
        private async Task NapDanhSach()
        {
            ViewBag.LopHocPhanID = new SelectList(
                await _context.LopHocPhan
                    .Where(l => l.TrangThai)
                    .Include(l => l.HocPhan)
                    .ToListAsync(),
                "LopHocPhanID",
                "MaLopHocPhan"
            );

            ViewBag.GiangVienID = new SelectList(
                await _context.GiangVien
                    .Include(g => g.TaiKhoan)
                    .Where(g => g.TaiKhoan != null &&
                                g.TaiKhoan.TrangThai)
                    .ToListAsync(),
                "GiangVienID",
                "MaGiangVien"
            );

            ViewBag.PhongHocID = new SelectList(
                await _context.PhongHoc
                    .Where(p => p.TrangThai)
                    .ToListAsync(),
                "PhongHocID",
                "MaPhong"
            );
        }

        // Kiểm tra mã nhóm trong cùng lớp học phần
        private async Task KiemTraMaNhom(
            NhomLopHocPhan nhom,
            int? idHienTai = null)
        {
            var biTrung = await _context.NhomLopHocPhan.AnyAsync(n =>
                n.LopHocPhanID == nhom.LopHocPhanID &&
                n.MaNhom == nhom.MaNhom &&
                (!idHienTai.HasValue ||
                 n.NhomLopHocPhanID != idHienTai.Value)
            );

            if (biTrung)
            {
                ModelState.AddModelError(
                    "MaNhom",
                    "Mã nhóm đã tồn tại trong lớp học phần này."
                );
            }
        }

        // Kiểm tra sức chứa phòng học
        private async Task KiemTraSiSo(NhomLopHocPhan nhom)
        {
            var phong = await _context.PhongHoc
                .FindAsync(nhom.PhongHocID);

            if (phong != null &&
                nhom.SiSoDuKien > phong.SucChua)
            {
                ModelState.AddModelError(
                    "SiSoDuKien",
                    "Sĩ số dự kiến không được vượt quá sức chứa phòng học."
                );
            }
        }

        // Thêm nhóm lớp học phần - Admin
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            await NapDanhSach();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(NhomLopHocPhan nhom)
        {
            await KiemTraMaNhom(nhom);
            await KiemTraSiSo(nhom);

            if (ModelState.IsValid)
            {
                nhom.TrangThai = true;

                _context.NhomLopHocPhan.Add(nhom);
                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Thêm nhóm lớp học phần thành công.";

                return RedirectToAction(nameof(Index));
            }

            await NapDanhSach();
            return View(nhom);
        }

        // Sửa nhóm lớp học phần - Admin
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var nhom = await _context.NhomLopHocPhan
                .FindAsync(id);

            if (nhom == null)
                return NotFound();

            await NapDanhSach();
            return View(nhom);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(
            int id,
            NhomLopHocPhan nhom)
        {
            if (id != nhom.NhomLopHocPhanID)
                return NotFound();

            await KiemTraMaNhom(nhom, id);
            await KiemTraSiSo(nhom);

            if (ModelState.IsValid)
            {
                var duLieuCu = await _context.NhomLopHocPhan
                    .FindAsync(id);

                if (duLieuCu == null)
                    return NotFound();

                duLieuCu.LopHocPhanID = nhom.LopHocPhanID;
                duLieuCu.MaNhom = nhom.MaNhom;
                duLieuCu.TenNhom = nhom.TenNhom;
                duLieuCu.GiangVienID = nhom.GiangVienID;
                duLieuCu.PhongHocID = nhom.PhongHocID;
                duLieuCu.SiSoDuKien = nhom.SiSoDuKien;

                await _context.SaveChangesAsync();

                TempData["Success"] =
                    "Cập nhật nhóm lớp học phần thành công.";

                return RedirectToAction(nameof(Index));
            }

            await NapDanhSach();
            return View(nhom);
        }

        // Ngừng hoạt động nhóm lớp học phần - Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var nhom = await _context.NhomLopHocPhan
                .FindAsync(id);

            if (nhom == null)
                return NotFound();

            nhom.TrangThai = false;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Đã ngừng hoạt động nhóm lớp học phần.";

            return RedirectToAction(nameof(Index));
        }

        // Khôi phục nhóm lớp học phần - Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Restore(int id)
        {
            var nhom = await _context.NhomLopHocPhan
                .FindAsync(id);

            if (nhom == null)
                return NotFound();

            nhom.TrangThai = true;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Đã khôi phục nhóm lớp học phần.";

            return RedirectToAction(nameof(Index));
        }

        // Danh sách nhóm lớp học phần được phân công cho giảng viên
        [Authorize(Roles = "GiangVien")]
        public async Task<IActionResult> DanhSachCuaToi()
        {
            var tenDangNhap = User.Identity?.Name;

            if (string.IsNullOrEmpty(tenDangNhap))
                return Forbid();

            var taiKhoan = await _context.TaiKhoan
                .FirstOrDefaultAsync(t =>
                    t.TenDangNhap == tenDangNhap);

            if (taiKhoan == null)
                return Forbid();

            var giangVien = await _context.GiangVien
                .FirstOrDefaultAsync(g =>
                    g.TaiKhoanID == taiKhoan.TaiKhoanID);

            if (giangVien == null)
                return NotFound();

            var danhSach = await _context.NhomLopHocPhan
                .Where(n => n.GiangVienID == giangVien.GiangVienID)
                .Include(n => n.LopHocPhan)
                    .ThenInclude(l => l.HocPhan)
                .Include(n => n.LopHocPhan)
                    .ThenInclude(l => l.HocKy)
                .Include(n => n.PhongHoc)
                .ToListAsync();

            return View(danhSach);
        }
    }
}

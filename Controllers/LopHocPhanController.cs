
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using QLTKB.Data;
using QLTKB.Models;

namespace QLTKB.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LopHocPhanController : Controller
    {
        private readonly QLTKBContext _context;

        public LopHocPhanController(QLTKBContext context)
        {
            _context = context;
        }

        // Danh sách lớp học phần
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.LopHocPhan
                .Include(l => l.HocPhan)
                .Include(l => l.HocKy)
                .Include(l => l.GiangVien)
                    .ThenInclude(g => g.TaiKhoan)
                .Include(l => l.PhongHoc)
                .ToListAsync();

            return View(danhSach);
        }

        // Nạp dữ liệu cho các danh sách chọn
        private async Task NapDanhSach()
        {
            ViewBag.HocPhanID = new SelectList(
                await _context.HocPhan
                    .Where(h => h.TrangThai)
                    .ToListAsync(),
                "HocPhanID",
                "TenHocPhan"
            );

            ViewBag.HocKyID = new SelectList(
                await _context.HocKy.ToListAsync(),
                "HocKyID",
                "TenHocKy"
            );

            ViewBag.GiangVienID = new SelectList(
                await _context.GiangVien
                    .Include(g => g.TaiKhoan)
                    .Where(g => g.TaiKhoan != null && g.TaiKhoan.TrangThai)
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

        // Kiểm tra phân công giảng viên và học phần
        private async Task KiemTraPhanCongGiangVien(
            LopHocPhan lopHocPhan,
            int? idHienTai = null)
        {
            var biTrung = await _context.LopHocPhan.AnyAsync(l =>
                l.TrangThai &&
                (!idHienTai.HasValue || l.LopHocPhanID != idHienTai.Value) &&
                (
                    (l.GiangVienID == lopHocPhan.GiangVienID &&
                     l.HocPhanID != lopHocPhan.HocPhanID)
                    ||
                    (l.HocPhanID == lopHocPhan.HocPhanID &&
                     l.GiangVienID != lopHocPhan.GiangVienID)
                )
            );

            if (biTrung)
            {
                ModelState.AddModelError(
                    "GiangVienID",
                    "Mỗi giảng viên chỉ phụ trách một học phần và mỗi học phần chỉ được phân công một giảng viên. Vui lòng kiểm tra lại."
                );
            }
        }

        // Thêm lớp học phần
        public async Task<IActionResult> Create()
        {
            await NapDanhSach();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LopHocPhan lopHocPhan)
        {
            if (await _context.LopHocPhan.AnyAsync(
                l => l.MaLopHocPhan == lopHocPhan.MaLopHocPhan))
            {
                ModelState.AddModelError(
                    "MaLopHocPhan",
                    "Mã lớp học phần đã tồn tại."
                );
            }

            var phong = await _context.PhongHoc
                .FindAsync(lopHocPhan.PhongHocID);

            if (phong != null && lopHocPhan.SiSoDuKien > phong.SucChua)
            {
                ModelState.AddModelError(
                    "SiSoDuKien",
                    "Sĩ số dự kiến không được vượt quá sức chứa phòng học."
                );
            }

            await KiemTraPhanCongGiangVien(lopHocPhan);

            if (ModelState.IsValid)
            {
                lopHocPhan.TrangThai = true;

                _context.LopHocPhan.Add(lopHocPhan);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm lớp học phần thành công.";

                return RedirectToAction(nameof(Index));
            }

            await NapDanhSach();
            return View(lopHocPhan);
        }

        // Sửa lớp học phần
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var lopHocPhan = await _context.LopHocPhan
                .FindAsync(id);

            if (lopHocPhan == null)
                return NotFound();

            await NapDanhSach();
            return View(lopHocPhan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, LopHocPhan lopHocPhan)
        {
            if (id != lopHocPhan.LopHocPhanID)
                return NotFound();

            if (await _context.LopHocPhan.AnyAsync(
                l => l.MaLopHocPhan == lopHocPhan.MaLopHocPhan
                && l.LopHocPhanID != id))
            {
                ModelState.AddModelError(
                    "MaLopHocPhan",
                    "Mã lớp học phần đã tồn tại."
                );
            }

            var phong = await _context.PhongHoc
                .FindAsync(lopHocPhan.PhongHocID);

            if (phong != null && lopHocPhan.SiSoDuKien > phong.SucChua)
            {
                ModelState.AddModelError(
                    "SiSoDuKien",
                    "Sĩ số dự kiến không được vượt quá sức chứa phòng học."
                );
            }

            await KiemTraPhanCongGiangVien(lopHocPhan, id);

            if (ModelState.IsValid)
            {
                var duLieuCu = await _context.LopHocPhan
                    .FindAsync(id);

                if (duLieuCu == null)
                    return NotFound();

                duLieuCu.MaLopHocPhan = lopHocPhan.MaLopHocPhan;
                duLieuCu.HocPhanID = lopHocPhan.HocPhanID;
                duLieuCu.HocKyID = lopHocPhan.HocKyID;
                duLieuCu.GiangVienID = lopHocPhan.GiangVienID;
                duLieuCu.PhongHocID = lopHocPhan.PhongHocID;
                duLieuCu.SiSoDuKien = lopHocPhan.SiSoDuKien;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật lớp học phần thành công.";

                return RedirectToAction(nameof(Index));
            }

            await NapDanhSach();
            return View(lopHocPhan);
        }

        // Ngừng hoạt động lớp học phần
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var lopHocPhan = await _context.LopHocPhan.FindAsync(id);

            if (lopHocPhan == null)
                return NotFound();

            lopHocPhan.TrangThai = false;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã ngừng hoạt động lớp học phần.";

            return RedirectToAction(nameof(Index));
        }

        // Khôi phục lớp học phần
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            var lopHocPhan = await _context.LopHocPhan.FindAsync(id);

            if (lopHocPhan == null)
                return NotFound();

            lopHocPhan.TrangThai = true;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Đã khôi phục lớp học phần.";

            return RedirectToAction(nameof(Index));
        }
    }
}


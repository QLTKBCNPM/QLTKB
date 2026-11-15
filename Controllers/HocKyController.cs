
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLTKB.Data;
using QLTKB.Models;

namespace QLTKB.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HocKyController : Controller
    {
        private readonly QLTKBContext _context;

        public HocKyController(QLTKBContext context)
        {
            _context = context;
        }

        // Hiển thị danh sách học kỳ
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.HocKy
                .OrderByDescending(hk => hk.NamHoc)
                .ThenBy(hk => hk.MaHocKy)
                .ToListAsync();

            return View(danhSach);
        }

        // Hiển thị form thêm học kỳ
        public IActionResult Create()
        {
            return View();
        }

        // Xử lý thêm học kỳ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(HocKy hocKy)
        {
            bool daTonTai = await _context.HocKy
                .AnyAsync(hk => hk.MaHocKy == hocKy.MaHocKy);

            if (daTonTai)
            {
                ModelState.AddModelError(
                    "MaHocKy",
                    "Mã học kỳ đã tồn tại."
                );
            }

            if (hocKy.NgayKetThuc <= hocKy.NgayBatDau)
            {
                ModelState.AddModelError(
                    "NgayKetThuc",
                    "Ngày kết thúc phải sau ngày bắt đầu."
                );
            }

            if (ModelState.IsValid)
            {
                _context.HocKy.Add(hocKy);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm học kỳ thành công.";
                return RedirectToAction(nameof(Index));
            }

            return View(hocKy);
        }

        // Hiển thị form chỉnh sửa
        public async Task<IActionResult> Edit(int id)
        {
            var hocKy = await _context.HocKy.FindAsync(id);

            if (hocKy == null)
                return NotFound();

            return View(hocKy);
        }

        // Xử lý chỉnh sửa học kỳ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, HocKy hocKy)
        {
            if (id != hocKy.HocKyID)
                return NotFound();

            bool daTonTai = await _context.HocKy
                .AnyAsync(hk =>
                    hk.MaHocKy == hocKy.MaHocKy &&
                    hk.HocKyID != id);

            if (daTonTai)
            {
                ModelState.AddModelError(
                    "MaHocKy",
                    "Mã học kỳ đã tồn tại."
                );
            }

            if (hocKy.NgayKetThuc <= hocKy.NgayBatDau)
            {
                ModelState.AddModelError(
                    "NgayKetThuc",
                    "Ngày kết thúc phải sau ngày bắt đầu."
                );
            }

            if (ModelState.IsValid)
            {
                _context.HocKy.Update(hocKy);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật học kỳ thành công.";
                return RedirectToAction(nameof(Index));
            }

            return View(hocKy);
        }

        // Xóa học kỳ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var hocKy = await _context.HocKy.FindAsync(id);

            if (hocKy == null)
                return NotFound();

            _context.HocKy.Remove(hocKy);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa học kỳ thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}


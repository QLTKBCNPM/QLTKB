using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using QLTKB.Data;
using QLTKB.Models.ViewModels;

namespace QLTKB.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ThongKeController : Controller
    {
        private readonly QLTKBContext _context;

        public ThongKeController(QLTKBContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index(string? namHoc, string? tenHocKy)
        {
            // Lấy danh sách năm học và học kỳ từ database
            ViewBag.DanhSachNamHoc = await _context.HocKy
                .Select(h => h.NamHoc)
                .Distinct()
                .OrderByDescending(n => n)
                .ToListAsync();

            ViewBag.DanhSachHocKy = await _context.HocKy
                .Select(h => h.TenHocKy)
                .Distinct()
                .OrderBy(h => h)
                .ToListAsync();

            // Lưu giá trị bộ lọc đang chọn
            ViewBag.NamHocHienTai = namHoc;
            ViewBag.HocKyHienTai = tenHocKy;

            // Lọc lớp học phần theo năm học và học kỳ
            var lopHocPhanQuery = _context.LopHocPhan.AsQueryable();

            if (!string.IsNullOrEmpty(namHoc))
            {
                lopHocPhanQuery = lopHocPhanQuery
                    .Where(l => l.HocKy != null &&
                                l.HocKy.NamHoc == namHoc);
            }

            if (!string.IsNullOrEmpty(tenHocKy))
            {
                lopHocPhanQuery = lopHocPhanQuery
                    .Where(l => l.HocKy != null &&
                                l.HocKy.TenHocKy == tenHocKy);
            }

            // Lọc nhóm lớp học phần
            var nhomQuery = _context.NhomLopHocPhan
                .Where(n => n.LopHocPhan != null &&
                            (string.IsNullOrEmpty(namHoc) || n.LopHocPhan.HocKy!.NamHoc == namHoc) &&
                            (string.IsNullOrEmpty(tenHocKy) ||
                             n.LopHocPhan.HocKy!.TenHocKy == tenHocKy));

            // Lọc lịch học
            var lichQuery = _context.LichHoc
                .Where(l => l.NhomLopHocPhan != null &&
                            l.NhomLopHocPhan.LopHocPhan != null &&
                            (string.IsNullOrEmpty(namHoc) ||
                             l.NhomLopHocPhan.LopHocPhan.HocKy!.NamHoc == namHoc) &&
                            (string.IsNullOrEmpty(tenHocKy) ||
                             l.NhomLopHocPhan.LopHocPhan.HocKy!.TenHocKy == tenHocKy));

            var model = new TongQuanThongKeViewModel
            {
                TongSinhVien = await _context.DangKyHocPhan
                    .Where(d => d.NhomLopHocPhan != null &&
                                d.NhomLopHocPhan.LopHocPhan != null &&
                                (string.IsNullOrEmpty(namHoc) ||
                                 d.NhomLopHocPhan.LopHocPhan.HocKy!.NamHoc == namHoc) &&
                                (string.IsNullOrEmpty(tenHocKy) ||
                                 d.NhomLopHocPhan.LopHocPhan.HocKy!.TenHocKy == tenHocKy))
                    .Select(d => d.SinhVienID)
                    .Distinct()
                    .CountAsync(),

                TongGiangVien = await nhomQuery
                    .Select(n => n.GiangVienID)
                    .Distinct()
                    .CountAsync(),

                TongHocPhan = await lopHocPhanQuery
                    .Select(l => l.HocPhanID)
                    .Distinct()
                    .CountAsync(),

                TongLopHocPhan = await lopHocPhanQuery.CountAsync(),

                TongPhongHoc = await nhomQuery
                    .Select(n => n.PhongHocID)
                    .Distinct()
                    .CountAsync(),

                TongLichHoc = await lichQuery.CountAsync()
            };

            // Thống kê số lịch học theo thứ
            var thongKeTheoThu = await lichQuery
                .GroupBy(l => l.ThuTrongTuan)
                .Select(g => new
                {
                    Thu = g.Key,
                    SoLuong = g.Count()
                })
                .ToListAsync();

            model.LichHocTheoThu = Enumerable.Range(2, 7)
                .Select(thu => new LichHocTheoThuViewModel
                {
                    Thu = thu,
                    TenThu = thu == 8 ? "Chủ nhật" : $"Thứ {thu}",
                    SoLuongLichHoc = thongKeTheoThu
                        .Where(x => x.Thu == thu)
                        .Select(x => x.SoLuong)
                        .FirstOrDefault()
                })
                .ToList();

            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> ExportExcel(string? namHoc, string? tenHocKy)
        {
            // Lọc lớp học phần
            var lopHocPhanQuery = _context.LopHocPhan.AsQueryable();

            if (!string.IsNullOrEmpty(namHoc))
            {
                lopHocPhanQuery = lopHocPhanQuery
                    .Where(l => l.HocKy != null && l.HocKy.NamHoc == namHoc);
            }

            if (!string.IsNullOrEmpty(tenHocKy))
            {
                lopHocPhanQuery = lopHocPhanQuery
                    .Where(l => l.HocKy != null && l.HocKy.TenHocKy == tenHocKy);
            }

            // Lọc nhóm lớp học phần
            var nhomQuery = _context.NhomLopHocPhan
                .Where(n => n.LopHocPhan != null &&
                            (string.IsNullOrEmpty(namHoc) || n.LopHocPhan.HocKy!.NamHoc == namHoc) &&
                            (string.IsNullOrEmpty(tenHocKy) ||
                             n.LopHocPhan.HocKy!.TenHocKy == tenHocKy));

            // Lọc lịch học
            var lichQuery = _context.LichHoc
                .Where(l => l.NhomLopHocPhan != null &&
                            l.NhomLopHocPhan.LopHocPhan != null &&
                            (string.IsNullOrEmpty(namHoc) ||
                             l.NhomLopHocPhan.LopHocPhan.HocKy!.NamHoc == namHoc) &&
                            (string.IsNullOrEmpty(tenHocKy) ||
                             l.NhomLopHocPhan.LopHocPhan.HocKy!.TenHocKy == tenHocKy));

            // Tính toán số liệu thống kê
            var tongSinhVien = await _context.DangKyHocPhan
                .Where(d => d.NhomLopHocPhan != null &&
                            d.NhomLopHocPhan.LopHocPhan != null &&
                            (string.IsNullOrEmpty(namHoc) ||
                             d.NhomLopHocPhan.LopHocPhan.HocKy!.NamHoc == namHoc) &&
                            (string.IsNullOrEmpty(tenHocKy) ||
                             d.NhomLopHocPhan.LopHocPhan.HocKy!.TenHocKy == tenHocKy))
                .Select(d => d.SinhVienID)
                .Distinct()
                .CountAsync();

            var tongGiangVien = await nhomQuery
                .Select(n => n.GiangVienID)
                .Distinct()
                .CountAsync();

            var tongHocPhan = await lopHocPhanQuery
                .Select(l => l.HocPhanID)
                .Distinct()
                .CountAsync();

            var tongLopHocPhan = await lopHocPhanQuery.CountAsync();

            var tongPhongHoc = await nhomQuery
                .Select(n => n.PhongHocID)
                .Distinct()
                .CountAsync();

            var tongLichHoc = await lichQuery.CountAsync();

            // Tạo file Excel
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("ThongKe");

            worksheet.Cell("B1").Value = "BÁO CÁO THỐNG KÊ THỜI KHÓA BIỂU";
            worksheet.Range("B1:C1").Merge();
            worksheet.Cell("A1").Style.Font.Bold = true;
            worksheet.Cell("A1").Style.Font.FontSize = 16;
            worksheet.Cell("A1").Style.Alignment.Horizontal =
                XLAlignmentHorizontalValues.Center;

            worksheet.Cell("A2").Value = "Năm học:";
            worksheet.Cell("B2").Value = string.IsNullOrEmpty(namHoc) ? "Tất cả" : namHoc;

            worksheet.Cell("A3").Value = "Học kỳ:";
            worksheet.Cell("B3").Value = string.IsNullOrEmpty(tenHocKy) ? "Tất cả" : tenHocKy;

            worksheet.Cell("A5").Value = "STT";
            worksheet.Cell("B5").Value = "Nội dung thống kê";
            worksheet.Cell("C5").Value = "Số lượng";

            var header = worksheet.Range("A5:C5");
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.LightBlue;
            header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var data = new[]
            {
        new object[] { 1, "Tổng số sinh viên", tongSinhVien },
        new object[] { 2, "Tổng số giảng viên", tongGiangVien },
        new object[] { 3, "Tổng số học phần", tongHocPhan },
        new object[] { 4, "Tổng số lớp học phần", tongLopHocPhan },
        new object[] { 5, "Tổng số phòng học", tongPhongHoc },
        new object[] { 6, "Tổng số lịch học", tongLichHoc }
    };

            for (int i = 0; i < data.Length; i++)
            {
                worksheet.Cell(i + 6, 1).Value = (int)data[i][0];
                worksheet.Cell(i + 6, 2).Value = (string)data[i][1];
                worksheet.Cell(i + 6, 3).Value = (int)data[i][2];
            }

            worksheet.Columns().AdjustToContents();
            worksheet.Range("A5:C11").Style.Border.OutsideBorder =
                XLBorderStyleValues.Thin;
            worksheet.Range("A5:C11").Style.Border.InsideBorder =
                XLBorderStyleValues.Thin;

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            var fileName = $"ThongKe_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }

    }
}


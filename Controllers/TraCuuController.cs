using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QLTKB.Data;
using QLTKB.Models.ViewModels;

namespace QLTKB.Controllers
{
    [Authorize(Roles = "Admin")]
    public class TraCuuController : Controller
    {
        private readonly QLTKBContext _context;

        public TraCuuController(QLTKBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index(TraCuuThoiKhoaBieuViewModel model)
        {
            // Lấy danh sách sinh viên
            model.DanhSachSinhVien = await _context.SinhVien
                .AsNoTracking()
                .OrderBy(sv => sv.MaSinhVien)
                .Select(sv => new SelectListItem
                {
                    Value = sv.SinhVienID.ToString(),
                    Text = sv.MaSinhVien + " - " + sv.TaiKhoan.HoTen
                })
                .ToListAsync();

            // Lấy danh sách giảng viên
            model.DanhSachGiangVien = await _context.GiangVien
                .AsNoTracking()
                .OrderBy(gv => gv.MaGiangVien)
                .Select(gv => new SelectListItem
                {
                    Value = gv.GiangVienID.ToString(),
                    Text = gv.MaGiangVien + " - " + gv.TaiKhoan.HoTen
                })
                .ToListAsync();

            // Lấy danh sách học phần
            model.DanhSachHocPhan = await _context.HocPhan
                .AsNoTracking()
                .OrderBy(hp => hp.MaHocPhan)
                .Select(hp => new SelectListItem
                {
                    Value = hp.HocPhanID.ToString(),
                    Text = hp.MaHocPhan + " - " + hp.TenHocPhan
                })
                .ToListAsync();

            // Lấy danh sách phòng học
            model.DanhSachPhongHoc = await _context.PhongHoc
                .AsNoTracking()
                .OrderBy(ph => ph.MaPhong)
                .Select(ph => new SelectListItem
                {
                    Value = ph.PhongHocID.ToString(),
                    Text = ph.MaPhong + " - " + ph.TenPhong
                })
                .ToListAsync();

            // Lấy danh sách học kỳ
            model.DanhSachHocKy = await _context.HocKy
                .AsNoTracking()
                .OrderByDescending(hk => hk.HocKyID)
                .Select(hk => new SelectListItem
                {
                    Value = hk.HocKyID.ToString(),
                    Text = hk.TenHocKy + " - " + hk.NamHoc
                })
                .ToListAsync();

            // Khởi tạo truy vấn lịch học
            var query = _context.LichHoc
                .AsNoTracking()
                .AsQueryable();

            // Lọc theo học kỳ
            if (model.HocKyID.HasValue)
            {
                query = query.Where(lh =>
                    lh.NhomLopHocPhan.LopHocPhan.HocKyID == model.HocKyID.Value);
            }

            // Lọc theo thứ trong tuần
            if (model.ThuTrongTuan.HasValue)
            {
                query = query.Where(lh =>
                    lh.ThuTrongTuan == model.ThuTrongTuan.Value);
            }

            // Lọc theo đối tượng được chọn
            if (model.DoiTuongID.HasValue &&
                !string.IsNullOrEmpty(model.LoaiTraCuu))
            {
                switch (model.LoaiTraCuu)
                {
                    case "SinhVien":
                        var nhomDaDangKy = _context.DangKyHocPhan
                            .Where(dk => dk.TrangThai == true &&
                                dk.SinhVienID == model.DoiTuongID.Value)
                            .Select(dk => dk.NhomLopHocPhanID);

                        query = query.Where(lh =>
                            nhomDaDangKy.Contains(lh.NhomLopHocPhanID));
                        break;

                    case "GiangVien":
                        query = query.Where(lh =>
                            lh.NhomLopHocPhan.GiangVienID == model.DoiTuongID.Value);
                        break;

                    case "HocPhan":
                        query = query.Where(lh =>
                            lh.NhomLopHocPhan.LopHocPhan.HocPhanID == model.DoiTuongID.Value);
                        break;

                    case "PhongHoc":
                        query = query.Where(lh =>
                            lh.NhomLopHocPhan.PhongHocID == model.DoiTuongID.Value);
                        break;

                    default:
                        model.ThongBao = "Đối tượng tra cứu không hợp lệ.";
                        break;
                }
            }

            // Lấy kết quả lịch học
            if (model.ThongBao == null)
            {
                model.DanhSachLichHoc = await query
                    .OrderBy(lh => lh.ThuTrongTuan)
                    .ThenBy(lh => lh.TietBatDau)
                    .Select(lh => new ThongTinLichHocViewModel
                    {
                        MaHocPhan = lh.NhomLopHocPhan.LopHocPhan.HocPhan.MaHocPhan,
                        TenHocPhan = lh.NhomLopHocPhan.LopHocPhan.HocPhan.TenHocPhan,
                        MaLopHocPhan = lh.NhomLopHocPhan.LopHocPhan.MaLopHocPhan,
                        MaNhom = lh.NhomLopHocPhan.MaNhom,
                        TenGiangVien = lh.NhomLopHocPhan.GiangVien.TaiKhoan.HoTen,
                        TenPhongHoc = lh.NhomLopHocPhan.PhongHoc.TenPhong,
                        ThuTrongTuan = lh.ThuTrongTuan,
                        TietBatDau = lh.TietBatDau,
                        SoTiet = lh.SoTiet,
                        NgayBatDau = lh.NgayBatDau,
                        NgayKetThuc = lh.NgayKetThuc
                    })
                    .ToListAsync();
            }

            return View(model);
        }
    }
}

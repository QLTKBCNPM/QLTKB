using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using QLTKB.Data;
using QLTKB.Models;

namespace QLTKB.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LichHocController : Controller
    {
        private readonly QLTKBContext _context;

        public LichHocController(QLTKBContext context)
        {
            _context = context;
        }

        // Hiển thị lịch học theo lớp học phần và nhóm lớp học phần.
        public async Task<IActionResult> Index()
        {
            var danhSach = await _context.LopHocPhan
                .Include(lhp => lhp.HocPhan)
                .Include(lhp => lhp.HocKy)
                .Include(lhp => lhp.NhomLopHocPhans)
                    .ThenInclude(n => n.LichHocs)
                .Include(lhp => lhp.NhomLopHocPhans)
                    .ThenInclude(n => n.GiangVien)
                        .ThenInclude(gv => gv.TaiKhoan)
                .Include(lhp => lhp.NhomLopHocPhans)
                    .ThenInclude(n => n.PhongHoc)
                .OrderBy(lhp => lhp.MaLopHocPhan)
                .ToListAsync();

            return View(danhSach);
        }

        // Nạp dữ liệu cho các danh sách lựa chọn.
        private async Task NapDanhSach(
            int? lopHocPhanID = null,
            int? selectedNhomID = null,
            bool hienTatCaNhom = false,
            int? selectedGiangVienID = null,
            int? selectedPhongHocID = null)
        {
            var danhSachLop = await _context.LopHocPhan
                .Where(l => l.TrangThai)
                .Include(l => l.HocPhan)
                .OrderBy(l => l.MaLopHocPhan)
                .ToListAsync();

            ViewBag.LopHocPhanID = new SelectList(
                danhSachLop.Select(l => new
                {
                    l.LopHocPhanID,
                    TenHienThi = l.MaLopHocPhan + " - " +
                        (l.HocPhan != null
                            ? l.HocPhan.TenHocPhan
                            : "Chưa có học phần")
                }),
                "LopHocPhanID",
                "TenHienThi",
                lopHocPhanID);

            var danhSachNhom = new List<NhomLopHocPhan>();

            if (lopHocPhanID.HasValue)
            {
                danhSachNhom = await _context.NhomLopHocPhan
                    .Where(n =>
                        n.LopHocPhanID == lopHocPhanID.Value &&
                        n.TrangThai &&
                        n.LopHocPhan.TrangThai)
                    .OrderBy(n => n.MaNhom)
                    .ToListAsync();
            }
            else if (hienTatCaNhom)
            {
                danhSachNhom = await _context.NhomLopHocPhan
                    .Where(n => n.TrangThai && n.LopHocPhan.TrangThai)
                    .OrderBy(n => n.MaNhom)
                    .ToListAsync();
            }

            ViewBag.NhomLopHocPhanID = new SelectList(
                danhSachNhom.Select(n => new
                {
                    n.NhomLopHocPhanID,
                    TenHienThi = n.MaNhom + " - " + n.TenNhom
                }),
                "NhomLopHocPhanID",
                "TenHienThi",
                selectedNhomID);

            var danhSachGiangVien = await _context.GiangVien
                .Include(gv => gv.TaiKhoan)
                .Where(gv =>
                    gv.TaiKhoan != null &&
                    gv.TaiKhoan.TrangThai)
                .OrderBy(gv => gv.TaiKhoan!.HoTen)
                .ToListAsync();

            ViewBag.GiangVienID = new SelectList(
                danhSachGiangVien.Select(gv => new
                {
                    gv.GiangVienID,
                    TenHienThi = gv.TaiKhoan!.HoTen
                }),
                "GiangVienID",
                "TenHienThi",
                selectedGiangVienID);

            var danhSachPhong = await _context.PhongHoc
                .Where(p => p.TrangThai)
                .OrderBy(p => p.MaPhong)
                .ToListAsync();

            ViewBag.PhongHocID = new SelectList(
                danhSachPhong.Select(p => new
                {
                    p.PhongHocID,
                    TenHienThi = p.MaPhong
                }),
                "PhongHocID",
                "TenHienThi",
                selectedPhongHocID);
        }

        // Lấy danh sách nhóm theo lớp học phần.
        [HttpGet]
        public async Task<IActionResult> LayNhomTheoLopHocPhan(int lopHocPhanID)
        {
            var danhSach = await _context.NhomLopHocPhan
                .Where(n =>
                    n.LopHocPhanID == lopHocPhanID &&
                    n.TrangThai &&
                    n.LopHocPhan.TrangThai)
                .OrderBy(n => n.MaNhom)
                .Select(n => new
                {
                    id = n.NhomLopHocPhanID,
                    text = n.MaNhom + " - " + n.TenNhom
                })
                .ToListAsync();

            return Json(danhSach);
        }

        // Lấy các lịch có khoảng ngày giao nhau.
        private async Task<List<LichHoc>> LayLichLienQuan(
            LichHoc lichHoc,
            int? idHienTai = null)
        {
            return await _context.LichHoc
                .Include(l => l.NhomLopHocPhan)
                    .ThenInclude(n => n!.LopHocPhan)
                        .ThenInclude(lhp => lhp!.HocPhan)
                .Include(l => l.NhomLopHocPhan)
                    .ThenInclude(n => n!.GiangVien)
                        .ThenInclude(gv => gv!.TaiKhoan)
                .Include(l => l.NhomLopHocPhan)
                    .ThenInclude(n => n!.PhongHoc)
                .Where(l =>
                    l.NgayBatDau <= lichHoc.NgayKetThuc &&
                    l.NgayKetThuc >= lichHoc.NgayBatDau &&
                    (!idHienTai.HasValue ||
                     l.LichHocID != idHienTai.Value))
                .ToListAsync();
        }

        // Xác định các lịch bị trùng giảng viên hoặc phòng học.
        private List<string> TaoDanhSachXungDot(
            LichHoc lichMoi,
            IEnumerable<LichHoc> danhSachLich,
            int? giangVienID,
            int? phongHocID)
        {
            var ketQua = new List<string>();

            int tietMoiKetThuc =
                lichMoi.TietBatDau + lichMoi.SoTiet - 1;

            foreach (var lichCu in danhSachLich)
            {
                var nhomCu = lichCu.NhomLopHocPhan;

                if (nhomCu == null ||
                    lichCu.ThuTrongTuan != lichMoi.ThuTrongTuan)
                {
                    continue;
                }

                int tietCuKetThuc =
                    lichCu.TietBatDau + lichCu.SoTiet - 1;

                bool trungTiet =
                    lichMoi.TietBatDau <= tietCuKetThuc &&
                    tietMoiKetThuc >= lichCu.TietBatDau;

                if (!trungTiet)
                    continue;

                bool trungPhong =
                    phongHocID.HasValue &&
                    phongHocID.Value == nhomCu.PhongHocID;

                bool trungGiangVien =
                    giangVienID.HasValue &&
                    giangVienID.Value == nhomCu.GiangVienID;

                if (!trungPhong && !trungGiangVien)
                    continue;

                string lop =
                    nhomCu.LopHocPhan?.MaLopHocPhan ?? "Chưa xác định";

                string nhom = nhomCu.MaNhom;

                string giangVien =
                    nhomCu.GiangVien?.TaiKhoan?.HoTen ?? "Chưa xác định";

                string phong =
                    nhomCu.PhongHoc?.MaPhong ?? "Chưa xác định";

                string hocPhan =
                    nhomCu.LopHocPhan?.HocPhan?.TenHocPhan ?? "";

                string thongTinLich =
                    $"{lop} / {nhom}" +
                    (string.IsNullOrEmpty(hocPhan) ? "" : $" - {hocPhan}") +
                    $"; Thứ {lichCu.ThuTrongTuan}, " +
                    $"tiết {lichCu.TietBatDau}-{tietCuKetThuc}; " +
                    $"{lichCu.SoTiet} tiết; " +
                    $"Giảng viên: {giangVien}; Phòng: {phong}.";

                if (trungGiangVien)
                {
                    ketQua.Add(
                        "Trùng giảng viên. Lịch bị trùng với " +
                        thongTinLich);
                }

                if (trungPhong)
                {
                    ketQua.Add(
                        "Trùng phòng học. Lịch bị trùng với " +
                        thongTinLich);
                }
            }

            return ketQua;
        }

        // Kiểm tra tính hợp lệ và xung đột lịch học.
        private async Task<List<string>> KiemTraLich(
            LichHoc lichHoc,
            int? idHienTai = null,
            int? giangVienIDMoi = null,
            int? phongHocIDMoi = null)
        {
            if (lichHoc.NgayKetThuc < lichHoc.NgayBatDau)
            {
                ModelState.AddModelError(
                    "NgayKetThuc",
                    "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu.");
            }

            if (lichHoc.ThuTrongTuan < 2 ||
                lichHoc.ThuTrongTuan > 8)
            {
                ModelState.AddModelError(
                    "ThuTrongTuan",
                    "Thứ trong tuần phải từ 2 đến 8.");
            }

            if (lichHoc.SoTiet < 1 || lichHoc.SoTiet > 5)
            {
                ModelState.AddModelError(
                    "SoTiet",
                    "Số tiết phải từ 1 đến 5.");
            }

            int tietKetThuc =
                lichHoc.TietBatDau + lichHoc.SoTiet - 1;

            bool tietHopLe =
                (lichHoc.TietBatDau >= 1 &&
                 lichHoc.TietBatDau <= 5 &&
                 tietKetThuc <= 5) ||
                (lichHoc.TietBatDau >= 6 &&
                 lichHoc.TietBatDau <= 10 &&
                 tietKetThuc <= 10);

            if (!tietHopLe)
            {
                ModelState.AddModelError(
                    "TietBatDau",
                    "Buổi học không được vượt qua tiết 5 sang tiết 6.");
            }

            if (lichHoc.NgayKetThuc < lichHoc.NgayBatDau ||
                lichHoc.ThuTrongTuan < 2 ||
                lichHoc.ThuTrongTuan > 8 ||
                lichHoc.SoTiet < 1 ||
                lichHoc.SoTiet > 5 ||
                !tietHopLe)
            {
                return new List<string>();
            }

            var nhom = await _context.NhomLopHocPhan
                .FirstOrDefaultAsync(n =>
                    n.NhomLopHocPhanID == lichHoc.NhomLopHocPhanID);

            int? gvID = giangVienIDMoi ?? nhom?.GiangVienID;
            int? pID = phongHocIDMoi ?? nhom?.PhongHocID;

            if (!gvID.HasValue || !pID.HasValue)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Không xác định được giảng viên hoặc phòng học của nhóm.");

                return new List<string>();
            }

            var lichLienQuan =
                await LayLichLienQuan(lichHoc, idHienTai);

            var xungDot = TaoDanhSachXungDot(
                lichHoc,
                lichLienQuan,
                gvID,
                pID);

            foreach (var item in xungDot)
            {
                // ModelOnly trong Create.cshtml sẽ hiển thị các thông báo này.
                ModelState.AddModelError(string.Empty, item);
            }

            return xungDot;
        }

        // Tìm tối đa 5 khung giờ gợi ý không trùng giảng viên hoặc phòng.
        // Kiểu tuple tương thích trực tiếp với Create.cshtml hiện tại.
        private async Task<List<(int Thu, int Tiet)>> TimLichGoiY(
            LichHoc lichHoc,
            int? giangVienID,
            int? phongHocID,
            int? idHienTai = null)
        {
            var ketQua = new List<(int Thu, int Tiet)>();

            if (!giangVienID.HasValue ||
                !phongHocID.HasValue ||
                lichHoc.NgayKetThuc < lichHoc.NgayBatDau ||
                lichHoc.SoTiet < 1 ||
                lichHoc.SoTiet > 5)
            {
                return ketQua;
            }

            var lichLienQuan =
                await LayLichLienQuan(lichHoc, idHienTai);

            for (int thu = 2; thu <= 8; thu++)
            {
                for (int tiet = 1; tiet <= 10; tiet++)
                {
                    int tietKetThuc =
                        tiet + lichHoc.SoTiet - 1;

                    // Không cho phép lịch vượt qua tiết 5 sang tiết 6.
                    if ((tiet <= 5 && tietKetThuc > 5) ||
                        (tiet >= 6 && tietKetThuc > 10))
                    {
                        continue;
                    }

                    var lichThu = new LichHoc
                    {
                        ThuTrongTuan = thu,
                        TietBatDau = tiet,
                        SoTiet = lichHoc.SoTiet,
                        NgayBatDau = lichHoc.NgayBatDau,
                        NgayKetThuc = lichHoc.NgayKetThuc
                    };

                    var xungDot = TaoDanhSachXungDot(
                        lichThu,
                        lichLienQuan,
                        giangVienID,
                        phongHocID);

                    if (xungDot.Count == 0)
                    {
                        ketQua.Add((thu, tiet));

                        if (ketQua.Count >= 5)
                            return ketQua;
                    }
                }
            }

            return ketQua;
        }

        private async Task NapLaiDuLieuCreate(
            int? lopHocPhanID,
            int? nhomID,
            string cheDoNhom,
            int? giangVienID,
            int? phongHocID)
        {
            ViewBag.CheDoNhom = cheDoNhom;

            await NapDanhSach(
                lopHocPhanID,
                nhomID,
                false,
                giangVienID,
                phongHocID);
        }

        // GET: LichHoc/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.CheDoNhom = "chon";

            await NapDanhSach();

            return View(new LichHoc
            {
                NgayBatDau = DateOnly.FromDateTime(DateTime.Today),
                NgayKetThuc = DateOnly.FromDateTime(DateTime.Today)
            });
        }

       
// POST: LichHoc/Create
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(
    LichHoc lichHoc,
    int? LopHocPhanID,
    string? cheDoNhom,
    string? MaNhom,
    string? TenNhom,
    int? GiangVienID,
    int? PhongHocID,
    int? SiSoDuKien)
        {
            cheDoNhom ??= "chon";

            // Khi tạo nhóm mới, chưa có NhomLopHocPhanID.
            // Xóa lỗi Model Binding do danh sách nhóm gửi giá trị rỗng.
            if (cheDoNhom == "tao")
            {
                ModelState.Remove(nameof(LichHoc.NhomLopHocPhanID));
                lichHoc.NhomLopHocPhanID = 0;
            }

            ViewData["MaNhom"] = MaNhom;
            ViewData["TenNhom"] = TenNhom;
            ViewData["SiSoDuKien"] = SiSoDuKien;
            ViewData["GiangVienID"] = GiangVienID;
            ViewData["PhongHocID"] = PhongHocID;
            ViewBag.CheDoNhom = cheDoNhom;

            NhomLopHocPhan? nhomMoi = null;
            List<string> xungDot = new();

            // Kiểm tra lớp học phần.
            if (!LopHocPhanID.HasValue ||
                !await _context.LopHocPhan.AnyAsync(l =>
                    l.LopHocPhanID == LopHocPhanID.Value &&
                    l.TrangThai))
            {
                ModelState.AddModelError(
                    "LopHocPhanID",
                    "Vui lòng chọn lớp học phần hợp lệ.");
            }

            if (cheDoNhom == "tao")
            {
                if (string.IsNullOrWhiteSpace(MaNhom))
                    ModelState.AddModelError(
                        "MaNhom", "Vui lòng nhập mã nhóm.");

                if (string.IsNullOrWhiteSpace(TenNhom))
                    ModelState.AddModelError(
                        "TenNhom", "Vui lòng nhập tên nhóm.");

                bool giangVienHopLe = GiangVienID.HasValue &&
                    await _context.GiangVien.AnyAsync(gv =>
                        gv.GiangVienID == GiangVienID.Value &&
                        gv.TaiKhoan != null &&
                        gv.TaiKhoan.TrangThai);

                if (!giangVienHopLe)
                    ModelState.AddModelError(
                        "GiangVienID",
                        "Vui lòng chọn giảng viên hợp lệ.");

                bool phongHopLe = PhongHocID.HasValue &&
                    await _context.PhongHoc.AnyAsync(p =>
                        p.PhongHocID == PhongHocID.Value &&
                        p.TrangThai);

                if (!phongHopLe)
                    ModelState.AddModelError(
                        "PhongHocID",
                        "Vui lòng chọn phòng học hợp lệ.");

                if (!SiSoDuKien.HasValue || SiSoDuKien.Value <= 0)
                    ModelState.AddModelError(
                        "SiSoDuKien",
                        "Sĩ số dự kiến phải lớn hơn 0.");

                if (LopHocPhanID.HasValue &&
                    !string.IsNullOrWhiteSpace(MaNhom))
                {
                    bool maNhomTonTai = await _context.NhomLopHocPhan
                        .AnyAsync(n =>
                            n.LopHocPhanID == LopHocPhanID.Value &&
                            n.MaNhom == MaNhom.Trim());

                    if (maNhomTonTai)
                        ModelState.AddModelError(
                            "MaNhom",
                            "Mã nhóm này đã tồn tại trong lớp học phần.");
                }

                // Kiểm tra lịch bằng giảng viên và phòng được chọn.
                if (ModelState.IsValid)
                {
                    xungDot = await KiemTraLich(
                        lichHoc,
                        null,
                        GiangVienID,
                        PhongHocID);
                }

                // Chỉ tạo nhóm mới khi toàn bộ dữ liệu hợp lệ.
                if (ModelState.IsValid)
                {
                    nhomMoi = new NhomLopHocPhan
                    {
                        LopHocPhanID = LopHocPhanID!.Value,
                        MaNhom = MaNhom!.Trim(),
                        TenNhom = TenNhom!.Trim(),
                        GiangVienID = GiangVienID!.Value,
                        PhongHocID = PhongHocID!.Value,
                        SiSoDuKien = SiSoDuKien!.Value,
                        TrangThai = true
                    };

                    _context.NhomLopHocPhan.Add(nhomMoi);
                    await _context.SaveChangesAsync();

                    lichHoc.NhomLopHocPhanID =
                        nhomMoi.NhomLopHocPhanID;
                }
            }
            else
            {
                bool nhomHopLe = LopHocPhanID.HasValue &&
                    await _context.NhomLopHocPhan.AnyAsync(n =>
                        n.NhomLopHocPhanID == lichHoc.NhomLopHocPhanID &&
                        n.LopHocPhanID == LopHocPhanID.Value &&
                        n.TrangThai &&
                        n.LopHocPhan.TrangThai);

                if (!nhomHopLe)
                {
                    ModelState.AddModelError(
                        "NhomLopHocPhanID",
                        "Vui lòng chọn nhóm lớp học phần hợp lệ thuộc lớp đã chọn.");
                }
                else
                {
                    xungDot = await KiemTraLich(lichHoc);
                }
            }

            // Lưu lịch học nếu dữ liệu hợp lệ.
            if (ModelState.IsValid)
            {
                _context.LichHoc.Add(lichHoc);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Thêm lịch học thành công!";

                return RedirectToAction(nameof(Index));
            }

            // Nếu tạo nhóm mới nhưng lịch không hợp lệ,
            // xóa nhóm vừa tạo để tránh dữ liệu thừa.
            if (nhomMoi != null)
            {
                _context.NhomLopHocPhan.Remove(nhomMoi);
                await _context.SaveChangesAsync();

                lichHoc.NhomLopHocPhanID = 0;
            }

            int? gvGoiY =
                cheDoNhom == "tao" ? GiangVienID : null;

            int? phongGoiY =
                cheDoNhom == "tao" ? PhongHocID : null;

            if (cheDoNhom == "chon" &&
                lichHoc.NhomLopHocPhanID > 0)
            {
                var nhomChon = await _context.NhomLopHocPhan
                    .FirstOrDefaultAsync(n =>
                        n.NhomLopHocPhanID == lichHoc.NhomLopHocPhanID);

                gvGoiY = nhomChon?.GiangVienID;
                phongGoiY = nhomChon?.PhongHocID;
            }

            ViewBag.XungDot = xungDot;

            ViewBag.LichGoiY = await TimLichGoiY(
                lichHoc,
                gvGoiY,
                phongGoiY);

            await NapLaiDuLieuCreate(
                LopHocPhanID,
                cheDoNhom == "chon"
                    ? lichHoc.NhomLopHocPhanID
                    : null,
                cheDoNhom,
                GiangVienID,
                PhongHocID);

            return View(lichHoc);
        }


        // GET: LichHoc/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var lichHoc = await _context.LichHoc.FindAsync(id);

            if (lichHoc == null)
                return NotFound();

            var nhom = await _context.NhomLopHocPhan
                .FirstOrDefaultAsync(n =>
                    n.NhomLopHocPhanID == lichHoc.NhomLopHocPhanID);

            await NapDanhSach(
                nhom?.LopHocPhanID,
                lichHoc.NhomLopHocPhanID,
                true,
                nhom?.GiangVienID,
                nhom?.PhongHocID);

            return View(lichHoc);
        }

        // POST: LichHoc/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LichHoc lichHoc)
        {
            if (id != lichHoc.LichHocID)
                return NotFound();

            var xungDot = await KiemTraLich(lichHoc, id);

            if (ModelState.IsValid)
            {
                var lichCu = await _context.LichHoc.FindAsync(id);

                if (lichCu == null)
                    return NotFound();

                lichCu.NhomLopHocPhanID = lichHoc.NhomLopHocPhanID;
                lichCu.ThuTrongTuan = lichHoc.ThuTrongTuan;
                lichCu.TietBatDau = lichHoc.TietBatDau;
                lichCu.SoTiet = lichHoc.SoTiet;
                lichCu.NgayBatDau = lichHoc.NgayBatDau;
                lichCu.NgayKetThuc = lichHoc.NgayKetThuc;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật lịch học thành công!";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.XungDot = xungDot;

            var nhom = await _context.NhomLopHocPhan
                .FirstOrDefaultAsync(n =>
                    n.NhomLopHocPhanID == lichHoc.NhomLopHocPhanID);

            ViewBag.LichGoiY = await TimLichGoiY(
                lichHoc,
                nhom?.GiangVienID,
                nhom?.PhongHocID,
                id);

            await NapDanhSach(
                nhom?.LopHocPhanID,
                lichHoc.NhomLopHocPhanID,
                true,
                nhom?.GiangVienID,
                nhom?.PhongHocID);

            return View(lichHoc);
        }

        // POST: LichHoc/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var lichHoc = await _context.LichHoc.FindAsync(id);

            if (lichHoc == null)
                return NotFound();

            _context.LichHoc.Remove(lichHoc);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Xóa lịch học thành công!";

            return RedirectToAction(nameof(Index));
        }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTKB.Models
{
    [Table("LopHocPhan")]
    public class LopHocPhan
    {
        [Key]
        public int LopHocPhanID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã lớp học phần")]
        [StringLength(20)]
        [Display(Name = "Mã lớp học phần")]
        public string MaLopHocPhan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn học phần")]
        [Display(Name = "Học phần")]
        public int HocPhanID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn học kỳ")]
        [Display(Name = "Học kỳ")]
        public int HocKyID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn giảng viên")]
        [Display(Name = "Giảng viên")]
        public int GiangVienID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phòng học")]
        [Display(Name = "Phòng học")]
        public int PhongHocID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập sĩ số dự kiến")]
        [Range(1, int.MaxValue, ErrorMessage = "Sĩ số dự kiến phải lớn hơn 0")]
        [Display(Name = "Sĩ số dự kiến")]
        public int SiSoDuKien { get; set; }

        [Display(Name = "Trạng thái")]
        public bool TrangThai { get; set; } = true;

        // Các thuộc tính liên kết
        [ForeignKey("HocPhanID")]
        public virtual HocPhan? HocPhan { get; set; }

        [ForeignKey("HocKyID")]
        public virtual HocKy? HocKy { get; set; }

        [ForeignKey("GiangVienID")]
        public virtual GiangVien? GiangVien { get; set; }

        [ForeignKey("PhongHocID")]
        public virtual PhongHoc? PhongHoc { get; set; }

        // Danh sách nhóm lớp học phần
        public virtual ICollection<NhomLopHocPhan> NhomLopHocPhans { get; set; }
            = new List<NhomLopHocPhan>();
    }
}

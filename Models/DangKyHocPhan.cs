
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTKB.Models
{
    [Table("DangKyHocPhan")]
    public class DangKyHocPhan
    {
        [Key]
        public int DangKyHocPhanID { get; set; }

        [Required]
        public int SinhVienID { get; set; }

        [Required]
        public int NhomLopHocPhanID { get; set; }

        public DateTime NgayDangKy { get; set; }

        public bool TrangThai { get; set; }

        [ForeignKey("SinhVienID")]
        public virtual SinhVien? SinhVien { get; set; }

        [ForeignKey("NhomLopHocPhanID")]
        public virtual NhomLopHocPhan? NhomLopHocPhan { get; set; }
    }
}


using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTKB.Models
{
    public class NhomLopHocPhan
    {
        [Key]
        public int NhomLopHocPhanID { get; set; }

        [Required]
        public int LopHocPhanID { get; set; }

        [Required]
        [StringLength(30)]
        public string MaNhom { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string TenNhom { get; set; } = null!;

        [Required]
        public int GiangVienID { get; set; }

        [Required]
        public int PhongHocID { get; set; }

        [Required]
        public int SiSoDuKien { get; set; }

        public bool TrangThai { get; set; }

        [ForeignKey("LopHocPhanID")]
        [ValidateNever]
        public virtual LopHocPhan? LopHocPhan { get; set; }

        [ForeignKey("GiangVienID")]
        [ValidateNever]
        public virtual GiangVien? GiangVien { get; set; }

        [ForeignKey("PhongHocID")]
        [ValidateNever]
        public virtual PhongHoc? PhongHoc { get; set; }

        [ValidateNever]
        public virtual ICollection<LichHoc> LichHocs { get; set; }
            = new List<LichHoc>();
    }
}



using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTKB.Models
{
    public class LichHoc
    {
        [Key]
        public int LichHocID { get; set; }

        [Required]
        public int NhomLopHocPhanID { get; set; }

        [Required]
        public int ThuTrongTuan { get; set; }

        [Required]
        public int TietBatDau { get; set; }

        [Required]
        public int SoTiet { get; set; }

        [Required]
        public DateOnly NgayBatDau { get; set; }

        [Required]
        public DateOnly NgayKetThuc { get; set; }

        [ForeignKey("NhomLopHocPhanID")]
        [ValidateNever]
        public virtual NhomLopHocPhan? NhomLopHocPhan { get; set; }
    }
}

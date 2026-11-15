
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLTKB.Models
{
    [Table("HocKy")]
    public class HocKy
    {
        [Key]
        public int HocKyID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã học kỳ")]
        [StringLength(20)]
        public string MaHocKy { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên học kỳ")]
        [StringLength(50)]
        public string TenHocKy { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập năm học")]
        [StringLength(20)]
        public string NamHoc { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
        [DataType(DataType.Date)]
        public DateTime NgayBatDau { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc")]
        [DataType(DataType.Date)]
        public DateTime NgayKetThuc { get; set; }
    }
}


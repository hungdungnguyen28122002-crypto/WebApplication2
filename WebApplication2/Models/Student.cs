using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Student
    {
        [Key]
        [Display(Name = "Mã Sinh viên")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên sinh viên")]
        [StringLength(100)]
        [Display(Name = "Họ và Tên")]
        // Thêm = string.Empty; để khởi tạo giá trị mặc định, hết lỗi CS8618
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        // Thêm = string.Empty; tương tự cho Email
        public string Email { get; set; } = string.Empty;

        // --- LIÊN KẾT VỚI LỚP HỌC ---

        [Display(Name = "Lớp học")]
        public int? ClassId { get; set; }

        [ForeignKey("ClassId")]
        public virtual Class? Class { get; set; }
    }
}
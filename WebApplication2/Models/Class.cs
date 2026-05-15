using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Class
    {
        [Key]
        [Display(Name = "Mã lớp học")]
        public int ClassId { get; set; }

        [Required(ErrorMessage = "Tên lớp học không được để trống")]
        [Display(Name = "Tên lớp học")]
        public string ClassName { get; set; } = string.Empty;

        // Khóa ngoại liên kết tới bảng Teacher
        [Display(Name = "Giáo viên chủ nhiệm")]
        public int? TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        public virtual Teacher? Teacher { get; set; }

        // Quan hệ 1-N với bảng Student (Một lớp có nhiều học sinh)
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
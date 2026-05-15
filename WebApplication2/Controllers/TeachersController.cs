using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data; // Đảm bảo thư mục Data chứa file ApplicationDbContext.cs
using WebApplication2.Models;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication2.Controllers
{
    // Bỏ từ khóa 'partial' nếu không cần thiết để tránh xung đột
    public class TeachersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TeachersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Teachers
        public async Task<IActionResult> Index()
        {
            // Sử dụng _context.Teachers (số nhiều) khớp với DbSet trong ApplicationDbContext
            return View(await _context.Teachers.ToListAsync());
        }

        // GET: Teachers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(m => m.TeacherId == id);
            if (teacher == null)
            {
                return NotFound();
            }

            return View(teacher);
        }

        // Các phương thức Create, Edit, Delete tiếp theo...
    }
}
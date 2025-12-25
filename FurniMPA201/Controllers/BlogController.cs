using FurniMPA201.Contexts;
using Microsoft.AspNetCore.Mvc;

namespace FurniMPA201.Controllers
{
    public class BlogController : Controller
    {
        private readonly AppDbContext _context;
        public BlogController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var blogs = _context.Blogs.ToList();
            return View(blogs);
        }
    }
}

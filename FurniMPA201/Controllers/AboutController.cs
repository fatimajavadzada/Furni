using FurniMPA201.Contexts;
using FurniMPA201.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurniMPA201.Controllers
{
    public class AboutController : Controller
    {
        private readonly AppDbContext _context;
        public AboutController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var employees = _context.Employees.ToList();
            var comments = _context.Comments.Include(x => x.Employee).ToList();

            AboutViewModel vm = new AboutViewModel()
            {
                Employees = employees,
                Comments = comments
            };

            return View(vm);
        }
    }
}

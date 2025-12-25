using FurniMPA201.Contexts;
using FurniMPA201.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FurniMPA201.Areas.Admin.Controllers;
[Area("Admin")]

public class BlogController(AppDbContext _context) : Controller
{
    public IActionResult Index()
    {
        var blogs = _context.Blogs.Include(x => x.Employee).ToList();
        return View(blogs);
    }

    [HttpGet]
    public IActionResult Create()
    {
        SendEmployeesWithViewBag();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Blog blog)
    {
        if (!ModelState.IsValid)
        {
            return View(blog);
        }

        var isExistEmployee = _context.Employees.Any(x => x.Id == blog.EmployeeId);

        if (!isExistEmployee)
        {
            SendEmployeesWithViewBag();
            ModelState.AddModelError("", "Employee is not found!");
            return View(blog);
        }

        _context.Blogs.Add(blog);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Update(int id)
    {
        SendEmployeesWithViewBag();

        var blog = _context.Blogs.Find(id);

        if (blog == null)
        {
            return NotFound();
        }

        return View(blog);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(Blog blog)
    {
        if (!ModelState.IsValid)
        {
            SendEmployeesWithViewBag();
            return View(blog);
        }

        var existBlog = _context.Blogs.Find(blog.Id);

        if (existBlog is null)
        {
            return NotFound();
        }

        var isExistEmployee = _context.Employees.Any(x => x.Id == blog.EmployeeId);

        if (!isExistEmployee)
        {
            SendEmployeesWithViewBag();
            ModelState.AddModelError("EmployeeId", "Employee is not found!");
            return View(blog);
        }

        existBlog.Title = blog.Title;
        existBlog.Text = blog.Text;
        existBlog.ImageName = blog.ImageName;
        existBlog.ImageUrl = blog.ImageUrl;
        existBlog.EmployeeId = blog.EmployeeId;


        _context.Blogs.Update(existBlog);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var blog = _context.Blogs.Find(id);

        if (blog is null)
        {
            return NotFound();
        }

        _context.Blogs.Remove(blog);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    private void SendEmployeesWithViewBag()
    {
        var employees = _context.Employees.ToList();
        ViewBag.Employees = employees;
    }
}

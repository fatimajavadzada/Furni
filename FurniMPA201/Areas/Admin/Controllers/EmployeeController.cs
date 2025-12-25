using FurniMPA201.Contexts;
using FurniMPA201.Models;
using Microsoft.AspNetCore.Mvc;

namespace FurniMPA201.Areas.Admin.Controllers;
[Area("Admin")]
public class EmployeeController(AppDbContext _context) : Controller
{
    public IActionResult Index()
    {
        var employees = _context.Employees.ToList();
        return View(employees);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Employee employee)
    {
        if (!ModelState.IsValid) return View(employee);

        employee.CreatedDate = DateTime.UtcNow.AddHours(4);
        employee.IsDeleted = false;

        _context.Employees.Add(employee);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Update(int id)
    {
        var employee = _context.Employees.Find(id);

        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(Employee employee)
    {
        if (!ModelState.IsValid)
        {
            return View(employee);
        }

        var existEmployee = _context.Employees.Find(employee.Id);

        if (existEmployee is null)
        {
            return NotFound();
        }

        existEmployee.FirstName = employee.FirstName;
        existEmployee.LastName = employee.LastName;
        existEmployee.Position = employee.Position;
        existEmployee.Description = employee.Description;
        existEmployee.ImageName = employee.ImageName;
        existEmployee.ImageUrl = employee.ImageUrl;


        _context.Employees.Update(existEmployee);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        var employee = _context.Employees.Find(id);

        if (employee is null)
        {
            return NotFound();
        }

        _context.Employees.Remove(employee);
        _context.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}

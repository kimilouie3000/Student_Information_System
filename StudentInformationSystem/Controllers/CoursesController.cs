using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

public class CoursesController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var applicationDbContext = context.Courses.Include(c => c.Department).AsNoTracking();
        return View(await applicationDbContext.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var course = await context.Courses
            .Include(c => c.Department)
            .Include(c => c.Students)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CourseId == id);
        return course is null ? NotFound() : View(course);
    }

    public IActionResult Create()
    {
        PopulateDepartmentsDropDownList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CourseId,Code,Name,Credits,DepartmentId")] Course course)
    {
        if (!ModelState.IsValid)
        {
            PopulateDepartmentsDropDownList(course.DepartmentId);
            return View(course);
        }

        context.Add(course);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var course = await context.Courses.FindAsync(id);
        if (course is null) return NotFound();
        PopulateDepartmentsDropDownList(course.DepartmentId);
        return View(course);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CourseId,Code,Name,Credits,DepartmentId")] Course course)
    {
        if (id != course.CourseId) return NotFound();

        if (!ModelState.IsValid)
        {
            PopulateDepartmentsDropDownList(course.DepartmentId);
            return View(course);
        }

        context.Update(course);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var course = await context.Courses
            .Include(c => c.Department)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CourseId == id);
        return course is null ? NotFound() : View(course);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var course = await context.Courses.FindAsync(id);
        if (course is not null)
        {
            context.Courses.Remove(course);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateDepartmentsDropDownList(object? selectedDepartment = null)
    {
        var departments = context.Departments.AsNoTracking().OrderBy(d => d.Name).ToList();
        ViewData["DepartmentId"] = new SelectList(departments, "DepartmentId", "Name", selectedDepartment);
    }
}

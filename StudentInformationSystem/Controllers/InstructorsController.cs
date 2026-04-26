using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

public class InstructorsController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        return View(await context.Instructors.Include(i => i.Department).AsNoTracking().ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var instructor = await context.Instructors
            .Include(i => i.Department)
            .Include(i => i.Subjects)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.InstructorId == id);
        return instructor is null ? NotFound() : View(instructor);
    }

    public IActionResult Create()
    {
        PopulateDepartmentsDropDownList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("InstructorId,FullName,Email,DepartmentId")] Instructor instructor)
    {
        if (!ModelState.IsValid)
        {
            PopulateDepartmentsDropDownList(instructor.DepartmentId);
            return View(instructor);
        }

        context.Add(instructor);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var instructor = await context.Instructors.FindAsync(id);
        if (instructor is null) return NotFound();
        PopulateDepartmentsDropDownList(instructor.DepartmentId);
        return View(instructor);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("InstructorId,FullName,Email,DepartmentId")] Instructor instructor)
    {
        if (id != instructor.InstructorId) return NotFound();

        if (!ModelState.IsValid)
        {
            PopulateDepartmentsDropDownList(instructor.DepartmentId);
            return View(instructor);
        }

        context.Update(instructor);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var instructor = await context.Instructors
            .Include(i => i.Department)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.InstructorId == id);
        return instructor is null ? NotFound() : View(instructor);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var instructor = await context.Instructors.FindAsync(id);
        if (instructor is not null)
        {
            context.Instructors.Remove(instructor);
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

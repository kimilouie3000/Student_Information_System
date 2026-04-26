using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

public class StudentsController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var students = context.Students.Include(s => s.Course).AsNoTracking();
        return View(await students.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var student = await context.Students
            .Include(s => s.Course)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Subject)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.StudentId == id);
        return student is null ? NotFound() : View(student);
    }

    public IActionResult Create()
    {
        PopulateCoursesDropDownList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("StudentId,FullName,Email,DateOfBirth,CourseId")] Student student)
    {
        if (!ModelState.IsValid)
        {
            PopulateCoursesDropDownList(student.CourseId);
            return View(student);
        }

        context.Add(student);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var student = await context.Students.FindAsync(id);
        if (student is null) return NotFound();
        PopulateCoursesDropDownList(student.CourseId);
        return View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("StudentId,FullName,Email,DateOfBirth,CourseId")] Student student)
    {
        if (id != student.StudentId) return NotFound();

        if (!ModelState.IsValid)
        {
            PopulateCoursesDropDownList(student.CourseId);
            return View(student);
        }

        context.Update(student);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var student = await context.Students
            .Include(s => s.Course)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.StudentId == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var student = await context.Students.FindAsync(id);
        if (student is not null)
        {
            context.Students.Remove(student);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateCoursesDropDownList(object? selectedCourse = null)
    {
        var courses = context.Courses.AsNoTracking().OrderBy(c => c.Name).ToList();
        ViewData["CourseId"] = new SelectList(courses, "CourseId", "Name", selectedCourse);
    }
}

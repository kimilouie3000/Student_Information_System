using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

public class SubjectsController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var subjects = context.Subjects.Include(s => s.Instructor).AsNoTracking();
        return View(await subjects.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var subject = await context.Subjects
            .Include(s => s.Instructor)
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Student)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.SubjectId == id);
        return subject is null ? NotFound() : View(subject);
    }

    public IActionResult Create()
    {
        PopulateInstructorsDropDownList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("SubjectId,Code,Name,CreditHours,InstructorId")] Subject subject)
    {
        if (!ModelState.IsValid)
        {
            PopulateInstructorsDropDownList(subject.InstructorId);
            return View(subject);
        }

        context.Add(subject);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var subject = await context.Subjects.FindAsync(id);
        if (subject is null) return NotFound();
        PopulateInstructorsDropDownList(subject.InstructorId);
        return View(subject);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("SubjectId,Code,Name,CreditHours,InstructorId")] Subject subject)
    {
        if (id != subject.SubjectId) return NotFound();

        if (!ModelState.IsValid)
        {
            PopulateInstructorsDropDownList(subject.InstructorId);
            return View(subject);
        }

        context.Update(subject);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var subject = await context.Subjects
            .Include(s => s.Instructor)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.SubjectId == id);
        return subject is null ? NotFound() : View(subject);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var subject = await context.Subjects.FindAsync(id);
        if (subject is not null)
        {
            context.Subjects.Remove(subject);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateInstructorsDropDownList(object? selectedInstructor = null)
    {
        var instructors = context.Instructors.AsNoTracking().OrderBy(i => i.FullName).ToList();
        ViewData["InstructorId"] = new SelectList(instructors, "InstructorId", "FullName", selectedInstructor);
    }
}

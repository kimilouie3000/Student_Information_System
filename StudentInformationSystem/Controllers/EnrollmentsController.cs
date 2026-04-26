using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentInformationSystem.Data;
using StudentInformationSystem.Models;

namespace StudentInformationSystem.Controllers;

public class EnrollmentsController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var enrollments = context.Enrollments
            .Include(e => e.Student)
            .ThenInclude(s => s!.Course)
            .Include(e => e.Subject)
            .AsNoTracking();
        return View(await enrollments.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();

        var enrollment = await context.Enrollments
            .Include(e => e.Student)
                .ThenInclude(s => s!.Course)
            .Include(e => e.Subject)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.EnrollmentId == id);
        return enrollment is null ? NotFound() : View(enrollment);
    }

    public IActionResult Create()
    {
        PopulateDropDowns();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EnrollmentId,StudentId,SubjectId,EnrollmentDate,Grade")] Enrollment enrollment)
    {
        if (!ModelState.IsValid)
        {
            PopulateDropDowns(enrollment.StudentId, enrollment.SubjectId);
            return View(enrollment);
        }

        context.Add(enrollment);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();

        var enrollment = await context.Enrollments.FindAsync(id);
        if (enrollment is null) return NotFound();
        PopulateDropDowns(enrollment.StudentId, enrollment.SubjectId);
        return View(enrollment);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("EnrollmentId,StudentId,SubjectId,EnrollmentDate,Grade")] Enrollment enrollment)
    {
        if (id != enrollment.EnrollmentId) return NotFound();

        if (!ModelState.IsValid)
        {
            PopulateDropDowns(enrollment.StudentId, enrollment.SubjectId);
            return View(enrollment);
        }

        context.Update(enrollment);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();

        var enrollment = await context.Enrollments
            .Include(e => e.Student)
            .Include(e => e.Subject)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.EnrollmentId == id);
        return enrollment is null ? NotFound() : View(enrollment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var enrollment = await context.Enrollments.FindAsync(id);
        if (enrollment is not null)
        {
            context.Enrollments.Remove(enrollment);
            await context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private void PopulateDropDowns(object? studentId = null, object? subjectId = null)
    {
        ViewData["StudentId"] = new SelectList(context.Students.AsNoTracking().OrderBy(s => s.FullName), "StudentId", "FullName", studentId);
        ViewData["SubjectId"] = new SelectList(context.Subjects.AsNoTracking().OrderBy(s => s.Name), "SubjectId", "Name", subjectId);
    }
}

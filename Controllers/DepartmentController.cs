using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public DepartmentsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index() =>
            View(await _context.Departments.Include(d => d.Courses).ToListAsync());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department department)
        {
            if (!ModelState.IsValid) return View(department);
            _context.Add(department);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var dept = await _context.Departments.FindAsync(id);
            return dept == null ? NotFound() : View(dept);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Department department)
        {
            if (id != department.Id) return NotFound();
            if (!ModelState.IsValid) return View(department);
            _context.Update(department);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var dept = await _context.Departments.Include(d => d.Courses).FirstOrDefaultAsync(d => d.Id == id);
            return dept == null ? NotFound() : View(dept);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]

    public async Task<IActionResult> DeleteConfirmed(int id)
    {
    var department = await _context.Departments
        .Include(d => d.Courses)
        .FirstOrDefaultAsync(d => d.Id == id);

    if (department == null) return NotFound();

    if (department.Courses.Any())
    {
        ModelState.AddModelError(string.Empty,
            "Cannot delete this department because it still has assigned courses.");
        return View("Delete", department);
    }

    _context.Departments.Remove(department);
    await _context.SaveChangesAsync();
    return RedirectToAction(nameof(Index));
    }
    }
}
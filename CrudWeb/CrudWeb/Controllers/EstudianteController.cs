using CrudWeb.Data;
using CrudWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudWeb.Controllers
{
    public class EstudianteController : Controller
    {
        private readonly AppDbContext _db;

        public EstudianteController(AppDbContext db)
        {
            _db = db;
        }

        // GET: Estudiante
        public async Task<IActionResult> Index()
        {
            var estudiante = await _db.Personas
                .Where(p => p is Estudiante)
                .AsNoTracking()
                .ToListAsync();

            return View(estudiante);
        }

        // GET: Estudiante/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var estudiante = await _db.Personas
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id && m is Estudiante);

            if (estudiante == null) return NotFound();

            return View(estudiante);
        }

        // GET: Estudiante/Create
        public IActionResult Create() => View();

        // POST: Estudiante/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Nombre,Edad,Matricula")] Estudiante student)
        {
            if (!ModelState.IsValid) return View(student);

            _db.Add(student);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Estudiante/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var student = await _db.Personas
                .FirstOrDefaultAsync(p => p.Id == id && p is Estudiante);

            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Estudiante/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Nombre,Edad,Matricula")] Estudiante student)
        {
            if (id != student.Id) return NotFound();

            var exists = await _db.Personas
                .AnyAsync(p => p.Id == id && p is Estudiante);

            if (!exists) return NotFound();

            if (!ModelState.IsValid) return View(student);

            try
            {
                _db.Update(student);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Personas.AnyAsync(e => e.Id == student.Id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Estudiante/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _db.Personas
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id && m is Estudiante);

            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Estudiante/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _db.Personas
                .FirstOrDefaultAsync(p => p.Id == id && p is Estudiante);

            if (student == null) return NotFound();

            _db.Personas.Remove(student);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
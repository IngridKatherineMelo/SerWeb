using CrudWeb.Data;
using CrudWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudWeb.Controllers
{
    public class PersonaController : Controller
    {
        private readonly AppDbContext _db;

        public PersonaController(AppDbContext db)
        {
            _db = db;
        }

        // GET: Persona
        public async Task<IActionResult> Index()
        {
            var persona = await _db.Personas
                .Where(p => !(p is Estudiante))
                .AsNoTracking()
                .ToListAsync();

            return View(persona);
        }

        // GET: Persona/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var persona = await _db.Personas
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id && !(m is Estudiante));

            if (persona == null) return NotFound();

            return View(persona);
        }

        // GET: Persona/Create
        public IActionResult Create() => View();

        // POST: Persona/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Edad")] Persona person)
        {
            if (!ModelState.IsValid) return View(person);

            _db.Add(person);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Persona/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var person = await _db.Personas
                .FirstOrDefaultAsync(p => p.Id == id && !(p is Estudiante));

            if (person == null) return NotFound();

            return View(person);
        }

        // POST: Persona/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Edad")] Persona person)
        {
            if (id != person.Id) return NotFound();

            if (!ModelState.IsValid) return View(person);

            try
            {
                _db.Update(person);
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _db.Personas.AnyAsync(e => e.Id == person.Id))
                    return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Persona/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var person = await _db.Personas
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id && !(m is Estudiante));

            if (person == null) return NotFound();

            return View(person);
        }

        // POST: Persona/Delete/5
        [HttpPost, ActionName("Delete")] // ESTO ARREGLA LA CONEXIÓN CON LA VISTA
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var person = await _db.Personas.FindAsync(id);

            if (person != null)
            {
                // ELIMINAR CUENTA BANCARIA ASOCIADA PRIMERO (Para evitar error de SQL)
                var cuenta = await _db.CuentasBancarias.FirstOrDefaultAsync(c => c.PersonaId == id);
                if (cuenta != null)
                {
                    _db.CuentasBancarias.Remove(cuenta);
                }

                _db.Personas.Remove(person);
                await _db.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
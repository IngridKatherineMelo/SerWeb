using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrudWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using CrudWeb.Data;

namespace CrudWeb.Controllers
{
    public class CuentaController : Controller
    {
        private readonly AppDbContext _db;

        public CuentaController(AppDbContext db)
        {
            _db = db;
        }

        // 1. LISTADO GENERAL
        public async Task<IActionResult> Index()
        {
            var cuentas = await _db.CuentasBancarias.Include(c => c.Persona).ToListAsync();
            return View(cuentas);
        }

        // 2. CREAR CUENTA (GET)
        public IActionResult Create()
        {
            ViewBag.PersonaId = new SelectList(_db.Personas, "Id", "Nombre");
            return View();
        }

        // 3. CREAR CUENTA (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PersonaId,Saldo")] CuentaBancaria cuenta)
        {
            _db.Add(cuenta);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 4. TRANSACCIÓN / CAJERO (GET)
        public async Task<IActionResult> Transaccion(int? id)
        {
            if (id == null) return NotFound();
            var cuenta = await _db.CuentasBancarias.Include(c => c.Persona).FirstOrDefaultAsync(m => m.Id == id);
            return View(cuenta);
        }

        // 5. TRANSACCIÓN / CAJERO (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Transaccion(int id, decimal monto, string tipo)
        {
            var cuenta = await _db.CuentasBancarias.FindAsync(id);
            if (cuenta == null) return NotFound();

            if (tipo == "Deposito") cuenta.Saldo += monto;
            else if (tipo == "Retiro" && cuenta.Saldo >= monto) cuenta.Saldo -= monto;

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // 6. ELIMINAR CUENTA
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cuenta = await _db.CuentasBancarias.FindAsync(id);
            if (cuenta != null)
            {
                _db.CuentasBancarias.Remove(cuenta);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class HabitacionesAdminController : Controller
{
    private readonly HotelContext _context;

    public HabitacionesAdminController(HotelContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Habitaciones.OrderBy(h => h.CodigoDeHabitacion).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var habitacion = await _context.Habitaciones.FirstOrDefaultAsync(h => h.Id == id);

        if (habitacion is null)
        {
            return NotFound();
        }

        return View(habitacion);
    }

    public IActionResult Create()
    {
        return View(new Habitacione
        {
            FechaDeRegistro = DateTime.Now,
            Estado = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Habitacione habitacion)
    {
        var totalHabitaciones = await _context.Habitaciones.CountAsync();

        habitacion.CodigoDeHabitacion = $"HAB-{(totalHabitaciones + 1):D3}";
        habitacion.FechaDeRegistro = DateTime.Now;
        habitacion.FechaDeModificacion = null;

        ModelState.Remove("CodigoDeHabitacion");
        ModelState.Remove("FechaDeRegistro");
        ModelState.Remove("FechaDeModificacion");

        if (!ModelState.IsValid)
        {
            return View(habitacion);
        }

        _context.Habitaciones.Add(habitacion);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Habitación registrada correctamente.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var habitacion = await _context.Habitaciones.FindAsync(id);

        if (habitacion is null)
        {
            return NotFound();
        }

        return View(habitacion);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Habitacione habitacion)
    {
        if (id != habitacion.Id)
        {
            return NotFound();
        }

        ModelState.Remove("CodigoDeHabitacion");
        ModelState.Remove("FechaDeRegistro");
        ModelState.Remove("FechaDeModificacion");

        if (!ModelState.IsValid)
        {
            return View(habitacion);
        }

        var habitacionDb = await _context.Habitaciones.FindAsync(id);

        if (habitacionDb is null)
        {
            return NotFound();
        }

        habitacionDb.CantidadDeHuespedesPermitidos = habitacion.CantidadDeHuespedesPermitidos;
        habitacionDb.CantidadDeCamas = habitacion.CantidadDeCamas;
        habitacionDb.CantidadDeBanos = habitacion.CantidadDeBanos;
        habitacionDb.Ubicacion = habitacion.Ubicacion;
        habitacionDb.EncargadoDeLimpieza = habitacion.EncargadoDeLimpieza;
        habitacionDb.TipoDeHabitacion = habitacion.TipoDeHabitacion;
        habitacionDb.CostoDeLimpieza = habitacion.CostoDeLimpieza;
        habitacionDb.CostoDeReserva = habitacion.CostoDeReserva;
        habitacionDb.Estado = habitacion.Estado;
        habitacionDb.FechaDeModificacion = DateTime.Now;

        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Habitación actualizada correctamente.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var habitacion = await _context.Habitaciones.FirstOrDefaultAsync(h => h.Id == id);

        if (habitacion is null)
        {
            return NotFound();
        }

        return View(habitacion);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var habitacion = await _context.Habitaciones.FindAsync(id);

        if (habitacion is not null)
        {
            _context.Habitaciones.Remove(habitacion);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Habitación eliminada correctamente.";
        }

        return RedirectToAction(nameof(Index));
    }
}
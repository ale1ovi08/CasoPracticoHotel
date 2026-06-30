using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers;

public class ReservacionesController : Controller
{
    private readonly HotelContext _context;

    public ReservacionesController(HotelContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Create(int id)
    {
        var habitacion = await _context.Habitaciones
            .FirstOrDefaultAsync(h => h.Id == id && h.Estado == true);

        if (habitacion is null)
        {
            return NotFound();
        }

        var vm = new ReservacionFormViewModel
        {
            Habitacion = habitacion,
            Reservacion = new Reservacione
            {
                IdHabitacion = habitacion.Id,
                FechaInicioReserva = DateTime.Today,
                FechaFinReserva = DateTime.Today.AddDays(1),
                FechaNacimiento = DateTime.Today.AddYears(-18)
            }
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReservacionFormViewModel vm)
    {
        var habitacion = await _context.Habitaciones
            .FirstOrDefaultAsync(h => h.Id == vm.Reservacion.IdHabitacion && h.Estado == true);

        if (habitacion is null)
        {
            return NotFound();
        }

        int noches = (vm.Reservacion.FechaFinReserva.Date - vm.Reservacion.FechaInicioReserva.Date).Days;

        if (noches <= 0)
        {
            ModelState.AddModelError("Reservacion.FechaFinReserva", "La fecha de salida debe ser posterior a la fecha de ingreso.");
        }

        if (noches < 1)
        {
            noches = 1;
        }

        vm.Reservacion.MontoTotal =
            (habitacion.CostoDeReserva * noches) +
            habitacion.CostoDeLimpieza;

        vm.Reservacion.FechaDeRegistro = DateTime.Now;

        ModelState.Remove("Habitacion");
        ModelState.Remove("Reservacion.MontoTotal");
        ModelState.Remove("Reservacion.FechaDeRegistro");

        if (!ModelState.IsValid)
        {
            vm.Habitacion = habitacion;
            return View(vm);
        }

        _context.Reservaciones.Add(vm.Reservacion);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Reservación realizada correctamente.";

        return RedirectToAction(nameof(Confirmacion), new { id = vm.Reservacion.Id });
    }

    public async Task<IActionResult> Confirmacion(int id)
    {
        var reservacion = await _context.Reservaciones
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservacion is null)
        {
            return NotFound();
        }

        ViewBag.Habitacion = await _context.Habitaciones
            .FirstOrDefaultAsync(h => h.Id == reservacion.IdHabitacion);

        return View(reservacion);
    }
    public IActionResult Buscar()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Buscar(int id)
    {
        return RedirectToAction(nameof(Resultado), new { id });
    }

    public async Task<IActionResult> Resultado(int id)
    {
        var reservacion = await _context.Reservaciones
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservacion is null)
        {
            TempData["Error"] = "No se encontró una reservación con ese número.";
            return RedirectToAction(nameof(Buscar));
        }

        ViewBag.Habitacion = await _context.Habitaciones
            .FirstOrDefaultAsync(h => h.Id == reservacion.IdHabitacion);

        return View(reservacion);
    }
}

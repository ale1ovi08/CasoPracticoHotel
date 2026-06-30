using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers;

public class ReservacionesAdminController : Controller
{
    private readonly HotelContext _context;

    public ReservacionesAdminController(HotelContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var reservaciones = await (
            from r in _context.Reservaciones
            join h in _context.Habitaciones
                on r.IdHabitacion equals h.Id
            orderby r.FechaDeRegistro descending
            select new ReservacionAdminListViewModel
            {
                Id = r.Id,
                Cliente = r.NombreDeLaPersona,
                NombreHabitacion = h.NombreDeHabitacion,
                FechaInicioReserva = r.FechaInicioReserva,
                FechaFinReserva = r.FechaFinReserva,
                MontoTotal = r.MontoTotal
            }).ToListAsync();

        return View(reservaciones);
    }

    public async Task<IActionResult> Details(int id)
    {
        var reservacion = await _context.Reservaciones
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservacion == null)
        {
            return NotFound();
        }

        return View(reservacion);
    }
}
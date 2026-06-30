using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers;

public class HabitacionesController : Controller
{
    private readonly HotelContext _context;

    public HabitacionesController(HotelContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var habitaciones = await _context.Habitaciones
            .Where(h => h.Estado == true)
            .OrderBy(h => h.CostoDeReserva)
            .ToListAsync();

        return View(habitaciones);
    }
}
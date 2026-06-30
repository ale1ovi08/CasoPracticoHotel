namespace WebApplication1.ViewModels;

public class ReservacionAdminListViewModel
{
    public int Id { get; set; }
    public string Cliente { get; set; } = null!;
    public string NombreHabitacion { get; set; } = null!;
    public DateTime FechaInicioReserva { get; set; }
    public DateTime FechaFinReserva { get; set; }
    public decimal MontoTotal { get; set; }
}
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using WebApplication1.Models;

namespace WebApplication1.ViewModels;

public class ReservacionFormViewModel
{
    public Reservacione Reservacion { get; set; } = new();

    [ValidateNever]
    public Habitacione Habitacion { get; set; } = new();
}
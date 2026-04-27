using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SimulacroCS.Data;

namespace SimulacroCS.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalPropietarios = await _context.Propietarios.CountAsync();
        ViewBag.TotalMascotas = await _context.Mascotas.CountAsync();
        ViewBag.TotalVeterinarios = await _context.Veterinarios.CountAsync();
        ViewBag.TotalCitas = await _context.Citas.CountAsync();

        ViewBag.CitasHoy = await _context.Citas
            .Where(c => c.Fecha.Date == DateTime.Now.Date)
            .CountAsync();

        return View();
    }
}
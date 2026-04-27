using Microsoft.AspNetCore.Mvc;
using SimulacroCS.Interfaces;

namespace SimulacroCS.Controllers;

public class HistorialController : Controller
{
    private readonly IHistorialServices _service;

    public HistorialController(IHistorialServices service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var mascotas = await _service.GetMascotas();
        return View(mascotas);
    }
    
    public async Task<IActionResult> Mascota(int id)
    {
        var mascota = await _service.GetHistorialByMascota(id);
        return View(mascota);
    }
    
    public async Task<IActionResult> PorMascota(int id)
    {
        var historial = await _service.GetHistorialByMascota(id);
        return View("Mascota", historial);
    }
}
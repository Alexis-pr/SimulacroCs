using Microsoft.AspNetCore.Mvc;
using SimulacroCS.Interfaces;

namespace SimulacroCS.Controllers;

public class ReporteController : Controller
{
    private readonly IReporteServices _service;

    public ReporteController(IReporteServices service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.VeterinarioTop = await _service.VeterinarioConMasCitas();
        ViewBag.MascotaTop = await _service.MascotaConMasCitas();
        ViewBag.Inasistencia = await _service.TasaInasistencia();

        return View();
    }
}
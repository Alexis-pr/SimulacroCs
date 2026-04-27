using Microsoft.AspNetCore.Mvc;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;

namespace SimulacroCS.Controllers;

public class VeterinarioController : Controller
{
    private readonly IVeterinarioServices _service;

    public VeterinarioController(IVeterinarioServices service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var vets = await _service.GetAll();
        return View(vets);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Crear(VeterinarioDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        try
        {
            await _service.Crear(dto);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(dto);
        }
    }
}
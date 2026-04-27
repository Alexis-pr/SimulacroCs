using Microsoft.AspNetCore.Mvc;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;

namespace SimulacroCS.Controllers;

public class PropietarioController : Controller
{
    private readonly IPropietarioServices _service;

    public PropietarioController(IPropietarioServices service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var propietarios = await _service.GetAll();
        return View(propietarios);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Crear(PropietarioDto dto)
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
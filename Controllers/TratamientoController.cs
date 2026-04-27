using Microsoft.AspNetCore.Mvc;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;

namespace SimulacroCS.Controllers;

public class TratamientoController : Controller
{
    private readonly ITratamientoServices _service;

    public TratamientoController(ITratamientoServices service)
    {
        _service = service;
    }
    
    public async Task<IActionResult> Index()
    {
        var tratamientos = await _service.GetAll();
        return View(tratamientos);
    }
    
    [HttpGet]
    public IActionResult Crear(int citaId)
    {
        return View(new TratamientoDto { CitaId = citaId });
    }

    [HttpPost]
    public async Task<IActionResult> Crear(TratamientoDto dto)
    {
        try
        {
            await _service.Crear(dto);
            return RedirectToAction("Index", "Cita");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(dto);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;

namespace SimulacroCS.Controllers;

public class MascotaController : Controller
{
    private readonly IMascotaServices _mascotaService;
    private readonly IPropietarioServices _propietarioService;

    public MascotaController(
        IMascotaServices mascotaService,
        IPropietarioServices propietarioService)
    {
        _mascotaService = mascotaService;
        _propietarioService = propietarioService;
    }

    public async Task<IActionResult> Index()
    {
        var mascotas = await _mascotaService.GetAll();
        return View(mascotas);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        ViewBag.Propietarios = await _propietarioService.GetAll();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Crear(MascotaDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Propietarios = await _propietarioService.GetAll();
            return View(dto);
        }

        try
        {
            await _mascotaService.Crear(dto);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            ViewBag.Propietarios = await _propietarioService.GetAll();
            return View(dto);
        }
    }
}
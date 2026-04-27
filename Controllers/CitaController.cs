using Microsoft.AspNetCore.Mvc;
using SimulacroCS.DTOs;
using SimulacroCS.Interfaces;

namespace SimulacroCS.Controllers;

public class CitaController : Controller
{
    private readonly ICitaServices _service;
    private readonly IMascotaServices _mascotaService;
    private readonly IPropietarioServices _propietarioService;
    private readonly IVeterinarioServices _veterinarioService;

    public CitaController(
        ICitaServices service,
        IMascotaServices mascotaService,
        IPropietarioServices propietarioService,
        IVeterinarioServices veterinarioService)
    {
        _service = service;
        _mascotaService = mascotaService;
        _propietarioService = propietarioService;
        _veterinarioService = veterinarioService;
    }

    public async Task<IActionResult> Index()
    {
        var citas = await _service.GetAll();
        return View(citas);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        ViewBag.Mascotas = await _mascotaService.GetAll();
        ViewBag.Propietarios = await _propietarioService.GetAll();
        ViewBag.Veterinarios = await _veterinarioService.GetAll();

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CitaDto dto)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Mascotas = await _mascotaService.GetAll();
            ViewBag.Propietarios = await _propietarioService.GetAll();
            ViewBag.Veterinarios = await _veterinarioService.GetAll();
            return View(dto);
        }

        try
        {
            await _service.Crear(dto);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;

            ViewBag.Mascotas = await _mascotaService.GetAll();
            ViewBag.Propietarios = await _propietarioService.GetAll();
            ViewBag.Veterinarios = await _veterinarioService.GetAll();

            return View(dto);
        }
    }

    public async Task<IActionResult> CambiarEstado(int id, string estado)
    {
        await _service.CambiarEstado(id, estado);
        return RedirectToAction("Index");
    }
}
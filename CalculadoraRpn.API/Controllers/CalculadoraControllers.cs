using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRpn.API.Controllers;

[ApiController]
[Route("api/calculadora")]
public class CalculadoraController : ControllerBase
{
    private readonly IOperacionService _operacionService;

    public CalculadoraController(IOperacionService operacionService)
    {
        _operacionService = operacionService;
    }

    
    [HttpPost("evaluar")]
    public async Task<IActionResult> Create([FromBody] EvaluarDto dto)
    {
        var respuesta = await _operacionService.CreateAsync(dto);
        return StatusCode(respuesta.Status, respuesta);
    }

  
    [HttpGet("operaciones")]
    public async Task<IActionResult> GetAll()
    {
        var respuesta = await _operacionService.GetAllAsync();
        return StatusCode(respuesta.Status, respuesta);
    }

  
    [HttpGet("operaciones/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var respuesta = await _operacionService.GetByIdAsync(id);
        return StatusCode(respuesta.Status, respuesta);
    }

    
    [HttpDelete("operaciones/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var respuesta = await _operacionService.DeleteAsync(id);
        return StatusCode(respuesta.Status, respuesta);
    }


    [HttpGet("operadores")]
    public IActionResult GetOperators()
    {
        var respuesta = _operacionService.GetOperators();
        return StatusCode(respuesta.Status, respuesta);
    }
}
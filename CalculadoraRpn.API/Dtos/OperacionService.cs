using CalculadoraRpn.API.Database;
using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Entities;
using CalculadoraRpn.API.Mappers;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraRpn.API.Services;

public class OperacionServiceDto : IOperacionService
{
    private readonly CalculadoraDbContext _context;
    private readonly IRpnService _rpnService;

    public OperacionServiceDto(CalculadoraDbContext context, IRpnService rpnService)
    {
        _context = context;
        _rpnService = rpnService;
    }

    public async Task<ResponseDto<OperacionDetalleDto>> CreateAsync(EvaluarDto dto)
    {

        var resultado = _rpnService.Evaluar(dto.Expresion);

      
        var operacion = new OperacionEntity
        {
            Expresion = dto.Expresion,
            Resultado = resultado,
            EsValida = true,
            MensajeError = null
        };

    
  
        _context.Operaciones.Add(operacion);
        await _context.SaveChangesAsync();

        var detalle = OperacionMapper.ToDetalleDto(operacion);

        
        if (!operacion.EsValida)
        {
            return new ResponseDto<OperacionDetalleDto>
            {
                Status = StatusCodes.Status400BadRequest,
                Message = operacion.MensajeError ?? "La expresión no es válida.",
                Data = detalle
            };
        }

        return new ResponseDto<OperacionDetalleDto>
        {
            Status = StatusCodes.Status200OK,
            Message = "Expresión evaluada correctamente.",
            Data = detalle
        };
    }

    public async Task<ResponseDto<List<OperacionDto>>> GetAllAsync()
    {
        var operaciones = await _context.Operaciones
            .OrderByDescending(o => o.FechaCreación)
            .ToListAsync();

        return new ResponseDto<List<OperacionDto>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Historial obtenido correctamente.",
            Data = operaciones.Select(OperacionMapper.ToDto).ToList()
        };
    }

    public async Task<ResponseDto<OperacionDetalleDto>> GetByIdAsync(Guid id)
    {
        var operacion = await _context.Operaciones
            .Include(o => o.Pasos)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (operacion == null)
        {
            return new ResponseDto<OperacionDetalleDto>
            {
                Status = StatusCodes.Status404NotFound,
                Message = "La operación no existe."
            };
        }

        return new ResponseDto<OperacionDetalleDto>
        {
            Status = StatusCodes.Status200OK,
            Message = "Operación obtenida correctamente.",
            Data = OperacionMapper.ToDetalleDto(operacion)
        };
    }

    public async Task<ResponseDto<bool>> DeleteAsync(Guid id)
    {
        var operacion = await _context.Operaciones.FindAsync(id);

        if (operacion == null)
        {
            return new ResponseDto<bool>
            {
                Status = StatusCodes.Status404NotFound,
                Message = "La operación no existe.",
                Data = false
            };
        }

        _context.Operaciones.Remove(operacion);
        await _context.SaveChangesAsync();

        return new ResponseDto<bool>
        {
            Status = StatusCodes.Status200OK,
            Message = "Operación eliminada correctamente.",
            Data = true
        };
    }

    public ResponseDto<List<OperadorDto>> GetOperators()
    {
        var operadores = _rpnService.ObtenerOperadores()
            .Select(OperacionMapper.ToOperadorDto)
            .ToList();

        return new ResponseDto<List<OperadorDto>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Operadores obtenidos correctamente.",
            Data = operadores
        };
    }
}
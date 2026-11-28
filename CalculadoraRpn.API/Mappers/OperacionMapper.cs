using CalculadoraRpn.API.Dtos;
using CalculadoraRpn.API.Entities;
using CalculadoraRpn.API.Operadores;
using CalculadoraRpn.API.Services;

namespace CalculadoraRpn.API.Mappers;

public static class OperacionMapper
{
    public static OperacionDto ToDto(OperacionEntity operacion)
    {
        return new OperacionDto
        {
            Id = operacion.Id,
            Expresion = operacion.Expresion,
            Resultado = operacion.Resultado,
            EsValida = operacion.EsValida,
            MensajeError = operacion.MensajeError,
            FechaCreación = operacion.FechaCreación
        };
    }

    public static OperacionDetalleDto ToDetalleDto(OperacionEntity operacion)
    {
        return new OperacionDetalleDto
        {
            Id = operacion.Id,
            Expresion = operacion.Expresion,
            Resultado = operacion.Resultado,
            EsValida = operacion.EsValida,
            MensajeError = operacion.MensajeError,
            FechaCreación = operacion.FechaCreación,
            Pasos = operacion.Pasos
                .OrderBy(p => p.Orden)
                .Select(ToPasoDto)
                .ToList()
        };
    }

    public static PasoDto ToPasoDto(PasoEntity paso)
    {
        return new PasoDto
        {
            Orden = paso.Orden,
            Token = paso.Token,
            EstadoPila = paso.EstadoPila
        };
    }

    public static OperadorDto ToOperadorDto(IOperador operador)
    {
        return new OperadorDto
        {
            Simbolo = operador.Símbolo,
            Nombre = operador.Nombre,
            Descripcion = operador.ObtenerDescripcion()
        };
    }
}
using CalculadoraRpn.API.Dtos;

namespace CalculadoraRpn.API.Services;

public interface IOperacionService
{
    Task<ResponseDto<OperacionDetalleDto>> CreateAsync(EvaluarDto dto);
    Task<ResponseDto<List<OperacionDto>>> GetAllAsync();
    Task<ResponseDto<OperacionDetalleDto>> GetByIdAsync(Guid id);
    Task<ResponseDto<bool>> DeleteAsync(Guid id);
    ResponseDto<List<OperadorDto>> GetOperators();
}
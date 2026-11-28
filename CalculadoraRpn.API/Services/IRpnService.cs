using CalculadoraRpn.API.Operadores;
namespace CalculadoraRpn.API.Services;

public interface IRpnService
{
     decimal Evaluar(string expresion);

        IEnumerable<IOperador> ObtenerOperadores();
}
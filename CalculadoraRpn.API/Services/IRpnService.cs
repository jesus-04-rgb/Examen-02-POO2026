namespace CalculadoraRpn.API.Services;
using CalculadoraRpn.API.Operadores;


public interface IRpnService
{
     decimal Evaluar(string expresion);

        IEnumerable<IOperador> ObtenerOperadores();
}
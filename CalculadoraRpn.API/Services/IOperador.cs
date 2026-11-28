namespace CalculadoraRpn.API.Operadores;

public interface IOperador
{
    string Símbolo { get; }
    string Nombre { get; }
    decimal Aplicar(decimal a, decimal b);
    string ObtenerDescripcion();
}

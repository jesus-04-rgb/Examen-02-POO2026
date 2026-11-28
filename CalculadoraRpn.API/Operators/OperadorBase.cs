using RpnApi.Operadores;

namespace CalculadoraRpn.API.Operadores;

public abstract class OperadorBase : IOperador
{
    protected OperadorBase(string símbolo, string nombre)
    {
        Símbolo = símbolo;
        Nombre = nombre;
    }

    public string Símbolo { get; }
    public string Nombre { get; }

    string IOperador.Símbolo => Símbolo;

    public abstract decimal Aplicar(decimal a, decimal b);

    public virtual string ObtenerDescripcion() =>
        $"{Nombre} ({Símbolo}): aplica la operación a dos operandos.";
}
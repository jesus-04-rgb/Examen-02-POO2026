namespace CalculadoraRpn.API.Operadores;


public class Suma : OperadorBase
{
    public Suma() : base("+", "Suma") { }
    public override decimal Aplicar(decimal a, decimal b) => a + b;
}

public class Resta : OperadorBase
{
    public Resta() : base("-", "Resta") { }
    public override decimal Aplicar(decimal a, decimal b) => a - b;
}

public class Multiplicacion : OperadorBase
{
    public Multiplicacion() : base("*", "Multiplicación") { }
    public override decimal Aplicar(decimal a, decimal b) => a * b;
}

public class Division : OperadorBase
{
    public Division() : base("/", "División") { }

    public override decimal Aplicar(decimal a, decimal b)
    {
        if (b == 0m)
            throw new DivideByZeroException("el divisor no puede ser 0.");
        return a / b;
    }

    public override string ObtenerDescripcion() =>
        "divide el primer operando entre el segundo; el divisor no puede ser cero.";
}

public class Potencia : OperadorBase
{
    public Potencia() : base("^", "Potencia") { }

    public override decimal Aplicar(decimal a, decimal b)
    {
        double r = Math.Pow((double)a, (double)b);
        if (double.IsNaN(r) || double.IsInfinity(r))
            throw new OverflowException("El resultado de la potencia no es evidente.");
        return (decimal)r; 
    }
}
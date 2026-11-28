using CalculadoraRpn.API.Operadores;
using CalculadoraRpn.API.Services;

namespace CalculadoraRpn.API.Services
{
    public class RpnService : IRpnService
    {
        private readonly IEnumerable<IOperador> _operadores;

        public RpnService(IEnumerable<IOperador> operadores)
        {
            _operadores = operadores;
        }

        public IEnumerable<IOperador> ObtenerOperadores()
        {
            return _operadores;
        }

        public decimal Evaluar(string expresion)
        {
            if (string.IsNullOrWhiteSpace(expresion))
                throw new Exception("Expresión vacía.");

            Stack<decimal> pila = new();

            string[] tokens = expresion.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            foreach (string token in tokens)
            {
                if (decimal.TryParse(token, out decimal numero))
                {
                    pila.Push(numero);
                    continue;
                }

                var operador = _operadores
                    .FirstOrDefault(o => o.Símbolo == token);

                if (operador == null)
                    throw new Exception($"Token desconocido: {token}");

                if (pila.Count < 2)
                    throw new Exception("Operandos insuficientes.");

                decimal b = pila.Pop();
                decimal a = pila.Pop();

                decimal resultado =
                    operador.Aplicar(a, b);

                pila.Push(resultado);
            }

            if (pila.Count != 1)
                throw new Exception("Valores sobrantes.");

            return pila.Pop();
        }
    }
}
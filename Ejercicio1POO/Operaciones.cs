using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1POO
{
    public class Operaciones
    {
        //Métodos
        public static void RealizarTransaccion()
        {
            var Cliente = new Cliente();

            Cliente.Nombre = "Gastón";
            Cliente.Vender(100);
            Console.WriteLine($"Cliente: {Cliente.Nombre} | Crédito: ${Cliente.Credito}");

            Cliente.Nombre = "Romina";
            Cliente.Vender(500);
            Console.WriteLine($"Cliente: {Cliente.Nombre} | Crédito: ${Cliente.Credito}");
        }
    }
}

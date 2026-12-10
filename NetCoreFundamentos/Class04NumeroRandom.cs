using System;
using System.Collections.Generic;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class04NumeroRandom
    {
        public static void GenerarNumerosRandom()
        {
            List<int> numerosGenerados = new List<int>(); // Creamos una lista para almacenar los números generados
            Random random = new();
            for (int i = 0; i < 10; i++)
            {
                int numeroRandom = random.Next(1, 101); // Genera un número aleatorio entre 1 y 100
                numerosGenerados.Add(numeroRandom);
                Console.WriteLine($"Número aleatorio generado: {numeroRandom}");
            }
            Console.WriteLine("Números generados: " + string.Join(", ", numerosGenerados));
            Console.WriteLine("Colección de números generada:");
            int suma = 0;
            int maximo = 0;
            int minimo = 101;
            foreach (int numero in numerosGenerados)
            {
                maximo = Math.Max(maximo, numero);
                minimo = Math.Min(minimo, numero);
                suma += numero;
                Console.WriteLine(numero);
            }
            Console.WriteLine("Suma de los números: " + suma);
            Console.WriteLine("Máximo: " + maximo);
            Console.WriteLine("Mínimo: " + minimo);
        }

    }
}


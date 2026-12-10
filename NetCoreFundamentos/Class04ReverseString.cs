using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace NetCoreFundamentos
{
    internal class Class04ReverseString
    {
        public static string ReverseString(string input)

        {

            Stopwatch krono = new Stopwatch();
            krono.Start();
            int longitud = input.Length;
            for (int i = 0; i < longitud; i++)

            {
               //recuperamos el último caracter 
               char letra = input[longitud - 1];
                //eliminamos el último caracter de la cadena
                input = input.Remove(longitud -1, 1);
                //añadimos el caracter en la posición i
                input = input.Insert(i, letra.ToString());
            }

            krono.Stop();
            Console.WriteLine($"Tiempo de ejecución: {krono.ElapsedMilliseconds} ms");
            return input;

        }
    }
}

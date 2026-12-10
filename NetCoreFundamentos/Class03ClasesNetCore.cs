using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.IO;
using System.Drawing;

namespace NetCoreFundamentos
{
    internal class Class03ClasesNetCore
    {
        public static void ExecClaseDateTime()
        {

            
            DateTime fecha = DateTime.Now;
            Console.WriteLine("Fecha actual: " + fecha);
            Console.WriteLine("Año: " + fecha.Year);
            Console.WriteLine("Mes: " + fecha.Month);
            Console.WriteLine("Día: " + fecha.Day);
            Console.WriteLine("Hora: " + fecha.Hour);
            Console.WriteLine("Minuto: " + fecha.Minute);
            Console.WriteLine("Segundo: " + fecha.Second);
            Console.WriteLine("Día de la semana: " + fecha.DayOfWeek);
       
            //METODOS DE LA CLASE DATE TIME
            fecha = fecha.AddDays(5); // suma 5 días a la fecha actual
            Console.WriteLine("Fecha actual + 5 días: " + fecha);
            Console.WriteLine("Fecha actual + 5 días: " + fecha.ToLongDateString());

            //METODOS STATIVOS DE LA CLASE DATE TIME
            //10/12/2026
            //TENEMOS UN METODO LLAMADO IsLeapYear QUE NOS DICE SI UN AÑO ES BISIESTO O NO
            //fecha.IsLeapYear(2035); usa el año actual del objeto o el 2035? pues depende.
            //dateTime.IsLeapYear(2035); usa el año que le pasamos como parámetro
            //SE LLAMA SIEMPRE DESDE LA CLASE, NO DESDE EL OBJETO

            Console.WriteLine("¿Es año bisiesto 20235?: " + DateTime.IsLeapYear(2035));

        }
       

        public static void ExcecClassChar()
        {
            //todos sus métodos son static, sirven para averiguar el tipo de caracter
            char letra = 'a';
            Console.WriteLine("La letra " + letra + "es un digito? " + char.IsDigit(letra));
            Console.WriteLine("La letra " + letra + "es una letra? " + char.IsDigit(letra));
            Console.WriteLine("La letra " + letra + "es un digito? " + char.IsDigit(letra));
  
        }

        public static void ExecClassString()
        {
            string texto = "Hola mundo";
            Console.WriteLine("El texto es: " + texto);
            Console.WriteLine("El texto tiene " + texto.Length + " caracteres");
            Console.WriteLine("El texto en mayúsculas es: " + texto.ToUpper());
            Console.WriteLine("El texto en minúsculas es: " + texto.ToLower());
            Console.WriteLine("El texto contiene la palabra 'mundo'? " + texto.Contains("mundo"));
            Console.WriteLine("El texto empieza con 'Hola'? " + texto.StartsWith("Hola"));
            Console.WriteLine("El texto termina con 'mundo'? " + texto.EndsWith("mundo"));
            Console.WriteLine("El índice de la palabra 'mundo' es: " + texto.IndexOf("mundo"));
            Console.WriteLine("El índice de la letra 'o' es: " + texto.IndexOf('o'));
            Console.WriteLine("El índice de la letra 'z' es: " + texto.IndexOf('z'));

        //Tenemos un concepto de POO llamada sobrecarga de métodos
        //Un método puede tener múltiples formas y depende de sus parámetros , es decir, podemos tener un método con el mismo nombre pero con diferentes parámetros
        //indexOf busca un caracter en un string y devuelve la posición de ese caracter, si no lo encuentra devuelve -1 
            int pos = texto.IndexOf('z');
          Console.WriteLine("La posición de la letra 'z' es: " + pos); // devuelve -1 porque no lo encuentra


        }

     
    }
}  
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace NetCoreFundamentos
{
    internal class Class02DiaSemana

    {

        public static string GetDiaSemana(int dia, int mes, int anyo)
        {
            // Enero -> mes 13 y Febrero -> mes 14, restando 1 al año
            if (mes == 1 )
            {
                mes = 13;
                anyo = anyo -1;
            }else if (mes == 2)
            {
                mes = 14;
                anyo = anyo - 1;
            }

            int op1 = ((mes + 1) * 3) / 5;   // paso 1
            int op2 = anyo / 4;              // paso 2
            int op3 = anyo / 100;            // paso 3
            int op4 = anyo / 400;            // paso 4
            int opt5= dia + (mes * 2) + anyo + op1 + op2 - op3 + op4 + 2;// paso 5
            int opt6 = opt5 / 7;         // paso 6
            int resultado = opt5 - (opt6 * 7); // paso 7 (equivale a suma % 7)
            string diaSemana = "";
            if (resultado == 0)
            {
                diaSemana = "SABADO";
            }
            else if (resultado == 1)
            {
                diaSemana = "DOMINGO";
            }
            else if (resultado == 2)
            {
                diaSemana = "LUNES";
            }
            else if (resultado == 3)
            {
                diaSemana = "MARTES";
            }
            else if (resultado == 4)
            {
                diaSemana = "MIERCOLES";
            }
            else if (resultado == 5)
            {
                diaSemana = "JUEVES";
            }
            else if (resultado == 6)
            {
                diaSemana = "VIERNES";
            }
            return diaSemana;
        
        }
    }
}



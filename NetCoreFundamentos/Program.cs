using LibreriasNetCore;
using NetCoreFundamentos;
using TextCopy;

Console.WriteLine("Inicio del programa");
Persona persona = new Persona();
persona.Nombre = "Adrian";
persona.Apellidos = "Gonzalez";
persona.Edad = 35;
persona.Genero = TipoGenero.Masculino;
persona.Nacionalidad = Paises.España;
persona.Genero = (TipoGenero)1; 

Console.WriteLine("Nombre : " + persona.Nombre);
Console.WriteLine("Apellidos : " + persona.Apellidos);
Console.WriteLine("Edad : " + persona.Edad);
Console.WriteLine("Genero : " + persona.Genero);

Console.WriteLine(persona.GetNombreCompleto());       
Console.WriteLine(persona.GetNombreCompleto(true));  




//Class04NumeroRandom.GenerarNumerosRandom();

//Console.WriteLine("Hello, Woooorld!");
//Console.WriteLine("Dime una cadena de texto: ");
//string text = ClipboardService.GetText(); 
//string resultado = Class04ReverseString.ReverseStringBuilder(text);
//Console.WriteLine(resultado);



//Class03ClasesNetCore.ExcecClassChar(); 
//Class03ClasesNetCore.ExecClaseDateTime();
//Class03ClasesNetCore.ExecClassString(); 

//TENEMOS TIPOS DE DATOS Y TODO SON CLASES
// UNA CLASE ESTA COMPUESTA PRO PROPIEDADES Y METODOS
//TENEMOS POO
//TIPOS DE DATO
//Console.WriteLine("Inicio del programa");
//Class01Prueba.MensajePrueba();
//Console.WriteLine("Dime tu nombre: "); 
//string nombre = Console.ReadLine();
//podemos llamar a nuestro método de la clase Class01Prueba y pasarle un parámetro 
//string respuesta = Class01Prueba.MensajeBienvenida(nombre);
//Console.WriteLine(respuesta);
//Console.WriteLine("Dime un número: ");
//int numero1 = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("Dime otro número: ");
//int numero2 = Convert.ToInt32(Console.ReadLine());
//int suma = Class01Prueba.SumarNumeros(numero1, numero2);
//Console.WriteLine("La suma de los números es: " + suma);


//int numero = 0;
//string texto = "Hola miércoles"; 

//las conversiones son obligatorias 
//numero = Convert.ToInt32(texto); // esto va a fallar porque no se puede convertir un texto a numero
//texto  = numero.ToString(); // esto si funciona porque se puede convertir un numero a texto
//float numeroDecimal = 4.5f;
//numero = (int)numeroDecimal;
//if(numero >= 0){
//  Console.WriteLine("El número es positivo");
//} else if(numero < 0){
//  Console.WriteLine("El número es negativo");
//}
//else
//{
//  Console.WriteLine("El número es cero");
//}
//for (int i = 1; i <= 10; i++)
//{
//  Console.WriteLine("Valor de i : " + i);
//}

//Class02DiaSemana.GetDiaSemana(25, 5, 1989);
//Console.WriteLine("Fin del programa");
//Console.WriteLine("Inicio de programa");
//Console.WriteLine("Introduzca día: ");
//int dia = int.Parse(Console.ReadLine());
//Console.WriteLine("Introduzca mes: ");
//int mes = int.Parse(Console.ReadLine());
//Console.WriteLine("Introduzca año: ");
//int anyo = int.Parse(Console.ReadLine());
//string diaSemana = Class02DiaSemana.GetDiaSemana(dia, mes, anyo);
//Console.WriteLine("El día de la semana es: " + diaSemana);


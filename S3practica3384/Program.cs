using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S3practica3384
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //solicitar e imprimir el nombre, edad y la estatura de un alumno ademas mostrar en que año nacio 

            //ENTRADA (declarar variables)

            string nombre;
            int edad;
            float estatura;
            int aniodenacimiento;

            //PROCESO (logica)

            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();
            Console.Beep(1000,500);

            Console.WriteLine("Ingrese su edad: ");
            edad = int.Parse(Console.ReadLine());
            Console.Beep(1000, 700);

            Console.WriteLine("Ingrese su estatura: ");
            estatura = float.Parse(Console.ReadLine());
            Console.Beep(1300, 1000);

            aniodenacimiento = 2025 - edad;

            //SALIDA (mostrar los resultados)

            Console.WriteLine("Bienvenido!!!!");
            Console.WriteLine(nombre + " tu edad es: " + edad);
            Console.WriteLine("Tu naciste el año " + aniodenacimiento);

        }
    }
}

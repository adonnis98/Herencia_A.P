using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Herencia.Clases;

namespace Herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Empleado empleado = new Empleado(1, "0952037554", "Adonis Lenin", "Pluas Contreras", 27, "canela", "Lider de Desarrollo", 1000);

            Console.WriteLine("Datos del Empleado:");
            Console.WriteLine($"ID: {empleado.Id}");
            Console.WriteLine($"Cédula: {empleado.Cedula}");
            Console.WriteLine($"Nombres: {empleado.Nombres}");
            Console.WriteLine($"Apellidos: {empleado.Apellidos}");
            Console.WriteLine($"Edad: {empleado.Edad}");
            Console.WriteLine($"Color: {empleado.Color}");
            Console.ReadKey();

            Estudiante estudiante = new Estudiante(2, "0952037554", "Adonis Lenin", "Pluas Contreras", 27, "canela", "Desarrollo de Software", 9);
            Console.WriteLine("\nDatos del Estudiante:");
            Console.WriteLine($"ID: {estudiante.Id}");
            Console.WriteLine($"Cédula: {estudiante.Cedula}");
            Console.WriteLine($"Nombres: {estudiante.Nombres}");
            Console.WriteLine($"Apellidos: {estudiante.Apellidos}");
            Console.WriteLine($"Edad: {estudiante.Edad}");
            Console.WriteLine($"Color: {estudiante.Color}");
            Console.WriteLine($"Carrera: {estudiante.Carrera}");
            Console.WriteLine($"Promedio: {estudiante.Promedio}");
            Console.ReadKey();


        }
    }
}

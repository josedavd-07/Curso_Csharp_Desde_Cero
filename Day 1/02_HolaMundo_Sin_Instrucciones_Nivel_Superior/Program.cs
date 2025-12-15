using System;
// Uso del espacio de nombres System.
// En C# 10 y versiones posteriores no es necesario declararlo explícitamente,
// ya que se incluye de forma implícita en proyectos de consola.

// Espacio de nombres de la solución
namespace _02_HolaMundo_Sin_Instrucciones_Nivel_Superior
{
    internal class Program // Clase principal del programa
    {
        static void Main(string[] args) // Método de entrada principal
        {
            // Imprime "Hello, World!" en la consola
            Console.WriteLine("Hello, World!");

            // Espera a que el usuario presione una tecla antes de cerrar la consola
            Console.ReadKey();
        }
    }
}

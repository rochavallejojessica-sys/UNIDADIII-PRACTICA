using System;

namespace UNIDADIII_PRACTICA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Llamamos al procedimiento principal
            EjecutarPrograma();
        }

        // 1. PROCEDIMIENTO (Usa Void)
        static void EjecutarPrograma()
        {
            Console.WriteLine("--- Registro de Usuario ---");
            Console.Write("Introduce tu nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Introduce tu año de nacimiento: ");
            int anio = int.Parse(Console.ReadLine());

            // Usamos las funciones para obtener resultados
            int edadActual = CalcularEdad(anio);
            string mensaje = ObtenerMensajeMayoria(edadActual);

            // Resultado final
            Console.WriteLine($"\nHola {nombre}, tienes {edadActual} años.");
            Console.WriteLine(mensaje);
        }

        // 2. FUNCIÓN (Retorna Int)
        static int CalcularEdad(int anioNacimiento)
        {
            int anioActual = DateTime.Now.Year;
            return anioActual - anioNacimiento;
        }

        // 3. FUNCIÓN (Retorna String)
        static string ObtenerMensajeMayoria(int edad)
        {
            if (edad >= 18)
            {
                return "Eres mayor de edad.";
            }
            else
            {
                return "Eres menor de edad.";
            }
        }
    }
}
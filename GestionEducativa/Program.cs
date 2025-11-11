using System;
using System.Collections.Generic;

namespace GestionEducativa
{
    class Program
    {
        static void Main(string[] args)
        {
            PersonaController controller = new PersonaController();
            int opcion;

            do
            {
                Console.WriteLine("\n===== GESTIÓN EDUCATIVA =====");
                Console.WriteLine("1. Listar personas");
                Console.WriteLine("2. Agregar persona");
                Console.WriteLine("3. Modificar persona");
                Console.WriteLine("4. Eliminar persona");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        controller.Listar();
                        break;
                    case 2:
                        controller.Agregar();
                        break;
                    case 3:
                        controller.Modificar();
                        break;
                    case 4:
                        controller.Eliminar();
                        break;
                    case 5:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        break;
                }
            } while (opcion != 5);
        }
    }
}

using GestionEducativa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEducativa
{
    class PersonaController
    {
        private List<Persona> personas = new List<Persona>();




        public void Listar()
        {
            Console.WriteLine("\n--- LISTADO GENERAL ---");
            if (personas.Count == 0)
            {
                Console.WriteLine("No hay personas registradas.");
                return;
            }

            foreach (var p in personas)
                p.MostrarDatos();
        }

        public void Agregar()
        {
            Console.WriteLine("\n¿Desea agregar un (1) Alumno o (2) Profesor?");
            int tipo = int.Parse(Console.ReadLine());

            Console.Write("Ingrese ID: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Ingrese Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Ingrese Edad: ");
            int edad = int.Parse(Console.ReadLine());

            if (tipo == 1)
            {
                Console.Write("Ingrese Legajo: ");
                int legajo = int.Parse(Console.ReadLine());
                Console.Write("Ingrese Promedio: ");
                double promedio = double.Parse(Console.ReadLine());
                personas.Add(new Alumno(id, nombre, edad, legajo, promedio));
                Console.WriteLine("Alumno agregado con éxito.");
            }
            else if (tipo == 2)
            {
                Console.Write("Ingrese Materia: ");
                string materia = Console.ReadLine();
                Console.Write("Ingrese Sueldo: ");
                double sueldo = double.Parse(Console.ReadLine());
                personas.Add(new Profesor(id, nombre, edad, materia, sueldo));
                Console.WriteLine("Profesor agregado con éxito.");
            }
            else
            {
                Console.WriteLine("Opción inválida.");
            }
        }

        public void Modificar()
        {
            Console.Write("\nIngrese el ID de la persona a modificar: ");
            int id = int.Parse(Console.ReadLine());
            Persona persona = personas.Find(p => p.GetId() == id);

            if (persona == null)
            {
                Console.WriteLine("No se encontró la persona con ese ID.");
                return;
            }

            Console.WriteLine("Ingrese nuevo nombre: ");
            persona.SetNombre(Console.ReadLine());
            Console.WriteLine("Ingrese nueva edad: ");
            persona.SetEdad(int.Parse(Console.ReadLine()));

            if (persona is Alumno alumno)
            {
                Console.Write("Nuevo legajo: ");
                alumno.SetLegajo(int.Parse(Console.ReadLine()));
                Console.Write("Nuevo promedio: ");
                alumno.SetPromedio(double.Parse(Console.ReadLine()));
            }
            else if (persona is Profesor profesor)
            {
                Console.Write("Nueva materia: ");
                profesor.SetMateria(Console.ReadLine());
                Console.Write("Nuevo sueldo: ");
                profesor.SetSueldo(double.Parse(Console.ReadLine()));
            }

            Console.WriteLine("Datos modificados con éxito.");
        }

        public void Eliminar()
        {
            Console.Write("\nIngrese el ID de la persona a eliminar: ");
            int id = int.Parse(Console.ReadLine());
            Persona persona = personas.Find(p => p.GetId() == id);

            if (persona == null)
            {
                Console.WriteLine("No se encontró la persona con ese ID.");
                return;
            }

            personas.Remove(persona);
            Console.WriteLine("Persona eliminada con éxito.");
        }
    }
}
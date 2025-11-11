using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEducativa
{
    class Persona
    {
        protected int Id { get; set; }
        protected string Nombre { get; set; }
        protected int Edad { get; set; }

        public Persona(int id, string nombre, int edad)
        {
            Id = id;
            Nombre = nombre;
            Edad = edad;
        }

        public int GetId() => Id;
        public string GetNombre() => Nombre;
        public int GetEdad() => Edad;

        public void SetNombre(string nombre) => Nombre = nombre;
        public void SetEdad(int edad) => Edad = edad;

        public virtual void MostrarDatos()
        {
            Console.WriteLine($"ID: {Id}, Nombre: {Nombre}, Edad: {Edad}");
        }
    }
}

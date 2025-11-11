using GestionEducativa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEducativa
{
    class Profesor : Persona
    {
        protected string Materia { get; set; }
        protected double Sueldo { get; set; }

        public Profesor(int id, string nombre, int edad, string materia, double sueldo)
            : base(id, nombre, edad)
        {
            Materia = materia;
            Sueldo = sueldo;
        }

        public string GetMateria() => Materia;
        public double GetSueldo() => Sueldo;

        public void SetMateria(string materia) => Materia = materia;
        public void SetSueldo(double sueldo) => Sueldo = sueldo;

        public override void MostrarDatos()
        {
            Console.WriteLine($"[Profesor] ID: {GetId()}, Nombre: {GetNombre()}, Edad: {GetEdad()}, Materia: {Materia}, Sueldo: {Sueldo}");
        }
    }
}
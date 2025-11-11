using GestionEducativa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEducativa
{
    class Alumno : Persona
    {
        protected int Legajo { get; set; }
        protected double Promedio { get; set; }

        public Alumno(int id, string nombre, int edad, int legajo, double promedio) : base(id, nombre, edad)
        {
            Legajo = legajo;
            Promedio = promedio;
        }

        public int GetLegajo() => Legajo;
        public double GetPromedio() => Promedio;

        public void SetLegajo(int legajo) => Legajo = legajo;
        public void SetPromedio(double promedio) => Promedio = promedio;

        public override void MostrarDatos()
        {
            Console.WriteLine($"[Alumno] ID: {GetId()}, Nombre: {GetNombre()}, Edad: {GetEdad()}, Legajo: {Legajo}, Promedio: {Promedio}");
        }
    }
}
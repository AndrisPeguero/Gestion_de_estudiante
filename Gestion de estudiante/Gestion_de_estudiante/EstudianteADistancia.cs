using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoControlEstudiantes.Models
{
   
    public class EstudianteADistancia : Estudiante
    {
        public override double CalcularNotaFinal()
        {
            return (Examen * 0.5) + (Practica * 0.5);
        }

        public override string MostrarDatos()
        {
            return "[A Distancia] " + base.MostrarDatos();
        }
    }
}


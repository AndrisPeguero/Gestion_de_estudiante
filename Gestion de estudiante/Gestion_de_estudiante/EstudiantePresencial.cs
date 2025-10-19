using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoControlEstudiantes.Models
{
   
    public class EstudiantePresencial : Estudiante
    {
        public override double CalcularNotaFinal()
        {
            return (Examen * 0.6) + (Practica * 0.4);
        }

        public override string MostrarDatos()
        {
            return "[Presencial] " + base.MostrarDatos();
        }
    }
}

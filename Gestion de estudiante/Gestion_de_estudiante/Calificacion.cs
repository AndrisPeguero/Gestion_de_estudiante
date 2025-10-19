using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoControlEstudiantes.Models
{
    
    public class Calificacion
    {
        public double Examen { get; set; }
        public double Practica { get; set; }

        public Calificacion() { }

        public Calificacion(double examen, double practica)
        {
            Examen = examen;
            Practica = practica;
        }
    }
}


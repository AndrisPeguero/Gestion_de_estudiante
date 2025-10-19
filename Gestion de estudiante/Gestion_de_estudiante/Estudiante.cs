using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace ProyectoControlEstudiantes.Models
{
    
    public abstract class Estudiante : Persona
    {
        
        public double Examen { get; set; }

       
        public double Practica { get; set; }

        
        public abstract double CalcularNotaFinal();

        
        public virtual string MostrarDatos()
        {
            return $"{Matricula} - {Nombre} | Examen: {Examen:F2}, Práctica: {Practica:F2}, Final: {CalcularNotaFinal():F2}";
        }
    }
}


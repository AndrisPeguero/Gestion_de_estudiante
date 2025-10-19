using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProyectoControlEstudiantes.Models
{
   
    public class Grupo
    {
        
        public string Nombre { get; set; }

        
        public List<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();

        
        public OperationResult AgregarEstudiante(Estudiante estudiante)
        {
            if (estudiante == null)
                return new OperationResult { Success = false, Message = "Estudiante inválido (null)" };

            if (Estudiantes.Any(e => e.Matricula == estudiante.Matricula))
            {
                return new OperationResult
                {
                    Success = false,
                    Message = $"Ya existe un estudiante con matrícula {estudiante.Matricula} en el grupo {Nombre}."
                };
            }

            Estudiantes.Add(estudiante);
            return new OperationResult
            {
                Success = true,
                Message = $"Estudiante {estudiante.Nombre} agregado al grupo {Nombre}.",
                Data = estudiante
            };
        }

        
        public OperationResult RegistrarCalificaciones(string matricula, double examen, double practica)
        {
            var est = Estudiantes.FirstOrDefault(e => e.Matricula == matricula);
            if (est == null)
                return new OperationResult { Success = false, Message = $"No se encontró estudiante con matrícula {matricula}." };

            if (examen < 0 || examen > 100 || practica < 0 || practica > 100)
                return new OperationResult { Success = false, Message = "Las notas deben estar entre 0 y 100." };

            est.Examen = examen;
            est.Practica = practica;

            return new OperationResult { Success = true, Message = "Calificaciones registradas.", Data = est };
        }

        
        public OperationResult ListadoCalificaciones()
        {
            if (!Estudiantes.Any())
                return new OperationResult { Success = false, Message = "No hay estudiantes en este grupo." };

            return new OperationResult { Success = true, Message = "Listado obtenido", Data = Estudiantes };
        }

        
        public OperationResult PorcentajeAprobados(double umbral = 70.0)
        {
            if (!Estudiantes.Any())
                return new OperationResult { Success = false, Message = "No hay estudiantes en este grupo." };

            int aprobados = Estudiantes.Count(e => e.CalcularNotaFinal() >= umbral);
            double porcentaje = (double)aprobados / Estudiantes.Count * 100.0;
            var info = new { Total = Estudiantes.Count, Aprobados = aprobados, Porcentaje = porcentaje };
            return new OperationResult { Success = true, Message = "Cálculo de aprobados realizado", Data = info };
        }
    }
}


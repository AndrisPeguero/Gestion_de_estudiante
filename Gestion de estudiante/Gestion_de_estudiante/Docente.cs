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
    
    public class Docente : Persona
    {
       
        public string EmpleadoId { get; set; }

        
        public List<Asignatura> Asignaturas { get; set; } = new List<Asignatura>();

        
        public OperationResult AgregarAsignatura(string codigo, string nombre)
        {
            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nombre))
                return new OperationResult { Success = false, Message = "Código o nombre de asignatura inválido." };

            if (Asignaturas.Any(a => a.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase)))
                return new OperationResult { Success = false, Message = $"La asignatura con código {codigo} ya existe." };

            var asig = new Asignatura { Codigo = codigo, Nombre = nombre };
            Asignaturas.Add(asig);
            return new OperationResult { Success = true, Message = "Asignatura agregada.", Data = asig };
        }

        
        public Asignatura ObtenerAsignaturaPorCodigo(string codigo)
        {
            return Asignaturas.FirstOrDefault(a => a.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
        }
    }
}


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
    
    public class Asignatura
    {
        
        public string Codigo { get; set; }

        
        public string Nombre { get; set; }

        
        public List<Grupo> Grupos { get; set; } = new List<Grupo>();

        
        public OperationResult AgregarGrupo(string nombreGrupo)
        {
            if (string.IsNullOrWhiteSpace(nombreGrupo))
                return new OperationResult { Success = false, Message = "Nombre de grupo inválido." };

            if (Grupos.Any(g => g.Nombre.Equals(nombreGrupo, StringComparison.OrdinalIgnoreCase)))
                return new OperationResult { Success = false, Message = $"El grupo {nombreGrupo} ya existe en la asignatura {Nombre}." };

            var grupo = new Grupo { Nombre = nombreGrupo };
            Grupos.Add(grupo);
            return new OperationResult { Success = true, Message = $"Grupo {nombreGrupo} agregado.", Data = grupo };
        }

        
        public Grupo ObtenerGrupoPorNombre(string nombreGrupo)
        {
            return Grupos.FirstOrDefault(g => g.Nombre.Equals(nombreGrupo, StringComparison.OrdinalIgnoreCase));
        }
    }
}


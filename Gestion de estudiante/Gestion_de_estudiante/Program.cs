using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoControlEstudiantes.Models;

namespace ProyectoControlEstudiantes
{
    class Program
    {
        static Docente docente;

        static void Main(string[] args)
        {
            Console.Title = "Gestión de Estudiantes por Asignatura - Consola";
            InicializarDocente();

            bool salir = false;
            while (!salir)
            {
                MostrarMenuPrincipal();
                string opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1":
                        AgregarAsignatura_Menu();
                        break;
                    case "2":
                        AgregarGrupo_Menu();
                        break;
                    case "3":
                        AgregarEstudiante_Menu(); 
                        break;
                    case "4":
                        RegistrarCalificaciones_Menu(); 
                        break;
                    case "5":
                        MostrarListado_Menu();
                        break;
                    case "6":
                        CalcularPorcentajeAprobados_Menu();
                        break;
                    case "7":
                        MostrarEstructuraCompleta(); 
                        break;
                    case "8":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione Enter para continuar...");
                    Console.ReadLine();
                }
            }

            Console.WriteLine("Saliendo. ¡Hasta luego!");
        }

        static void InicializarDocente()
        {
            Console.WriteLine("=== Inicialización del docente ===");
            Console.Write("Nombre del docente: ");
            string nombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombre)) nombre = "Docente";

            Console.Write("ID/Empleado del docente: ");
            string id = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(id)) id = "ID001";

            docente = new Docente { Nombre = nombre, EmpleadoId = id };

            Console.WriteLine($"Docente configurado: {docente.Nombre} (ID: {docente.EmpleadoId})\n");
        }

        static void MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("===== SISTEMA DE GESTIÓN DE ESTUDIANTES =====");
            Console.WriteLine($"Docente: {docente.Nombre} (ID: {docente.EmpleadoId})");
            Console.WriteLine();
            Console.WriteLine("1. Agregar asignatura");
            Console.WriteLine("2. Agregar grupo a una asignatura");
            Console.WriteLine("3. Agregar estudiante a un grupo (pide notas inmediatamente)");
            Console.WriteLine("4. Registrar/Actualizar calificación de un estudiante");
            Console.WriteLine("5. Mostrar listado de calificaciones por grupo");
            Console.WriteLine("6. Calcular porcentaje de estudiantes aprobados por grupo");
            Console.WriteLine("7. Mostrar estructura (asignaturas y grupos)");
            Console.WriteLine("8. Salir");
            Console.Write("Seleccione una opción: ");
        }

        static void AgregarAsignatura_Menu()
        {
            Console.WriteLine("=== Agregar Asignatura ===");
            Console.Write("Código (ej. MAT101): ");
            string codigo = Console.ReadLine();
            Console.Write("Nombre de la asignatura: ");
            string nombre = Console.ReadLine();

            var res = docente.AgregarAsignatura(codigo, nombre);
            Console.WriteLine(res.Message);
        }

        static void AgregarGrupo_Menu()
        {
            Console.WriteLine("=== Agregar Grupo a una Asignatura ===");
            if (!ListarAsignaturas())
                return;

            Console.Write("Ingrese código de la asignatura a la que desea agregar un grupo: ");
            string codigo = Console.ReadLine();
            var asig = docente.ObtenerAsignaturaPorCodigo(codigo);
            if (asig == null)
            {
                Console.WriteLine($"No existe asignatura con código {codigo}.");
                return;
            }

            Console.Write("Nombre del grupo (ej. A, B, 01): ");
            string nombreGrupo = Console.ReadLine();
            var res = asig.AgregarGrupo(nombreGrupo);
            Console.WriteLine(res.Message);
        }

        static void AgregarEstudiante_Menu()
        {
            Console.WriteLine("=== Agregar Estudiante (y pedir notas inmediatamente) ===");
            if (!ListarAsignaturas())
                return;

            Console.Write("Código de la asignatura: ");
            string codigo = Console.ReadLine();
            var asig = docente.ObtenerAsignaturaPorCodigo(codigo);
            if (asig == null)
            {
                Console.WriteLine($"No existe asignatura con código {codigo}.");
                return;
            }

            if (!ListarGrupos(asig))
                return;

            Console.Write("Nombre del grupo donde desea agregar el estudiante: ");
            string nombreGrupo = Console.ReadLine();
            var grupo = asig.ObtenerGrupoPorNombre(nombreGrupo);
            if (grupo == null)
            {
                Console.WriteLine($"No existe el grupo {nombreGrupo} en la asignatura {asig.Nombre}.");
                return;
            }

            
            Console.Write("Matrícula (ID del estudiante): ");
            string matricula = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(matricula))
            {
                Console.WriteLine("Matrícula inválida.");
                return;
            }

            Console.Write("Nombre completo del estudiante: ");
            string nombre = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombre))
            {
                Console.WriteLine("Nombre inválido.");
                return;
            }

            
            Console.Write("Tipo (1=Presencial, 2=A distancia): ");
            string tipo = Console.ReadLine();

            Estudiante estudiante;
            if (tipo == "1")
                estudiante = new EstudiantePresencial();
            else
                estudiante = new EstudianteADistancia();

            estudiante.Matricula = matricula;
            estudiante.Nombre = nombre;

            
            double examen = PedirNota("Examen (0-100): ");
            double practica = PedirNota("Práctica (0-100): ");
            estudiante.Examen = examen;
            estudiante.Practica = practica;

            var res = grupo.AgregarEstudiante(estudiante);
            Console.WriteLine(res.Message);
            if (res.Success)
            {
                Console.WriteLine("Estudiante agregado con las siguientes calificaciones:");
                Console.WriteLine(estudiante.MostrarDatos());
            }
        }

        static double PedirNota(string mensaje)
        {
            double nota;
            while (true)
            {
                Console.Write(mensaje);
                string s = Console.ReadLine();
                if (double.TryParse(s, out nota) && nota >= 0 && nota <= 100)
                    return nota;

                Console.WriteLine("Nota inválida. Debe ser un número entre 0 y 100.");
            }
        }

        static void RegistrarCalificaciones_Menu()
        {
            Console.WriteLine("=== Registrar/Actualizar Calificaciones ===");
            if (!ListarAsignaturas())
                return;

            Console.Write("Código de la asignatura: ");
            string codigo = Console.ReadLine();
            var asig = docente.ObtenerAsignaturaPorCodigo(codigo);
            if (asig == null) { Console.WriteLine($"No existe asignatura con código {codigo}."); return; }

            if (!ListarGrupos(asig))
                return;

            Console.Write("Nombre del grupo: ");
            string nombreGrupo = Console.ReadLine();
            var grupo = asig.ObtenerGrupoPorNombre(nombreGrupo);
            if (grupo == null) { Console.WriteLine($"No existe el grupo {nombreGrupo}."); return; }

            if (!grupo.Estudiantes.Any()) { Console.WriteLine("No hay estudiantes en este grupo."); return; }

            Console.WriteLine("Estudiantes en el grupo:");
            foreach (var e in grupo.Estudiantes)
                Console.WriteLine($"- {e.Matricula} : {e.Nombre} | Final actual: {e.CalcularNotaFinal():F2}");

            Console.Write("Ingrese la matrícula del estudiante a actualizar: ");
            string matricula = Console.ReadLine();
            double examen = PedirNota("Nueva nota Examen (0-100): ");
            double practica = PedirNota("Nueva nota Práctica (0-100): ");

            var res = grupo.RegistrarCalificaciones(matricula, examen, practica);
            Console.WriteLine(res.Message);
            if (res.Success && res.Data is Estudiante est)
            {
                Console.WriteLine("Datos actualizados:");
                Console.WriteLine(est.MostrarDatos());
            }
        }

        static void MostrarListado_Menu()
        {
            Console.WriteLine("=== Mostrar Listado de Calificaciones por Grupo ===");
            if (!ListarAsignaturas())
                return;

            Console.Write("Código de la asignatura: ");
            string codigo = Console.ReadLine();
            var asig = docente.ObtenerAsignaturaPorCodigo(codigo);
            if (asig == null) { Console.WriteLine($"No existe asignatura con código {codigo}."); return; }

            if (!ListarGrupos(asig))
                return;

            Console.Write("Nombre del grupo a mostrar: ");
            string nombreGrupo = Console.ReadLine();
            var grupo = asig.ObtenerGrupoPorNombre(nombreGrupo);
            if (grupo == null) { Console.WriteLine($"No existe el grupo {nombreGrupo}."); return; }

            var res = grupo.ListadoCalificaciones();
            if (!res.Success)
            {
                Console.WriteLine(res.Message);
                return;
            }

            var lista = res.Data as List<Estudiante>;
            Console.WriteLine($"\nListado de estudiantes - Asignatura: {asig.Nombre} ({asig.Codigo}) - Grupo: {grupo.Nombre}");
            Console.WriteLine("---------------------------------------------------------------");
            Console.WriteLine("Matrícula | Nombre | Tipo | Examen | Práctica | Final | Estado");
            foreach (var e in lista)
            {
                string tipo = e is EstudiantePresencial ? "Presencial" : "A Distancia";
                string estado = e.CalcularNotaFinal() >= 70.0 ? "Aprobado" : "Reprobado";
                Console.WriteLine($"{e.Matricula} | {e.Nombre} | {tipo} | {e.Examen:F2} | {e.Practica:F2} | {e.CalcularNotaFinal():F2} | {estado}");
            }
        }

        static void CalcularPorcentajeAprobados_Menu()
        {
            Console.WriteLine("=== Calcular Porcentaje de Aprobados por Grupo ===");
            if (!ListarAsignaturas())
                return;

            Console.Write("Código de la asignatura: ");
            string codigo = Console.ReadLine();
            var asig = docente.ObtenerAsignaturaPorCodigo(codigo);
            if (asig == null) { Console.WriteLine($"No existe asignatura con código {codigo}."); return; }

            if (!ListarGrupos(asig))
                return;

            Console.Write("Nombre del grupo: ");
            string nombreGrupo = Console.ReadLine();
            var grupo = asig.ObtenerGrupoPorNombre(nombreGrupo);
            if (grupo == null) { Console.WriteLine($"No existe el grupo {nombreGrupo}."); return; }

            var res = grupo.PorcentajeAprobados();
            if (!res.Success) { Console.WriteLine(res.Message); return; }

            dynamic info = res.Data;
            Console.WriteLine($"Grupo: {grupo.Nombre} | Total estudiantes: {info.Total} | Aprobados: {info.Aprobados} | Porcentaje: {info.Porcentaje:F2}% (umbral >= 70)");
        }

        static bool ListarAsignaturas()
        {
            if (!docente.Asignaturas.Any())
            {
                Console.WriteLine("No hay asignaturas. Primero agregue una asignatura.");
                return false;
            }

            Console.WriteLine("Asignaturas disponibles:");
            foreach (var a in docente.Asignaturas)
                Console.WriteLine($"- {a.Codigo} : {a.Nombre}");
            return true;
        }

        static bool ListarGrupos(Asignatura asig)
        {
            if (!asig.Grupos.Any())
            {
                Console.WriteLine("No hay grupos en esta asignatura. Primero agregue un grupo.");
                return false;
            }

            Console.WriteLine($"Grupos en {asig.Nombre}:");
            foreach (var g in asig.Grupos)
                Console.WriteLine($"- {g.Nombre} (Estudiantes: {g.Estudiantes.Count})");
            return true;
        }

        static void MostrarEstructuraCompleta()
        {
            Console.WriteLine("=== Estructura completa del docente ===");
            Console.WriteLine($"Docente: {docente.Nombre} (ID: {docente.EmpleadoId})");
            if (!docente.Asignaturas.Any())
            {
                Console.WriteLine("No hay asignaturas registradas.");
                return;
            }

            foreach (var a in docente.Asignaturas)
            {
                Console.WriteLine($"\nAsignatura: {a.Codigo} - {a.Nombre}");
                if (!a.Grupos.Any())
                {
                    Console.WriteLine("  (Sin grupos)");
                    continue;
                }

                foreach (var g in a.Grupos)
                {
                    Console.WriteLine($"  Grupo: {g.Nombre} - Estudiantes: {g.Estudiantes.Count}");
                    foreach (var e in g.Estudiantes)
                    {
                        Console.WriteLine($"    - {e.Matricula} | {e.Nombre} | Final: {e.CalcularNotaFinal():F2}");
                    }
                }
            }
        }
    }
}



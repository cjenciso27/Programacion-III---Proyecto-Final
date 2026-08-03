using PrograIIISolucion.Data.Models;

namespace PrograIIISolucion.Logica
{
    public interface IEstudianteSystem
    {
        List<Estudiante> ObtenerTodos();
        Estudiante? ObtenerPorId(int id);
        Estudiante Crear(string nombre, string email, string carrera);
        bool Actualizar(int id, string nombre, string email, string carrera);
        bool Eliminar(int id);
    }

    public class EstudianteSystem : IEstudianteSystem
    {
        private static List<Estudiante> _estudiantes = new List<Estudiante>
        {
            new Estudiante { Id = 1, Nombre = "Charlie Ramírez", Email = "charlie@uia.ac.cr", Carrera = "Ing. Software" },
            new Estudiante { Id = 2, Nombre = "Jorge Méndez",    Email = "jorge@uia.ac.cr",   Carrera = "Ing. Software" },
            new Estudiante { Id = 3, Nombre = "Jean Castro",     Email = "jean@uia.ac.cr",    Carrera = "Ing. Software" },
            new Estudiante { Id = 4, Nombre = "Jaime Solano",   Email = "jaime@uia.ac.cr",   Carrera = "Ing. Software" },
            new Estudiante { Id = 5, Nombre = "Jostyn Vargas",  Email = "jostyn@uia.ac.cr",  Carrera = "Ing. Software" },
            new Estudiante { Id = 6, Nombre = "Jose Pérez",     Email = "jose@uia.ac.cr",    Carrera = "Ing. Software" },
            new Estudiante { Id = 7, Nombre = "Fabian Mora",    Email = "fabian@uia.ac.cr",  Carrera = "Ing. Software" },
        };

        public List<Estudiante> ObtenerTodos() => _estudiantes;

        public Estudiante? ObtenerPorId(int id) =>
            _estudiantes.FirstOrDefault(e => e.Id == id);

        public Estudiante Crear(string nombre, string email, string carrera)
        {
            if (_estudiantes.Any(e => e.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Ya existe un estudiante con ese email.");

            var nuevo = new Estudiante
            {
                Id      = _estudiantes.Count == 0 ? 1 : _estudiantes.Max(e => e.Id) + 1,
                Nombre  = nombre,
                Email   = email,
                Carrera = carrera
            };
            _estudiantes.Add(nuevo);
            return nuevo;
        }

        public bool Actualizar(int id, string nombre, string email, string carrera)
        {
            var est = _estudiantes.FirstOrDefault(e => e.Id == id);
            if (est is null) return false;
            est.Nombre  = nombre;
            est.Email   = email;
            est.Carrera = carrera;
            return true;
        }

        public bool Eliminar(int id)
        {
            var est = _estudiantes.FirstOrDefault(e => e.Id == id);
            if (est is null) return false;
            _estudiantes.Remove(est);
            return true;
        }
    }
}

using GestionMaterialesConstruccion.Datos;
using GestionMaterialesConstruccion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GestionMaterialesConstruccion.Controladoras
{
    /// <summary>
    /// R04 - Registrar Empleados / R05 - Iniciar sesión.
    /// </summary>
    public class EmpleadoControladora
    {
        public List<Empleado> ObtenerTodos()
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            return contexto.Empleados.Include(e => e.Rol).OrderBy(e => e.Apellido).ToList();
        }

        public Empleado IniciarSesion(string email, string contrasenia)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            var empleado = contexto.Empleados
                .Include(e => e.Rol)
                    .ThenInclude(r => r.Permisos)
                .FirstOrDefault(e => e.Email == email);

            // La contraseña debe coincidir EXACTAMENTE (distingue mayúsculas y minúsculas).
            // Se compara en memoria porque SQL Server, por su colación por defecto, ignora
            // mayúsculas/minúsculas al comparar texto.
            if (empleado == null ||
                !string.Equals(empleado.Contrasenia, contrasenia, StringComparison.Ordinal))
            {
                return null;
            }

            SesionActual.IniciarSesion(empleado);
            return empleado;
        }

        public void Agregar(Empleado empleado)
        {
            ValidarDatos(empleado);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            if (contexto.Empleados.Any(e => e.Email == empleado.Email))
                throw new InvalidOperationException("Ya existe un empleado registrado con ese email.");

            empleado.RolId = null;
            contexto.Empleados.Add(empleado);
            contexto.SaveChanges();
        }

        public void Modificar(Empleado empleado)
        {
            ValidarDatos(empleado);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Empleados.Find(empleado.Id);
            if (existente == null)
                throw new InvalidOperationException("El empleado seleccionado ya no existe.");

            if (contexto.Empleados.Any(e => e.Email == empleado.Email && e.Id != empleado.Id))
                throw new InvalidOperationException("Ya existe otro empleado registrado con ese email.");

            // El rol NO se modifica desde acá: solo se asigna/desasigna desde "Gestionar Roles".
            existente.Nombre = empleado.Nombre;
            existente.Apellido = empleado.Apellido;
            existente.Dni = empleado.Dni;
            existente.Legajo = empleado.Legajo;
            existente.Email = empleado.Email;
            existente.Contrasenia = empleado.Contrasenia;

            contexto.SaveChanges();
        }

        public void Eliminar(int id)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Empleados.Find(id);
            if (existente == null)
                throw new InvalidOperationException("El empleado seleccionado ya no existe.");

            contexto.Empleados.Remove(existente);
            contexto.SaveChanges();
        }

        private static void ValidarDatos(Empleado empleado)
        {
            if (string.IsNullOrWhiteSpace(empleado.Nombre) ||
                string.IsNullOrWhiteSpace(empleado.Apellido) ||
                string.IsNullOrWhiteSpace(empleado.Dni) ||
                string.IsNullOrWhiteSpace(empleado.Legajo) ||
                string.IsNullOrWhiteSpace(empleado.Email) ||
                string.IsNullOrWhiteSpace(empleado.Contrasenia))
            {
                throw new ArgumentException("Todos los campos son obligatorios.");
            }

            if (!Validaciones.EsNumerico(empleado.Dni))
                throw new ArgumentException("El DNI debe contener solo números.");

            if (!Validaciones.EsEmailValido(empleado.Email))
                throw new ArgumentException("El email debe contener un '@' y un '.com'.");
        }
    }
}

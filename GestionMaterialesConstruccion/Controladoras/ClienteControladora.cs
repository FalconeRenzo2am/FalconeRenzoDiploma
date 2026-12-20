using GestionMaterialesConstruccion.Datos;
using GestionMaterialesConstruccion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GestionMaterialesConstruccion.Controladoras
{
    /// <summary>
    /// R06 - Gestionar Clientes (alta, baja, modificación).
    /// </summary>
    public class ClienteControladora
    {
        public List<Cliente> ObtenerTodos()
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            return contexto.Clientes.OrderBy(c => c.Apellido).ToList();
        }

        public void Agregar(Cliente cliente)
        {
            ValidarDatos(cliente);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            // El código se genera automáticamente (CLI-0001, CLI-0002, ...).
            cliente.Codigo = GeneradorCodigo.Siguiente("CLI", contexto.Clientes.Select(c => c.Codigo).ToList());

            contexto.Clientes.Add(cliente);
            contexto.SaveChanges();
        }

        public void Modificar(Cliente cliente)
        {
            ValidarDatos(cliente);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Clientes.Find(cliente.Id);
            if (existente == null)
                throw new InvalidOperationException("El cliente seleccionado ya no existe.");

            // El código es automático y no se modifica.
            existente.Nombre = cliente.Nombre;
            existente.Apellido = cliente.Apellido;
            existente.Dni = cliente.Dni;
            existente.Telefono = cliente.Telefono;
            existente.Email = cliente.Email;
            existente.Direccion = cliente.Direccion;

            contexto.SaveChanges();
        }

        public void Eliminar(int id)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Clientes.Find(id);
            if (existente == null)
                throw new InvalidOperationException("El cliente seleccionado ya no existe.");

            if (contexto.Ventas.Any(v => v.ClienteId == id))
                throw new InvalidOperationException("No se puede eliminar: el cliente tiene ventas registradas.");

            contexto.Clientes.Remove(existente);
            contexto.SaveChanges();
        }

        private static void ValidarDatos(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre) ||
                string.IsNullOrWhiteSpace(cliente.Apellido) ||
                string.IsNullOrWhiteSpace(cliente.Dni))
            {
                throw new ArgumentException("Nombre, apellido y DNI son obligatorios.");
            }

            if (!Validaciones.EsNumerico(cliente.Dni))
                throw new ArgumentException("El DNI debe contener solo números.");

            if (!string.IsNullOrWhiteSpace(cliente.Telefono) && !Validaciones.EsNumerico(cliente.Telefono))
                throw new ArgumentException("El teléfono debe contener solo números.");

            if (!string.IsNullOrWhiteSpace(cliente.Email) && !Validaciones.EsEmailValido(cliente.Email))
                throw new ArgumentException("El email debe contener un '@' y un '.com'.");
        }
    }
}

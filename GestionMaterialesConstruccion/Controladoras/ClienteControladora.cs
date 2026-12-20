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
            if (contexto.Clientes.Any(c => c.Codigo == cliente.Codigo))
                throw new InvalidOperationException("Ya existe un cliente con ese código.");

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

            if (contexto.Clientes.Any(c => c.Codigo == cliente.Codigo && c.Id != cliente.Id))
                throw new InvalidOperationException("Ya existe otro cliente con ese código.");

            existente.Nombre = cliente.Nombre;
            existente.Apellido = cliente.Apellido;
            existente.Dni = cliente.Dni;
            existente.Codigo = cliente.Codigo;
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
                string.IsNullOrWhiteSpace(cliente.Dni) ||
                string.IsNullOrWhiteSpace(cliente.Codigo))
            {
                throw new ArgumentException("Nombre, apellido, DNI y código son obligatorios.");
            }
        }
    }
}

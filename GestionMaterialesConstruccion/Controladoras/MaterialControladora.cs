using GestionMaterialesConstruccion.Datos;
using GestionMaterialesConstruccion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GestionMaterialesConstruccion.Controladoras
{
    /// <summary>
    /// R02 - Gestionar Materiales (CUD 0002/0008/0009/0010).
    /// </summary>
    public class MaterialControladora
    {
        public List<Material> ObtenerTodos()
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            return contexto.Materiales.OrderBy(m => m.Nombre).ToList();
        }

        public void Agregar(Material material)
        {
            ValidarDatos(material);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            // El código se genera automáticamente (MAT-0001, MAT-0002, ...).
            material.Codigo = GeneradorCodigo.Siguiente("MAT", contexto.Materiales.Select(m => m.Codigo).ToList());

            // El stock (Cantidad) no se carga a mano: arranca en 0 y solo crece al confirmar compras.
            material.Cantidad = 0;
            contexto.Materiales.Add(material);
            contexto.SaveChanges();
        }

        public void Modificar(Material material)
        {
            ValidarDatos(material);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Materiales.Find(material.Id);
            if (existente == null)
                throw new InvalidOperationException("El material seleccionado ya no existe.");

            // El stock (Cantidad) NO se modifica acá: solo cambia al confirmar compras.
            // El código es automático y no se modifica; StockMinimo y PrecioUnitario sí se editan.
            existente.Nombre = material.Nombre;
            existente.Tipo = material.Tipo;
            existente.StockMinimo = material.StockMinimo;
            existente.PrecioUnitario = material.PrecioUnitario;

            contexto.SaveChanges();
        }

        public void Eliminar(int id)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Materiales.Find(id);
            if (existente == null)
                throw new InvalidOperationException("El material seleccionado ya no existe.");

            if (contexto.DetallesCompra.Any(d => d.MaterialId == id))
                throw new InvalidOperationException("No se puede eliminar: el material tiene compras registradas.");

            contexto.Materiales.Remove(existente);
            contexto.SaveChanges();
        }

        private static void ValidarDatos(Material material)
        {
            if (string.IsNullOrWhiteSpace(material.Nombre) ||
                string.IsNullOrWhiteSpace(material.Tipo))
            {
                throw new ArgumentException("Nombre y tipo son obligatorios.");
            }

            if (material.Cantidad < 0)
                throw new ArgumentException("La cantidad no puede ser negativa.");

            if (material.StockMinimo < 0)
                throw new ArgumentException("El stock mínimo no puede ser negativo.");

            if (material.PrecioUnitario < 0)
                throw new ArgumentException("El precio unitario no puede ser negativo.");
        }
    }
}

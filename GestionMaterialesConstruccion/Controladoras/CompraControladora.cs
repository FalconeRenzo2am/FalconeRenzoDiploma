using GestionMaterialesConstruccion.Datos;
using GestionMaterialesConstruccion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GestionMaterialesConstruccion.Controladoras
{
    /// <summary>
    /// R03 - Gestionar Compra (requerimiento "CORE"): CUD 0003/0012/0013/0014.
    /// Cada línea de Detalle de Compra confirmada repone stock del material asociado
    /// (regla de negocio equivalente al concepto "Reponer" del modelo de dominio),
    /// y el precio total de la compra se recalcula como la suma de sus detalles.
    /// </summary>
    public class CompraControladora
    {
        public List<Compra> ObtenerTodas()
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            return contexto.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Detalles)
                    .ThenInclude(d => d.Material)
                .OrderByDescending(c => c.Fecha)
                .ToList();
        }

        public Compra ObtenerPorId(int id)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            return contexto.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Detalles)
                    .ThenInclude(d => d.Material)
                .FirstOrDefault(c => c.Id == id);
        }

        public void Agregar(Compra compra)
        {
            ValidarDatos(compra);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            if (!contexto.Proveedores.Any(p => p.Id == compra.ProveedorId))
                throw new InvalidOperationException("Debe seleccionar un proveedor válido.");

            // El código se genera automáticamente (COM-0001, COM-0002, ...).
            compra.Codigo = GeneradorCodigo.Siguiente("COM", contexto.Compras.Select(c => c.Codigo).ToList());
            compra.PrecioTotal = 0;
            contexto.Compras.Add(compra);
            contexto.SaveChanges();
        }

        public void Modificar(Compra compra)
        {
            ValidarDatos(compra);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Compras.Find(compra.Id);
            if (existente == null)
                throw new InvalidOperationException("La compra seleccionada ya no existe.");

            // El código es automático y no se modifica.
            existente.Fecha = compra.Fecha;
            existente.Detalle = compra.Detalle;
            existente.ProveedorId = compra.ProveedorId;

            contexto.SaveChanges();
        }

        public void Eliminar(int id)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Compras
                .Include(c => c.Detalles)
                .FirstOrDefault(c => c.Id == id);

            if (existente == null)
                throw new InvalidOperationException("La compra seleccionada ya no existe.");

            // Revertir el stock repuesto por cada línea de detalle antes de eliminar la compra.
            foreach (var detalle in existente.Detalles)
            {
                var material = contexto.Materiales.Find(detalle.MaterialId);
                if (material != null)
                    material.Cantidad -= detalle.Cantidad;
            }

            contexto.Compras.Remove(existente);
            contexto.SaveChanges();
        }

        public void AgregarDetalle(int compraId, DetalleCompra detalle)
        {
            ValidarDetalle(detalle);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            var compra = contexto.Compras.Find(compraId);
            if (compra == null)
                throw new InvalidOperationException("La compra seleccionada ya no existe.");

            var material = contexto.Materiales.Find(detalle.MaterialId);
            if (material == null)
                throw new InvalidOperationException("Debe seleccionar un material válido.");

            // El código del detalle se genera automáticamente (DC-0001, DC-0002, ...).
            detalle.Codigo = GeneradorCodigo.Siguiente("DC", contexto.DetallesCompra.Select(d => d.Codigo).ToList());
            detalle.CompraId = compraId;
            contexto.DetallesCompra.Add(detalle);

            // Regla de negocio: la compra a un proveedor repone stock del material.
            material.Cantidad += detalle.Cantidad;

            contexto.SaveChanges();
            RecalcularTotal(contexto, compraId);
        }

        public void ModificarDetalle(DetalleCompra detalle)
        {
            ValidarDetalle(detalle);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.DetallesCompra.Find(detalle.Id);
            if (existente == null)
                throw new InvalidOperationException("El detalle seleccionado ya no existe.");

            var materialAnterior = contexto.Materiales.Find(existente.MaterialId);
            if (materialAnterior != null)
                materialAnterior.Cantidad -= existente.Cantidad;

            var materialNuevo = contexto.Materiales.Find(detalle.MaterialId);
            if (materialNuevo == null)
                throw new InvalidOperationException("Debe seleccionar un material válido.");

            materialNuevo.Cantidad += detalle.Cantidad;

            // El código es automático y no se modifica.
            existente.MaterialId = detalle.MaterialId;
            existente.Cantidad = detalle.Cantidad;
            existente.PrecioParcial = detalle.PrecioParcial;

            contexto.SaveChanges();
            RecalcularTotal(contexto, existente.CompraId);
        }

        public void EliminarDetalle(int detalleId)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.DetallesCompra.Find(detalleId);
            if (existente == null)
                throw new InvalidOperationException("El detalle seleccionado ya no existe.");

            var material = contexto.Materiales.Find(existente.MaterialId);
            if (material != null)
                material.Cantidad -= existente.Cantidad;

            int compraId = existente.CompraId;
            contexto.DetallesCompra.Remove(existente);
            contexto.SaveChanges();
            RecalcularTotal(contexto, compraId);
        }

        private static void RecalcularTotal(AppDbContext contexto, int compraId)
        {
            var compra = contexto.Compras.Find(compraId);
            if (compra == null) return;

            compra.PrecioTotal = contexto.DetallesCompra
                .Where(d => d.CompraId == compraId)
                .Sum(d => d.PrecioParcial);

            contexto.SaveChanges();
        }

        private static void ValidarDatos(Compra compra)
        {
            if (compra.ProveedorId <= 0)
                throw new ArgumentException("Debe seleccionar un proveedor.");
        }

        private static void ValidarDetalle(DetalleCompra detalle)
        {
            if (detalle.MaterialId <= 0)
                throw new ArgumentException("Debe seleccionar un material.");

            if (detalle.Cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero.");

            if (detalle.PrecioParcial < 0)
                throw new ArgumentException("El precio parcial no puede ser negativo.");
        }
    }
}

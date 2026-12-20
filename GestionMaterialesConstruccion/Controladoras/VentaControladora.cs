using GestionMaterialesConstruccion.Datos;
using GestionMaterialesConstruccion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GestionMaterialesConstruccion.Controladoras
{
    /// <summary>
    /// R07 - Gestionar Ventas (requerimiento "CORE" de la 2da iteración).
    /// Cada línea de Detalle de Venta confirmada DESCUENTA stock del material
    /// asociado (regla de negocio inversa a la de Compras), y no se permite
    /// vender más unidades de las que hay en stock. El precio total de la venta
    /// se recalcula como la suma de sus detalles.
    /// </summary>
    public class VentaControladora
    {
        public List<Venta> ObtenerTodas()
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            return contexto.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Material)
                .OrderByDescending(v => v.Fecha)
                .ToList();
        }

        public Venta ObtenerPorId(int id)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            return contexto.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Material)
                .FirstOrDefault(v => v.Id == id);
        }

        public void Agregar(Venta venta)
        {
            ValidarDatos(venta);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            if (!contexto.Clientes.Any(c => c.Id == venta.ClienteId))
                throw new InvalidOperationException("Debe seleccionar un cliente válido.");

            // El código se genera automáticamente (VEN-0001, VEN-0002, ...).
            venta.Codigo = GeneradorCodigo.Siguiente("VEN", contexto.Ventas.Select(v => v.Codigo).ToList());
            venta.PrecioTotal = 0;
            contexto.Ventas.Add(venta);
            contexto.SaveChanges();
        }

        public void Modificar(Venta venta)
        {
            ValidarDatos(venta);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Ventas.Find(venta.Id);
            if (existente == null)
                throw new InvalidOperationException("La venta seleccionada ya no existe.");

            // El código es automático y no se modifica.
            existente.Fecha = venta.Fecha;
            existente.Detalle = venta.Detalle;
            existente.ClienteId = venta.ClienteId;

            contexto.SaveChanges();
        }

        public void Eliminar(int id)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.Ventas
                .Include(v => v.Detalles)
                .FirstOrDefault(v => v.Id == id);

            if (existente == null)
                throw new InvalidOperationException("La venta seleccionada ya no existe.");

            // Al eliminar la venta se devuelve al stock lo que cada línea había descontado.
            foreach (var detalle in existente.Detalles)
            {
                var material = contexto.Materiales.Find(detalle.MaterialId);
                if (material != null)
                    material.Cantidad += detalle.Cantidad;
            }

            contexto.Ventas.Remove(existente);
            contexto.SaveChanges();
        }

        public void AgregarDetalle(int ventaId, DetalleVenta detalle)
        {
            ValidarDetalle(detalle);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            var venta = contexto.Ventas.Find(ventaId);
            if (venta == null)
                throw new InvalidOperationException("La venta seleccionada ya no existe.");

            var material = contexto.Materiales.Find(detalle.MaterialId);
            if (material == null)
                throw new InvalidOperationException("Debe seleccionar un material válido.");

            // El código del detalle se genera automáticamente (DV-0001, DV-0002, ...).
            detalle.Codigo = GeneradorCodigo.Siguiente("DV", contexto.DetallesVenta.Select(d => d.Codigo).ToList());

            // Regla de negocio: no se puede vender más de lo que hay en stock.
            if (material.Cantidad < detalle.Cantidad)
                throw new InvalidOperationException(
                    $"Stock insuficiente de '{material.Nombre}'. Disponible: {material.Cantidad}, solicitado: {detalle.Cantidad}.");

            detalle.VentaId = ventaId;
            contexto.DetallesVenta.Add(detalle);

            // Regla de negocio: la venta a un cliente descuenta stock del material.
            material.Cantidad -= detalle.Cantidad;

            contexto.SaveChanges();
            RecalcularTotal(contexto, ventaId);
        }

        public void ModificarDetalle(DetalleVenta detalle)
        {
            ValidarDetalle(detalle);

            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.DetallesVenta.Find(detalle.Id);
            if (existente == null)
                throw new InvalidOperationException("El detalle seleccionado ya no existe.");

            // Se devuelve al stock lo que la línea anterior había descontado...
            var materialAnterior = contexto.Materiales.Find(existente.MaterialId);
            if (materialAnterior != null)
                materialAnterior.Cantidad += existente.Cantidad;

            var materialNuevo = contexto.Materiales.Find(detalle.MaterialId);
            if (materialNuevo == null)
                throw new InvalidOperationException("Debe seleccionar un material válido.");

            // ...y se vuelve a validar el stock contra la cantidad nueva.
            if (materialNuevo.Cantidad < detalle.Cantidad)
                throw new InvalidOperationException(
                    $"Stock insuficiente de '{materialNuevo.Nombre}'. Disponible: {materialNuevo.Cantidad}, solicitado: {detalle.Cantidad}.");

            materialNuevo.Cantidad -= detalle.Cantidad;

            // El código es automático y no se modifica.
            existente.MaterialId = detalle.MaterialId;
            existente.Cantidad = detalle.Cantidad;
            existente.PrecioParcial = detalle.PrecioParcial;

            contexto.SaveChanges();
            RecalcularTotal(contexto, existente.VentaId);
        }

        public void EliminarDetalle(int detalleId)
        {
            using var contexto = ConexionBD.Instancia.CrearContexto();
            var existente = contexto.DetallesVenta.Find(detalleId);
            if (existente == null)
                throw new InvalidOperationException("El detalle seleccionado ya no existe.");

            // Al quitar la línea se devuelve al stock lo que había descontado.
            var material = contexto.Materiales.Find(existente.MaterialId);
            if (material != null)
                material.Cantidad += existente.Cantidad;

            int ventaId = existente.VentaId;
            contexto.DetallesVenta.Remove(existente);
            contexto.SaveChanges();
            RecalcularTotal(contexto, ventaId);
        }

        private static void RecalcularTotal(AppDbContext contexto, int ventaId)
        {
            var venta = contexto.Ventas.Find(ventaId);
            if (venta == null) return;

            venta.PrecioTotal = contexto.DetallesVenta
                .Where(d => d.VentaId == ventaId)
                .Sum(d => d.PrecioParcial);

            contexto.SaveChanges();
        }

        private static void ValidarDatos(Venta venta)
        {
            if (venta.ClienteId <= 0)
                throw new ArgumentException("Debe seleccionar un cliente.");
        }

        private static void ValidarDetalle(DetalleVenta detalle)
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

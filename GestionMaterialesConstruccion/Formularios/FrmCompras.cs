using GestionMaterialesConstruccion.Controladoras;
using GestionMaterialesConstruccion.Modelos;

namespace GestionMaterialesConstruccion.Formularios
{
    /// <summary>
    /// R03 - Gestionar Compra (requerimiento "CORE"). El código es automático (COM-0001, ...).
    /// </summary>
    public partial class FrmCompras : Form
    {
        private readonly CompraControladora controladora = new();
        private readonly ProveedorControladora controladoraProveedores = new();
        private List<Compra> compras = new();
        private Compra compraSeleccionada;

        public FrmCompras()
        {
            InitializeComponent();
            TemaVisual.Aplicar(this);
            CargarProveedores();
            CargarLista();
        }

        private void CargarProveedores()
        {
            var proveedores = controladoraProveedores.ObtenerTodos();
            cmbProveedor.DataSource = proveedores;
            cmbProveedor.DisplayMember = nameof(Proveedor.NombreCompleto);
            cmbProveedor.ValueMember = nameof(Proveedor.Id);
        }

        private void CargarLista()
        {
            compras = controladora.ObtenerTodas();
            AplicarFiltro();
            LimpiarFormulario();
        }

        private void AplicarFiltro()
        {
            string texto = txtBuscar.Text.Trim();
            var filtradas = string.IsNullOrEmpty(texto)
                ? compras
                : compras.Where(c => c.ToString().Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();

            lstCompras.DataSource = null;
            lstCompras.DataSource = filtradas;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void lstCompras_SelectedIndexChanged(object sender, EventArgs e)
        {
            compraSeleccionada = lstCompras.SelectedItem as Compra;
            if (compraSeleccionada == null) return;

            dtpFecha.Value = compraSeleccionada.Fecha;
            txtDetalle.Text = compraSeleccionada.Detalle;
            cmbProveedor.SelectedValue = compraSeleccionada.ProveedorId;
            txtPrecioTotal.Text = compraSeleccionada.PrecioTotal.ToString("C");
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                var compra = new Compra
                {
                    Fecha = dtpFecha.Value,
                    Detalle = txtDetalle.Text.Trim(),
                    ProveedorId = (cmbProveedor.SelectedItem as Proveedor)?.Id ?? 0
                };

                controladora.Agregar(compra);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (compraSeleccionada == null)
            {
                lblMensaje.Text = "Debe seleccionar una compra de la lista.";
                return;
            }

            try
            {
                compraSeleccionada.Fecha = dtpFecha.Value;
                compraSeleccionada.Detalle = txtDetalle.Text.Trim();
                compraSeleccionada.ProveedorId = (cmbProveedor.SelectedItem as Proveedor)?.Id ?? 0;

                controladora.Modificar(compraSeleccionada);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (compraSeleccionada == null)
            {
                lblMensaje.Text = "Debe seleccionar una compra de la lista.";
                return;
            }

            try
            {
                controladora.Eliminar(compraSeleccionada.Id);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnDetalle_Click(object sender, EventArgs e)
        {
            if (compraSeleccionada == null)
            {
                lblMensaje.Text = "Debe seleccionar una compra de la lista.";
                return;
            }

            using var frm = new FrmDetalleCompra(compraSeleccionada.Id);
            frm.ShowDialog();
            CargarLista();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LimpiarFormulario()
        {
            compraSeleccionada = null;
            lstCompras.ClearSelected();
            dtpFecha.Value = DateTime.Now;
            txtDetalle.Clear();
            if (cmbProveedor.Items.Count > 0)
                cmbProveedor.SelectedIndex = -1;
            txtPrecioTotal.Clear();
            lblMensaje.Text = string.Empty;
        }
    }
}

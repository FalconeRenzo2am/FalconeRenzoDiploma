using GestionMaterialesConstruccion.Controladoras;
using GestionMaterialesConstruccion.Modelos;

namespace GestionMaterialesConstruccion.Formularios
{
    /// <summary>
    /// R07 - Gestionar Ventas (requerimiento "CORE"). El código es automático (VEN-0001, ...).
    /// </summary>
    public partial class FrmVentas : Form
    {
        private readonly VentaControladora controladora = new();
        private readonly ClienteControladora controladoraClientes = new();
        private List<Venta> ventas = new();
        private Venta ventaSeleccionada;

        public FrmVentas()
        {
            InitializeComponent();
            TemaVisual.Aplicar(this);
            CargarClientes();
            CargarLista();
        }

        private void CargarClientes()
        {
            var clientes = controladoraClientes.ObtenerTodos();
            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = nameof(Cliente.NombreCompleto);
            cmbCliente.ValueMember = nameof(Cliente.Id);
        }

        private void CargarLista()
        {
            ventas = controladora.ObtenerTodas();
            AplicarFiltro();
            LimpiarFormulario();
        }

        private void AplicarFiltro()
        {
            string texto = txtBuscar.Text.Trim();
            var filtradas = string.IsNullOrEmpty(texto)
                ? ventas
                : ventas.Where(v => v.ToString().Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();

            lstVentas.DataSource = null;
            lstVentas.DataSource = filtradas;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void lstVentas_SelectedIndexChanged(object sender, EventArgs e)
        {
            ventaSeleccionada = lstVentas.SelectedItem as Venta;
            if (ventaSeleccionada == null) return;

            dtpFecha.Value = ventaSeleccionada.Fecha;
            txtDetalle.Text = ventaSeleccionada.Detalle;
            cmbCliente.SelectedValue = ventaSeleccionada.ClienteId;
            txtPrecioTotal.Text = ventaSeleccionada.PrecioTotal.ToString("C");
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                var venta = new Venta
                {
                    Fecha = dtpFecha.Value,
                    Detalle = txtDetalle.Text.Trim(),
                    ClienteId = (cmbCliente.SelectedItem as Cliente)?.Id ?? 0
                };

                controladora.Agregar(venta);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (ventaSeleccionada == null)
            {
                lblMensaje.Text = "Debe seleccionar una venta de la lista.";
                return;
            }

            try
            {
                ventaSeleccionada.Fecha = dtpFecha.Value;
                ventaSeleccionada.Detalle = txtDetalle.Text.Trim();
                ventaSeleccionada.ClienteId = (cmbCliente.SelectedItem as Cliente)?.Id ?? 0;

                controladora.Modificar(ventaSeleccionada);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (ventaSeleccionada == null)
            {
                lblMensaje.Text = "Debe seleccionar una venta de la lista.";
                return;
            }

            try
            {
                controladora.Eliminar(ventaSeleccionada.Id);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnDetalle_Click(object sender, EventArgs e)
        {
            if (ventaSeleccionada == null)
            {
                lblMensaje.Text = "Debe seleccionar una venta de la lista.";
                return;
            }

            using var frm = new FrmDetalleVenta(ventaSeleccionada.Id);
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
            ventaSeleccionada = null;
            lstVentas.ClearSelected();
            dtpFecha.Value = DateTime.Now;
            txtDetalle.Clear();
            if (cmbCliente.Items.Count > 0)
                cmbCliente.SelectedIndex = -1;
            txtPrecioTotal.Clear();
            lblMensaje.Text = string.Empty;
        }
    }
}

using GestionMaterialesConstruccion.Controladoras;
using GestionMaterialesConstruccion.Modelos;

namespace GestionMaterialesConstruccion.Formularios
{
    /// <summary>
    /// R06 - Gestionar Clientes.
    /// </summary>
    public partial class FrmClientes : Form
    {
        private readonly ClienteControladora controladora = new();
        private List<Cliente> clientes = new();
        private Cliente clienteSeleccionado;

        public FrmClientes()
        {
            InitializeComponent();
            CargarLista();
        }

        private void CargarLista()
        {
            clientes = controladora.ObtenerTodos();
            lstClientes.DataSource = null;
            lstClientes.DataSource = clientes;
            LimpiarFormulario();
        }

        private void lstClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            clienteSeleccionado = lstClientes.SelectedItem as Cliente;
            if (clienteSeleccionado == null) return;

            txtNombre.Text = clienteSeleccionado.Nombre;
            txtApellido.Text = clienteSeleccionado.Apellido;
            txtDni.Text = clienteSeleccionado.Dni;
            txtCodigo.Text = clienteSeleccionado.Codigo;
            txtTelefono.Text = clienteSeleccionado.Telefono;
            txtEmail.Text = clienteSeleccionado.Email;
            txtDireccion.Text = clienteSeleccionado.Direccion;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                var cliente = new Cliente
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Dni = txtDni.Text.Trim(),
                    Codigo = txtCodigo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim()
                };

                controladora.Agregar(cliente);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionado == null)
            {
                lblMensaje.Text = "Debe seleccionar un cliente de la lista.";
                return;
            }

            try
            {
                clienteSeleccionado.Nombre = txtNombre.Text.Trim();
                clienteSeleccionado.Apellido = txtApellido.Text.Trim();
                clienteSeleccionado.Dni = txtDni.Text.Trim();
                clienteSeleccionado.Codigo = txtCodigo.Text.Trim();
                clienteSeleccionado.Telefono = txtTelefono.Text.Trim();
                clienteSeleccionado.Email = txtEmail.Text.Trim();
                clienteSeleccionado.Direccion = txtDireccion.Text.Trim();

                controladora.Modificar(clienteSeleccionado);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (clienteSeleccionado == null)
            {
                lblMensaje.Text = "Debe seleccionar un cliente de la lista.";
                return;
            }

            try
            {
                controladora.Eliminar(clienteSeleccionado.Id);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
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
            clienteSeleccionado = null;
            lstClientes.ClearSelected();
            txtNombre.Clear();
            txtApellido.Clear();
            txtDni.Clear();
            txtCodigo.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            lblMensaje.Text = string.Empty;
        }
    }
}

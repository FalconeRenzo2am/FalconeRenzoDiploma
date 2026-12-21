using GestionMaterialesConstruccion.Controladoras;
using GestionMaterialesConstruccion.Modelos;

namespace GestionMaterialesConstruccion.Formularios
{
    /// <summary>
    /// R04 - Registrar Empleados. El rol NO se asigna acá: solo se muestra a modo
    /// informativo. La asignación de rol se hace desde "Gestionar Roles".
    /// </summary>
    public partial class FrmEmpleados : Form
    {
        private readonly EmpleadoControladora controladora = new();
        private List<Empleado> empleados = new();
        private Empleado empleadoSeleccionado;

        public FrmEmpleados()
        {
            InitializeComponent();
            TemaVisual.Aplicar(this);
            btnCrearRol.Enabled = SesionActual.TienePermiso(PermisosSistema.GestionRoles);
            CargarLista();
        }

        private void CargarLista()
        {
            empleados = controladora.ObtenerTodos();
            AplicarFiltro();
            LimpiarFormulario();
        }

        private void AplicarFiltro()
        {
            string texto = txtBuscar.Text.Trim();
            var filtrados = string.IsNullOrEmpty(texto)
                ? empleados
                : empleados.Where(e => e.ToString().Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();

            lstEmpleados.DataSource = null;
            lstEmpleados.DataSource = filtrados;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void txtSoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo permite dígitos y teclas de control (como Backspace).
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void lstEmpleados_SelectedIndexChanged(object sender, EventArgs e)
        {
            empleadoSeleccionado = lstEmpleados.SelectedItem as Empleado;
            if (empleadoSeleccionado == null) return;

            txtNombre.Text = empleadoSeleccionado.Nombre;
            txtApellido.Text = empleadoSeleccionado.Apellido;
            txtDni.Text = empleadoSeleccionado.Dni;
            txtLegajo.Text = empleadoSeleccionado.Legajo;
            txtEmail.Text = empleadoSeleccionado.Email;
            txtContrasenia.Text = empleadoSeleccionado.Contrasenia;
            lblRolValor.Text = empleadoSeleccionado.Rol?.Nombre ?? "Rol no asignado";
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                var empleado = new Empleado
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Dni = txtDni.Text.Trim(),
                    Legajo = txtLegajo.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Contrasenia = txtContrasenia.Text
                };

                controladora.Agregar(empleado);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (empleadoSeleccionado == null)
            {
                lblMensaje.Text = "Debe seleccionar un empleado de la lista.";
                return;
            }

            try
            {
                empleadoSeleccionado.Nombre = txtNombre.Text.Trim();
                empleadoSeleccionado.Apellido = txtApellido.Text.Trim();
                empleadoSeleccionado.Dni = txtDni.Text.Trim();
                empleadoSeleccionado.Legajo = txtLegajo.Text.Trim();
                empleadoSeleccionado.Email = txtEmail.Text.Trim();
                empleadoSeleccionado.Contrasenia = txtContrasenia.Text;

                controladora.Modificar(empleadoSeleccionado);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (empleadoSeleccionado == null)
            {
                lblMensaje.Text = "Debe seleccionar un empleado de la lista.";
                return;
            }

            try
            {
                controladora.Eliminar(empleadoSeleccionado.Id);
                CargarLista();
            }
            catch (Exception ex)
            {
                lblMensaje.Text = ex.Message;
            }
        }

        private void btnCrearRol_Click(object sender, EventArgs e)
        {
            using var frm = new FrmRoles();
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
            empleadoSeleccionado = null;
            lstEmpleados.ClearSelected();
            txtNombre.Clear();
            txtApellido.Clear();
            txtDni.Clear();
            txtLegajo.Clear();
            txtEmail.Clear();
            txtContrasenia.Clear();
            lblRolValor.Text = "Rol no asignado";
            lblMensaje.Text = string.Empty;
        }
    }
}

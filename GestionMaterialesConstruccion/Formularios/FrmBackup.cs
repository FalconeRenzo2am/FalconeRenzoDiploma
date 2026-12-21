using GestionMaterialesConstruccion.Controladoras;

namespace GestionMaterialesConstruccion.Formularios
{
    /// <summary>
    /// Gestión de Copias de Seguridad. Permite elegir qué gestiones respaldar (o todas),
    /// genera un archivo nuevo con fecha y hora en la carpeta asignada, y restaura la base
    /// a partir de una copia existente. Todo desde la propia aplicación.
    /// </summary>
    public partial class FrmBackup : Form
    {
        private readonly BackupControladora controladora = new();

        public FrmBackup()
        {
            InitializeComponent();
            TemaVisual.Aplicar(this);
            CargarGestiones();
            MostrarCarpetaAsignada();
        }

        private void CargarGestiones()
        {
            clbGestiones.Items.Clear();
            foreach (var gestion in controladora.ObtenerGestionesDisponibles())
                clbGestiones.Items.Add(gestion, true); // todas tildadas por defecto
        }

        private void MostrarCarpetaAsignada()
        {
            txtCarpeta.Text = controladora.ObtenerCarpetaAsignada();
            lblMensaje.ForeColor = Color.Gray;
            lblMensaje.Text = "Cada copia genera un archivo nuevo (con fecha y hora) en la carpeta asignada.";
        }

        private List<string> ObtenerSeleccionadas()
        {
            return clbGestiones.CheckedItems.Cast<string>().ToList();
        }

        private void btnCambiarCarpeta_Click(object sender, EventArgs e)
        {
            using var dialogo = new FolderBrowserDialog
            {
                Description = "Elegí la carpeta donde se guardarán las copias de seguridad",
                UseDescriptionForTitle = true
            };

            string actual = controladora.ObtenerCarpetaAsignada();
            if (Directory.Exists(actual))
                dialogo.SelectedPath = actual;

            if (dialogo.ShowDialog() != DialogResult.OK) return;

            try
            {
                controladora.AsignarCarpeta(dialogo.SelectedPath);
                txtCarpeta.Text = controladora.ObtenerCarpetaAsignada();
                lblMensaje.ForeColor = Color.Green;
                lblMensaje.Text = "Carpeta asignada actualizada.";
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            var seleccionadas = ObtenerSeleccionadas();
            if (seleccionadas.Count == 0)
            {
                MostrarError("Tildá al menos una gestión, o usá 'Copiar todas las gestiones'.");
                return;
            }

            GenerarCopia(seleccionadas);
        }

        private void btnCopiarTodas_Click(object sender, EventArgs e)
        {
            // Tilda todas en la lista (feedback visual) y copia todo.
            for (int i = 0; i < clbGestiones.Items.Count; i++)
                clbGestiones.SetItemChecked(i, true);

            GenerarCopia(controladora.ObtenerGestionesDisponibles());
        }

        private void GenerarCopia(List<string> gestiones)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                string ruta = controladora.CrearCopia(gestiones);
                lblMensaje.ForeColor = Color.Green;
                lblMensaje.Text = $"Copia generada correctamente en:\n{ruta}";
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo generar la copia.\n" + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            using var dialogo = new OpenFileDialog
            {
                Title = "Seleccioná la copia de seguridad a restaurar",
                Filter = "Copia de seguridad (*.json)|*.json|Todos los archivos (*.*)|*.*"
            };

            string carpeta = controladora.ObtenerCarpetaAsignada();
            if (Directory.Exists(carpeta))
                dialogo.InitialDirectory = carpeta;

            if (dialogo.ShowDialog() != DialogResult.OK) return;

            var confirmacion = MessageBox.Show(
                "Restaurar reemplazará los datos actuales de las gestiones incluidas en la copia " +
                "por los del archivo seleccionado. Esta acción no se puede deshacer.\n\n¿Querés continuar?",
                "Confirmar restauración",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion != DialogResult.Yes) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                controladora.RestaurarCopia(dialogo.FileName);
                lblMensaje.ForeColor = Color.Green;
                lblMensaje.Text = "Base de datos restaurada correctamente desde la copia seleccionada.";
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo restaurar la copia.\n" + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.ForeColor = Color.Red;
            lblMensaje.Text = mensaje;
        }
    }
}

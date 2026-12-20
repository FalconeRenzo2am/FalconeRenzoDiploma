namespace GestionMaterialesConstruccion.Formularios
{
    partial class FrmVentas
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.TextBox txtDetalle;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cmbCliente;
        private System.Windows.Forms.Label lblPrecioTotal;
        private System.Windows.Forms.TextBox txtPrecioTotal;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.ListBox lstVentas;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnDetalle;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Label lblMensaje;

        private void InitializeComponent()
        {
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblDetalle = new System.Windows.Forms.Label();
            txtDetalle = new System.Windows.Forms.TextBox();
            lblCliente = new System.Windows.Forms.Label();
            cmbCliente = new System.Windows.Forms.ComboBox();
            lblPrecioTotal = new System.Windows.Forms.Label();
            txtPrecioTotal = new System.Windows.Forms.TextBox();
            txtBuscar = new System.Windows.Forms.TextBox();
            lstVentas = new System.Windows.Forms.ListBox();
            btnAceptar = new System.Windows.Forms.Button();
            btnModificar = new System.Windows.Forms.Button();
            btnEliminar = new System.Windows.Forms.Button();
            btnCancelar = new System.Windows.Forms.Button();
            btnDetalle = new System.Windows.Forms.Button();
            btnVolver = new System.Windows.Forms.Button();
            lblMensaje = new System.Windows.Forms.Label();
            SuspendLayout();
            //
            // lblFecha
            //
            lblFecha.Location = new System.Drawing.Point(20, 20);
            lblFecha.Size = new System.Drawing.Size(90, 23);
            lblFecha.Text = "Fecha";
            //
            // dtpFecha
            //
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpFecha.Location = new System.Drawing.Point(120, 17);
            dtpFecha.Size = new System.Drawing.Size(200, 23);
            //
            // lblDetalle
            //
            lblDetalle.Location = new System.Drawing.Point(20, 55);
            lblDetalle.Size = new System.Drawing.Size(90, 23);
            lblDetalle.Text = "Detalle";
            //
            // txtDetalle
            //
            txtDetalle.Location = new System.Drawing.Point(120, 52);
            txtDetalle.Size = new System.Drawing.Size(200, 23);
            //
            // lblCliente
            //
            lblCliente.Location = new System.Drawing.Point(20, 90);
            lblCliente.Size = new System.Drawing.Size(90, 23);
            lblCliente.Text = "Cliente";
            //
            // cmbCliente
            //
            cmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCliente.Location = new System.Drawing.Point(120, 87);
            cmbCliente.Size = new System.Drawing.Size(200, 23);
            //
            // lblPrecioTotal
            //
            lblPrecioTotal.Location = new System.Drawing.Point(20, 125);
            lblPrecioTotal.Size = new System.Drawing.Size(90, 23);
            lblPrecioTotal.Text = "Precio Total";
            //
            // txtPrecioTotal
            //
            txtPrecioTotal.Enabled = false;
            txtPrecioTotal.Location = new System.Drawing.Point(120, 122);
            txtPrecioTotal.Size = new System.Drawing.Size(200, 23);
            //
            // txtBuscar
            //
            txtBuscar.Location = new System.Drawing.Point(360, 17);
            txtBuscar.Size = new System.Drawing.Size(320, 23);
            txtBuscar.PlaceholderText = "Buscar...";
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            //
            // lstVentas
            //
            lstVentas.ItemHeight = 15;
            lstVentas.Location = new System.Drawing.Point(360, 48);
            lstVentas.Size = new System.Drawing.Size(320, 168);
            lstVentas.SelectedIndexChanged += lstVentas_SelectedIndexChanged;
            //
            // btnAceptar
            //
            btnAceptar.Location = new System.Drawing.Point(20, 240);
            btnAceptar.Size = new System.Drawing.Size(90, 30);
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            //
            // btnModificar
            //
            btnModificar.Location = new System.Drawing.Point(120, 240);
            btnModificar.Size = new System.Drawing.Size(90, 30);
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            //
            // btnEliminar
            //
            btnEliminar.Location = new System.Drawing.Point(220, 240);
            btnEliminar.Size = new System.Drawing.Size(90, 30);
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            //
            // btnCancelar
            //
            btnCancelar.Location = new System.Drawing.Point(320, 240);
            btnCancelar.Size = new System.Drawing.Size(90, 30);
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            //
            // btnDetalle
            //
            btnDetalle.Location = new System.Drawing.Point(416, 240);
            btnDetalle.Size = new System.Drawing.Size(160, 30);
            btnDetalle.Text = "Detalle de Venta...";
            btnDetalle.UseVisualStyleBackColor = true;
            btnDetalle.Click += btnDetalle_Click;
            //
            // btnVolver
            //
            btnVolver.Location = new System.Drawing.Point(20, 280);
            btnVolver.Size = new System.Drawing.Size(100, 30);
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            //
            // lblMensaje
            //
            lblMensaje.ForeColor = System.Drawing.Color.Red;
            lblMensaje.Location = new System.Drawing.Point(20, 320);
            lblMensaje.Size = new System.Drawing.Size(660, 40);
            //
            // FrmVentas
            //
            ClientSize = new System.Drawing.Size(700, 400);
            Controls.Add(lblFecha);
            Controls.Add(dtpFecha);
            Controls.Add(lblDetalle);
            Controls.Add(txtDetalle);
            Controls.Add(lblCliente);
            Controls.Add(cmbCliente);
            Controls.Add(lblPrecioTotal);
            Controls.Add(txtPrecioTotal);
            Controls.Add(txtBuscar);
            Controls.Add(lstVentas);
            Controls.Add(btnAceptar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnCancelar);
            Controls.Add(btnDetalle);
            Controls.Add(btnVolver);
            Controls.Add(lblMensaje);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmVentas";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Gestionar Ventas";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

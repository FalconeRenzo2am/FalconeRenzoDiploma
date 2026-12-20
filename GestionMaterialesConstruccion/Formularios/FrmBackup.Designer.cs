namespace GestionMaterialesConstruccion.Formularios
{
    partial class FrmBackup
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

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblCarpeta;
        private System.Windows.Forms.TextBox txtCarpeta;
        private System.Windows.Forms.Button btnCambiarCarpeta;
        private System.Windows.Forms.Label lblGestiones;
        private System.Windows.Forms.CheckedListBox clbGestiones;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCopiarTodas;
        private System.Windows.Forms.Button btnRestaurar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.Label lblMensaje;

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblCarpeta = new System.Windows.Forms.Label();
            this.txtCarpeta = new System.Windows.Forms.TextBox();
            this.btnCambiarCarpeta = new System.Windows.Forms.Button();
            this.lblGestiones = new System.Windows.Forms.Label();
            this.clbGestiones = new System.Windows.Forms.CheckedListBox();
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCopiarTodas = new System.Windows.Forms.Button();
            this.btnRestaurar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 20);
            this.lblTitulo.Size = new System.Drawing.Size(560, 25);
            this.lblTitulo.Text = "Copias de seguridad";
            //
            // lblCarpeta
            //
            this.lblCarpeta.Location = new System.Drawing.Point(20, 60);
            this.lblCarpeta.Size = new System.Drawing.Size(110, 23);
            this.lblCarpeta.Text = "Carpeta asignada:";
            //
            // txtCarpeta
            //
            this.txtCarpeta.Location = new System.Drawing.Point(135, 57);
            this.txtCarpeta.ReadOnly = true;
            this.txtCarpeta.Size = new System.Drawing.Size(315, 23);
            //
            // btnCambiarCarpeta
            //
            this.btnCambiarCarpeta.Location = new System.Drawing.Point(460, 56);
            this.btnCambiarCarpeta.Size = new System.Drawing.Size(140, 26);
            this.btnCambiarCarpeta.Text = "Cambiar carpeta...";
            this.btnCambiarCarpeta.UseVisualStyleBackColor = true;
            this.btnCambiarCarpeta.Click += new System.EventHandler(this.btnCambiarCarpeta_Click);
            //
            // lblGestiones
            //
            this.lblGestiones.Location = new System.Drawing.Point(20, 100);
            this.lblGestiones.Size = new System.Drawing.Size(400, 23);
            this.lblGestiones.Text = "Gestiones a incluir en la copia (tildá las que quieras):";
            //
            // clbGestiones
            //
            this.clbGestiones.CheckOnClick = true;
            this.clbGestiones.IntegralHeight = false;
            this.clbGestiones.Location = new System.Drawing.Point(20, 125);
            this.clbGestiones.Size = new System.Drawing.Size(300, 160);
            //
            // btnAceptar
            //
            this.btnAceptar.Location = new System.Drawing.Point(350, 125);
            this.btnAceptar.Size = new System.Drawing.Size(250, 35);
            this.btnAceptar.Text = "Aceptar (copiar seleccionadas)";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            //
            // btnCopiarTodas
            //
            this.btnCopiarTodas.Location = new System.Drawing.Point(350, 170);
            this.btnCopiarTodas.Size = new System.Drawing.Size(250, 35);
            this.btnCopiarTodas.Text = "Copiar todas las gestiones";
            this.btnCopiarTodas.UseVisualStyleBackColor = true;
            this.btnCopiarTodas.Click += new System.EventHandler(this.btnCopiarTodas_Click);
            //
            // btnRestaurar
            //
            this.btnRestaurar.Location = new System.Drawing.Point(350, 215);
            this.btnRestaurar.Size = new System.Drawing.Size(250, 35);
            this.btnRestaurar.Text = "Restaurar desde una copia...";
            this.btnRestaurar.UseVisualStyleBackColor = true;
            this.btnRestaurar.Click += new System.EventHandler(this.btnRestaurar_Click);
            //
            // btnVolver
            //
            this.btnVolver.Location = new System.Drawing.Point(20, 305);
            this.btnVolver.Size = new System.Drawing.Size(100, 30);
            this.btnVolver.Text = "Volver";
            this.btnVolver.UseVisualStyleBackColor = true;
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            //
            // lblMensaje
            //
            this.lblMensaje.ForeColor = System.Drawing.Color.Gray;
            this.lblMensaje.Location = new System.Drawing.Point(140, 300);
            this.lblMensaje.Size = new System.Drawing.Size(460, 45);
            //
            // FrmBackup
            //
            this.ClientSize = new System.Drawing.Size(620, 360);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblCarpeta);
            this.Controls.Add(this.txtCarpeta);
            this.Controls.Add(this.btnCambiarCarpeta);
            this.Controls.Add(this.lblGestiones);
            this.Controls.Add(this.clbGestiones);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.btnCopiarTodas);
            this.Controls.Add(this.btnRestaurar);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.lblMensaje);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmBackup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Copias de Seguridad";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

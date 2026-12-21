using System.Drawing;
using System.Windows.Forms;

namespace GestionMaterialesConstruccion.Formularios
{
    /// <summary>
    /// Tema visual centralizado de la aplicación. Se aplica en tiempo de ejecución
    /// sobre cada formulario (desde su constructor) para darle un aspecto moderno y
    /// consistente sin modificar el diseño generado por el diseñador.
    /// </summary>
    public static class TemaVisual
    {
        // Paleta corporativa (mismo azul usado en la documentación)
        public static readonly Color Primario = Color.FromArgb(46, 84, 150);     // 2E5496
        public static readonly Color PrimarioOscuro = Color.FromArgb(31, 56, 100); // 1F3864
        public static readonly Color Peligro = Color.FromArgb(192, 57, 43);      // C0392B
        public static readonly Color PeligroOscuro = Color.FromArgb(169, 50, 38);
        public static readonly Color Neutro = Color.FromArgb(107, 114, 128);     // gris
        public static readonly Color NeutroOscuro = Color.FromArgb(75, 85, 99);
        public static readonly Color Superficie = Color.FromArgb(244, 246, 251); // F4F6FB
        public static readonly Color Texto = Color.FromArgb(44, 62, 80);         // 2C3E50
        public static readonly Color Borde = Color.FromArgb(199, 208, 224);
        public static readonly Color FilaAlterna = Color.FromArgb(238, 242, 249);

        public static void Aplicar(Form form)
        {
            try
            {
                form.BackColor = Superficie;
                form.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular);
                bool esMenu = form.Name == "FrmPrincipal";
                EstilizarControles(form.Controls, esMenu);
            }
            catch (System.Exception ex)
            {
                try
                {
                    var ruta = System.IO.Path.Combine(System.AppContext.BaseDirectory, "tema_error.txt");
                    System.IO.File.AppendAllText(ruta, System.DateTime.Now + " [" + form.Name + "] " + ex + "\r\n\r\n");
                }
                catch { }
            }
        }

        private static void EstilizarControles(Control.ControlCollection controles, bool esMenu)
        {
            foreach (Control c in controles)
            {
                switch (c)
                {
                    case Button b:
                        EstilizarBoton(b, esMenu);
                        break;
                    case TextBox t:
                        t.BorderStyle = BorderStyle.FixedSingle;
                        t.BackColor = Color.White;
                        t.ForeColor = Texto;
                        break;
                    case ComboBox cb:
                        cb.FlatStyle = FlatStyle.Flat;
                        cb.BackColor = Color.White;
                        cb.ForeColor = Texto;
                        break;
                    case CheckedListBox clb:   // debe ir ANTES de ListBox (CheckedListBox hereda de ListBox)
                        clb.BorderStyle = BorderStyle.FixedSingle;
                        clb.BackColor = Color.White;
                        clb.ForeColor = Texto;
                        break;
                    case ListBox lb:
                        lb.BorderStyle = BorderStyle.FixedSingle;
                        lb.BackColor = Color.White;
                        lb.ForeColor = Texto;
                        break;
                    case DataGridView dgv:
                        EstilizarGrilla(dgv);
                        break;
                    case Label lbl:
                        EstilizarLabel(lbl, esMenu);
                        break;
                    case Panel pnl:
                        EstilizarControles(pnl.Controls, esMenu);
                        break;
                    case GroupBox gb:
                        gb.ForeColor = Primario;
                        EstilizarControles(gb.Controls, esMenu);
                        break;
                }
            }
        }

        private static void EstilizarLabel(Label lbl, bool esMenu)
        {
            // Respeta los labels de mensaje/error (rojos).
            if (lbl.ForeColor == Color.Red) return;

            lbl.BackColor = Color.Transparent;

            if (lbl.Name.ToLower().Contains("bienvenida") || lbl.Name.ToLower().Contains("titulo"))
            {
                lbl.ForeColor = Primario;
                lbl.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            }
            else
            {
                lbl.ForeColor = Texto;
            }
        }

        private static void EstilizarBoton(Button b, bool esMenu)
        {
            string n = b.Name.ToLower();
            string txt = (b.Text ?? string.Empty).ToLower();

            Color baseCol = Primario, hover = PrimarioOscuro;
            if (n.Contains("eliminar") || txt.Contains("eliminar"))
            {
                baseCol = Peligro; hover = PeligroOscuro;
            }
            else if (n.Contains("cancelar") || n.Contains("volver") || n.Contains("cerrar") ||
                     txt.Contains("cancelar") || txt.Contains("volver") || txt.Contains("cerrar"))
            {
                baseCol = Neutro; hover = NeutroOscuro;
            }

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.FlatAppearance.MouseDownBackColor = hover;
            b.BackColor = baseCol;
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;

            if (esMenu)
            {
                // Menú principal: botones tipo barra de navegación.
                b.TextAlign = ContentAlignment.MiddleLeft;
                b.Padding = new Padding(18, 0, 0, 0);
                b.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        private static void EstilizarGrilla(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Primario;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 34;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.DefaultCellStyle.ForeColor = Texto;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 226, 248);
            dgv.DefaultCellStyle.SelectionForeColor = Texto;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = FilaAlterna;
            dgv.RowTemplate.Height = 28;
        }
    }
}

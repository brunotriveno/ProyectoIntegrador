using System;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoIntegrador.Formularios
{
    public partial class FormCodigoRecuperacion : Form
    {
        private readonly Color fondo = Color.FromArgb(18, 35, 82);
        private readonly Color tarjeta = Color.FromArgb(27, 48, 96);
        private readonly Color amarillo = Color.FromArgb(233, 198, 92);

        private readonly TextBox txtCodigo = new TextBox();

        public FormCodigoRecuperacion()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        public FormCodigoRecuperacion(string codigo) : this()
        {
            txtCodigo.Text = codigo;
        }

        private void ConstruirInterfaz()
        {
            Text = "HOMESAFE - Código de recuperación";
            ClientSize = new Size(520, 350);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = fondo;

            Panel panel = new Panel
            {
                BackColor = tarjeta,
                Bounds = new Rectangle(20, 20, 480, 310)
            };

            Controls.Add(panel);

            Label titulo = new Label
            {
                Text = "Código de recuperación",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(10, 15, 460, 45)
            };

            Label aviso = new Label
            {
                Text = "Guarda este código fuera de la computadora.\n" +
                       "Solo podrás visualizarlo en esta ventana.",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 65, 440, 55)
            };

            txtCodigo.SetBounds(20, 135, 440, 35);
            txtCodigo.ReadOnly = true;
            txtCodigo.BackColor = fondo;
            txtCodigo.ForeColor = amarillo;
            txtCodigo.Font = new Font("Consolas", 11, FontStyle.Bold);
            txtCodigo.TextAlign = HorizontalAlignment.Center;

            CheckBox chkGuardado = new CheckBox
            {
                Text = "He guardado mi código en un lugar seguro",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Bounds = new Rectangle(25, 190, 430, 30)
            };

            Button btnAceptar = new Button
            {
                Text = "Finalizar",
                BackColor = amarillo,
                ForeColor = fondo,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Bounds = new Rectangle(25, 240, 430, 42),
                Enabled = false
            };

            btnAceptar.FlatAppearance.BorderSize = 0;

            chkGuardado.CheckedChanged += (s, e) =>
                btnAceptar.Enabled = chkGuardado.Checked;

            btnAceptar.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            FormClosing += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing &&
                    !chkGuardado.Checked)
                {
                    e.Cancel = true;
                }
            };

            panel.Controls.Add(titulo);
            panel.Controls.Add(aviso);
            panel.Controls.Add(txtCodigo);
            panel.Controls.Add(chkGuardado);
            panel.Controls.Add(btnAceptar);
        }
    }
}
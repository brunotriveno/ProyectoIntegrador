using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador.Formularios
{
    public partial class FormRecuperarContrasena : Form
    {
        private readonly Color fondo = Color.FromArgb(18, 35, 82);
        private readonly Color tarjeta = Color.FromArgb(27, 48, 96);
        private readonly Color amarillo = Color.FromArgb(233, 198, 92);

        private readonly Panel panel = new Panel();

        private readonly TextBox txtUsuario = new TextBox();
        private readonly TextBox txtCodigo = new TextBox();
        private readonly TextBox txtNueva = new TextBox();
        private readonly TextBox txtConfirmar = new TextBox();

        private readonly Button btnRecuperar = new Button();

        public FormRecuperarContrasena()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        public FormRecuperarContrasena(string usuario) : this()
        {
            txtUsuario.Text = usuario;
        }

        private void ConstruirInterfaz()
        {
            Text = "HOMESAFE - Recuperar acceso";
            ClientSize = new Size(500, 630);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = fondo;

            panel.BackColor = tarjeta;
            panel.SetBounds(30, 20, 440, 590);

            Controls.Add(panel);

            Label titulo = new Label
            {
                Text = "Recuperar acceso",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 15, 400, 45)
            };

            panel.Controls.Add(titulo);

            CrearEtiqueta("Introduce tus datos de recuperación", 65);

            CrearEtiqueta("Nombre de usuario", 110);
            CrearCampo(txtUsuario, 140, false, 30);

            CrearEtiqueta("Código de recuperación", 190);
            CrearCampo(txtCodigo, 220, true, 39);

            CrearEtiqueta("Nueva contraseña", 270);
            CrearCampo(txtNueva, 300, true, 128);

            CrearEtiqueta("Confirmar nueva contraseña", 350);
            CrearCampo(txtConfirmar, 380, true, 128);

            CheckBox chkMostrar = new CheckBox
            {
                Text = "Mostrar contraseñas",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Bounds = new Rectangle(35, 425, 370, 25)
            };

            chkMostrar.CheckedChanged += (s, e) =>
            {
                txtNueva.UseSystemPasswordChar = !chkMostrar.Checked;
                txtConfirmar.UseSystemPasswordChar = !chkMostrar.Checked;
            };

            panel.Controls.Add(chkMostrar);

            btnRecuperar.Text = "Recuperar cuenta";
            btnRecuperar.SetBounds(35, 470, 370, 45);
            btnRecuperar.BackColor = amarillo;
            btnRecuperar.ForeColor = fondo;
            btnRecuperar.FlatStyle = FlatStyle.Flat;
            btnRecuperar.FlatAppearance.BorderSize = 0;
            btnRecuperar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnRecuperar.Click += Recuperar;

            panel.Controls.Add(btnRecuperar);

            Button btnCancelar = new Button
            {
                Text = "Cancelar",
                Bounds = new Rectangle(35, 530, 370, 35),
                BackColor = fondo,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };

            btnCancelar.FlatAppearance.BorderSize = 0;

            panel.Controls.Add(btnCancelar);

            AcceptButton = btnRecuperar;
            CancelButton = btnCancelar;
        }

        private void CrearEtiqueta(string texto, int y)
        {
            Label etiqueta = new Label
            {
                Text = texto,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Bounds = new Rectangle(35, y, 370, 25)
            };

            panel.Controls.Add(etiqueta);
        }

        private void CrearCampo(
            TextBox campo, int y, bool ocultar, int maximo)
        {
            campo.SetBounds(35, y, 370, 35);
            campo.BackColor = fondo;
            campo.ForeColor = Color.White;
            campo.Font = new Font("Segoe UI", 12);
            campo.BorderStyle = BorderStyle.FixedSingle;
            campo.UseSystemPasswordChar = ocultar;
            campo.MaxLength = maximo;

            panel.Controls.Add(campo);
        }

        private void Recuperar(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtCodigo.Text) ||
                string.IsNullOrEmpty(txtNueva.Text))
            {
                MostrarError("Completa todos los campos.");
                return;
            }

            if (txtNueva.Text.Length < 8)
            {
                MostrarError("La contraseña debe tener al menos 8 caracteres.");
                return;
            }

            if (txtNueva.Text != txtConfirmar.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                return;
            }

            btnRecuperar.Enabled = false;

            try
            {
                Autenticacion autenticacion = new Autenticacion();

                string nuevoCodigo = autenticacion.RecuperarContrasena(
                    txtUsuario.Text.Trim(),
                    txtCodigo.Text,
                    txtNueva.Text);

                txtCodigo.Clear();
                txtNueva.Clear();
                txtConfirmar.Clear();

                using (FormCodigoRecuperacion formulario =
                    new FormCodigoRecuperacion(nuevoCodigo))
                {
                    formulario.ShowDialog(this);
                }

                MessageBox.Show(
                    "Contraseña recuperada correctamente.",
                    "HOMESAFE",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
                txtCodigo.Clear();
                txtCodigo.Focus();
            }
            finally
            {
                btnRecuperar.Enabled = true;
            }
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "HOMESAFE - Seguridad",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
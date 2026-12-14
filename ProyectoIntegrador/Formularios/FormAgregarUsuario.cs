using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador.Formularios
{
    public partial class FormAgregarUsuario : Form
    {
        private readonly Color fondo = Color.FromArgb(18, 35, 82);
        private readonly Color tarjeta = Color.FromArgb(27, 48, 96);
        private readonly Color amarillo = Color.FromArgb(233, 198, 92);

        private readonly Panel pnlTarjeta = new Panel();

        private readonly TextBox txtActual = new TextBox();
        private readonly TextBox txtUsuario = new TextBox();
        private readonly TextBox txtContrasena = new TextBox();
        private readonly TextBox txtConfirmar = new TextBox();

        private readonly Button btnRegistrar = new Button();

        private readonly string usuarioActual = "";

        public FormAgregarUsuario()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        public FormAgregarUsuario(string usuario) : this()
        {
            usuarioActual = usuario;
        }

        private void ConstruirInterfaz()
        {
            Text = "HOMESAFE - Agregar administrador";
            ClientSize = new Size(500, 660);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = fondo;
            Font = new Font("Segoe UI", 10);

            pnlTarjeta.BackColor = tarjeta;
            pnlTarjeta.SetBounds(30, 20, 440, 620);

            Controls.Add(pnlTarjeta);

            CrearEtiqueta("Agregar administrador",
                20, 15, 400, 40, 20, true, true);

            CrearEtiqueta("Registra una segunda cuenta",
                20, 60, 400, 25, 11, false, true);

            Panel linea = new Panel
            {
                BackColor = amarillo,
                Bounds = new Rectangle(190, 100, 60, 3)
            };

            pnlTarjeta.Controls.Add(linea);

            CrearEtiqueta("Tu contraseña actual",
                35, 120, 370, 25, 11, true, false);

            ConfigurarCampo(txtActual, 150, true);

            CrearEtiqueta("Nuevo nombre de usuario",
                35, 200, 370, 25, 11, true, false);

            ConfigurarCampo(txtUsuario, 230, false);
            txtUsuario.MaxLength = 30;

            CrearEtiqueta("Nueva contraseña",
                35, 280, 370, 25, 11, true, false);

            ConfigurarCampo(txtContrasena, 310, true);

            CrearEtiqueta("Mínimo 8 caracteres. Recomendado: 15.",
                35, 345, 370, 25, 9, false, false);

            CrearEtiqueta("Confirmar nueva contraseña",
                35, 380, 370, 25, 11, true, false);

            ConfigurarCampo(txtConfirmar, 410, true);

            CheckBox chkMostrar = new CheckBox
            {
                Text = "Mostrar contraseñas",
                ForeColor = Color.White,
                Bounds = new Rectangle(35, 450, 370, 25),
                Cursor = Cursors.Hand
            };

            chkMostrar.CheckedChanged += (s, e) =>
            {
                txtActual.UseSystemPasswordChar = !chkMostrar.Checked;
                txtContrasena.UseSystemPasswordChar = !chkMostrar.Checked;
                txtConfirmar.UseSystemPasswordChar = !chkMostrar.Checked;
            };

            pnlTarjeta.Controls.Add(chkMostrar);

            btnRegistrar.Text = "Registrar administrador";
            btnRegistrar.SetBounds(35, 495, 370, 45);
            btnRegistrar.BackColor = amarillo;
            btnRegistrar.ForeColor = fondo;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.Click += RegistrarUsuario;

            pnlTarjeta.Controls.Add(btnRegistrar);

            Button btnCancelar = new Button
            {
                Text = "Cancelar",
                Bounds = new Rectangle(35, 555, 370, 38),
                BackColor = fondo,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };

            btnCancelar.FlatAppearance.BorderSize = 0;

            pnlTarjeta.Controls.Add(btnCancelar);

            AcceptButton = btnRegistrar;
            CancelButton = btnCancelar;
        }

        private void CrearEtiqueta(
            string texto, int x, int y,
            int ancho, int alto, int tamano,
            bool negrita, bool centrado)
        {
            Label etiqueta = new Label
            {
                Text = texto,
                ForeColor = Color.White,
                Bounds = new Rectangle(x, y, ancho, alto),
                Font = new Font(
                    "Segoe UI",
                    tamano,
                    negrita ? FontStyle.Bold : FontStyle.Regular),
                TextAlign = centrado
                    ? ContentAlignment.MiddleCenter
                    : ContentAlignment.MiddleLeft
            };

            pnlTarjeta.Controls.Add(etiqueta);
        }

        private void ConfigurarCampo(
            TextBox campo, int y, bool contrasena)
        {
            campo.SetBounds(35, y, 370, 35);
            campo.BackColor = fondo;
            campo.ForeColor = Color.White;
            campo.BorderStyle = BorderStyle.FixedSingle;
            campo.Font = new Font("Segoe UI", 13);
            campo.UseSystemPasswordChar = contrasena;
            campo.MaxLength = 128;

            pnlTarjeta.Controls.Add(campo);
        }

        private void RegistrarUsuario(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usuarioActual))
            {
                MostrarError("No existe una sesión válida.");
                return;
            }

            if (string.IsNullOrEmpty(txtActual.Text))
            {
                MostrarError("Introduce tu contraseña actual.");
                txtActual.Focus();
                return;
            }

            if (txtUsuario.Text.Trim().Length < 3)
            {
                MostrarError("El usuario debe tener al menos 3 caracteres.");
                txtUsuario.Focus();
                return;
            }

            if (txtContrasena.Text.Length < 8)
            {
                MostrarError("La contraseña debe tener al menos 8 caracteres.");
                txtContrasena.Focus();
                return;
            }

            if (txtContrasena.Text != txtConfirmar.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                txtConfirmar.Focus();
                return;
            }

            if (txtActual.Text == txtContrasena.Text)
            {
                MostrarError("La nueva cuenta debe utilizar otra contraseña.");
                return;
            }

            btnRegistrar.Enabled = false;

            try
            {
                Autenticacion autenticacion = new Autenticacion();

                autenticacion.RegistrarUsuarioAdicional(
                    usuarioActual,
                    txtActual.Text,
                    txtUsuario.Text.Trim(),
                    txtContrasena.Text);

                txtActual.Clear();
                txtContrasena.Clear();
                txtConfirmar.Clear();

                MessageBox.Show(
                    "Administrador registrado correctamente.",
                    "HOMESAFE",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
                txtActual.Clear();
                txtActual.Focus();
            }
            finally
            {
                btnRegistrar.Enabled = true;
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
using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador.Formularios
{
    public partial class FormConfiguracionInicial : Form
    {
        private readonly Color fondo = Color.FromArgb(18, 35, 82);
        private readonly Color tarjeta = Color.FromArgb(27, 48, 96);
        private readonly Color amarillo = Color.FromArgb(233, 198, 92);

        private readonly TextBox txtUsuario = new TextBox();
        private readonly TextBox txtContrasena = new TextBox();
        private readonly TextBox txtConfirmar = new TextBox();
        private readonly Button btnCrear = new Button();
        private readonly Panel pnlTarjeta = new Panel();

        public FormConfiguracionInicial()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            Text = "HOMESAFE - Configuración inicial";
            ClientSize = new Size(1000, 740);
            MinimumSize = new Size(550, 720);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = fondo;
            Font = new Font("Segoe UI", 10);
            AutoScroll = true;

            pnlTarjeta.Size = new Size(440, 620);
            pnlTarjeta.BackColor = tarjeta;

            Controls.Add(pnlTarjeta);

            PictureBox logo = new PictureBox
            {
                Image = Properties.Resources.LogoMishin,
                SizeMode = PictureBoxSizeMode.Zoom,
                Bounds = new Rectangle(160, 15, 120, 120)
            };

            pnlTarjeta.Controls.Add(logo);

            CrearEtiqueta(
                "Bienvenido a HOMESAFE",
                20, 140, 400, 40, 20, true, true);

            CrearEtiqueta(
                "Configura tu cuenta administrativa",
                20, 185, 400, 30, 11, false, true);

            Panel linea = new Panel
            {
                BackColor = amarillo,
                Bounds = new Rectangle(190, 225, 60, 3)
            };

            pnlTarjeta.Controls.Add(linea);

            CrearEtiqueta(
                "Nombre de usuario",
                35, 245, 370, 25, 11, true, false);

            ConfigurarCampo(txtUsuario, 275, false);
            txtUsuario.MaxLength = 30;

            CrearEtiqueta(
                "Contraseña",
                35, 325, 370, 25, 11, true, false);

            ConfigurarCampo(txtContrasena, 355, true);
            txtContrasena.MaxLength = 128;

            CrearEtiqueta(
                "Mínimo 8 caracteres. Recomendado: 15.",
                35, 392, 370, 25, 9, false, false);

            CrearEtiqueta(
                "Confirmar contraseña",
                35, 425, 370, 25, 11, true, false);

            ConfigurarCampo(txtConfirmar, 455, true);
            txtConfirmar.MaxLength = 128;

            CheckBox chkMostrar = new CheckBox
            {
                Text = "Mostrar contraseñas",
                ForeColor = Color.White,
                Bounds = new Rectangle(35, 495, 370, 25),
                Cursor = Cursors.Hand
            };

            chkMostrar.CheckedChanged += (s, e) =>
            {
                txtContrasena.UseSystemPasswordChar =
                    !chkMostrar.Checked;

                txtConfirmar.UseSystemPasswordChar =
                    !chkMostrar.Checked;
            };

            pnlTarjeta.Controls.Add(chkMostrar);

            btnCrear.Text = "Crear cuenta administrativa";
            btnCrear.Bounds = new Rectangle(35, 535, 370, 45);
            btnCrear.BackColor = amarillo;
            btnCrear.ForeColor = fondo;
            btnCrear.FlatStyle = FlatStyle.Flat;
            btnCrear.FlatAppearance.BorderSize = 0;
            btnCrear.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);
            btnCrear.Cursor = Cursors.Hand;
            btnCrear.Click += RegistrarCuenta;

            pnlTarjeta.Controls.Add(btnCrear);

            CrearEtiqueta(
                "Mishin Cine Café | HOMESAFE v1.0",
                20, 590, 400, 20, 9, false, true);

            AcceptButton = btnCrear;

            Resize += (s, e) => CentrarTarjeta();

            CentrarTarjeta();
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
            campo.Bounds = new Rectangle(35, y, 370, 35);
            campo.BackColor = fondo;
            campo.ForeColor = Color.White;
            campo.BorderStyle = BorderStyle.FixedSingle;
            campo.Font = new Font("Segoe UI", 13);
            campo.UseSystemPasswordChar = contrasena;

            pnlTarjeta.Controls.Add(campo);
        }

        private void CentrarTarjeta()
        {
            pnlTarjeta.Location = new Point(
                Math.Max(15,
                    (ClientSize.Width - pnlTarjeta.Width) / 2),
                Math.Max(15,
                    (ClientSize.Height - pnlTarjeta.Height) / 2));
        }

        private void RegistrarCuenta(object? sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (usuario.Length < 3)
            {
                MostrarError(
                    "El usuario debe tener al menos 3 caracteres.");

                txtUsuario.Focus();
                return;
            }

            if (contrasena.Length < 8)
            {
                MostrarError(
                    "La contraseña debe tener al menos 8 caracteres.");

                txtContrasena.Focus();
                return;
            }

            if (contrasena != txtConfirmar.Text)
            {
                MostrarError("Las contraseñas no coinciden.");

                txtConfirmar.Focus();
                return;
            }

            btnCrear.Enabled = false;

            try
            {
                Autenticacion autenticacion = new Autenticacion();

                autenticacion.RegistrarUsuarioInicial(
                    usuario, contrasena);

                txtContrasena.Clear();
                txtConfirmar.Clear();

                MessageBox.Show(
                    "Cuenta administrativa creada correctamente.",
                    "HOMESAFE",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
            finally
            {
                btnCrear.Enabled = true;
            }
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "HOMESAFE",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
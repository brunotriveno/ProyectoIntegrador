using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador.Formularios
{
    public partial class FormCambiarContrasena : Form
    {
        private readonly Color fondo =
            Color.FromArgb(18, 35, 82);

        private readonly Color tarjeta =
            Color.FromArgb(27, 48, 96);

        private readonly Color amarillo =
            Color.FromArgb(233, 198, 92);

        private readonly TextBox txtActual = new TextBox();
        private readonly TextBox txtNueva = new TextBox();
        private readonly TextBox txtConfirmar = new TextBox();

        private readonly Button btnGuardar = new Button();
        private readonly Panel pnlTarjeta = new Panel();

        private readonly string usuario = "";

        public FormCambiarContrasena()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        public FormCambiarContrasena(string nombreUsuario)
            : this()
        {
            usuario = nombreUsuario;
        }

        private void ConstruirInterfaz()
        {
            Text = "HOMESAFE - Cambiar contraseña";
            ClientSize = new Size(500, 590);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = fondo;
            Font = new Font("Segoe UI", 10);

            pnlTarjeta.BackColor = tarjeta;
            pnlTarjeta.SetBounds(30, 25, 440, 540);

            Controls.Add(pnlTarjeta);

            CrearEtiqueta(
                "Cambiar contraseña",
                20, 20, 400, 40, 21, true, true);

            CrearEtiqueta(
                "Seguridad de tu cuenta",
                20, 65, 400, 25, 11, false, true);

            Panel linea = new Panel
            {
                BackColor = amarillo,
                Bounds = new Rectangle(190, 105, 60, 3)
            };

            pnlTarjeta.Controls.Add(linea);

            CrearEtiqueta(
                "Contraseña actual",
                35, 125, 370, 25, 11, true, false);

            ConfigurarCampo(txtActual, 155);

            CrearEtiqueta(
                "Nueva contraseña",
                35, 205, 370, 25, 11, true, false);

            ConfigurarCampo(txtNueva, 235);

            CrearEtiqueta(
                "Mínimo 8 caracteres. Recomendado: 15.",
                35, 270, 370, 25, 9, false, false);

            CrearEtiqueta(
                "Confirmar nueva contraseña",
                35, 305, 370, 25, 11, true, false);

            ConfigurarCampo(txtConfirmar, 335);

            CheckBox chkMostrar = new CheckBox
            {
                Text = "Mostrar contraseñas",
                ForeColor = Color.White,
                Bounds = new Rectangle(35, 380, 370, 25),
                Cursor = Cursors.Hand
            };

            chkMostrar.CheckedChanged += (s, e) =>
            {
                txtActual.UseSystemPasswordChar =
                    !chkMostrar.Checked;

                txtNueva.UseSystemPasswordChar =
                    !chkMostrar.Checked;

                txtConfirmar.UseSystemPasswordChar =
                    !chkMostrar.Checked;
            };

            pnlTarjeta.Controls.Add(chkMostrar);

            btnGuardar.Text = "Guardar contraseña";
            btnGuardar.SetBounds(35, 425, 370, 42);
            btnGuardar.BackColor = amarillo;
            btnGuardar.ForeColor = fondo;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += GuardarContrasena;

            pnlTarjeta.Controls.Add(btnGuardar);

            Button btnCancelar = new Button
            {
                Text = "Cancelar",
                Bounds = new Rectangle(35, 480, 370, 35),
                BackColor = fondo,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };

            btnCancelar.FlatAppearance.BorderSize = 0;

            pnlTarjeta.Controls.Add(btnCancelar);

            AcceptButton = btnGuardar;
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
                    negrita
                        ? FontStyle.Bold
                        : FontStyle.Regular),
                TextAlign = centrado
                    ? ContentAlignment.MiddleCenter
                    : ContentAlignment.MiddleLeft
            };

            pnlTarjeta.Controls.Add(etiqueta);
        }

        private void ConfigurarCampo(TextBox campo, int y)
        {
            campo.SetBounds(35, y, 370, 35);
            campo.BackColor = fondo;
            campo.ForeColor = Color.White;
            campo.BorderStyle = BorderStyle.FixedSingle;
            campo.Font = new Font("Segoe UI", 13);
            campo.UseSystemPasswordChar = true;
            campo.MaxLength = 128;

            pnlTarjeta.Controls.Add(campo);
        }

        private void GuardarContrasena(
            object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usuario))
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

            if (txtNueva.Text.Length < 8)
            {
                MostrarError(
                    "La nueva contraseña debe tener al menos 8 caracteres.");

                txtNueva.Focus();
                return;
            }

            if (txtNueva.Text != txtConfirmar.Text)
            {
                MostrarError("Las contraseñas no coinciden.");
                txtConfirmar.Focus();
                return;
            }

            if (txtActual.Text == txtNueva.Text)
            {
                MostrarError(
                    "La nueva contraseña debe ser diferente.");
                return;
            }

            btnGuardar.Enabled = false;

            try
            {
                Autenticacion autenticacion =
                    new Autenticacion();

                autenticacion.CambiarContrasena(
                    usuario,
                    txtActual.Text,
                    txtNueva.Text);

                txtActual.Clear();
                txtNueva.Clear();
                txtConfirmar.Clear();

                MessageBox.Show(
                    "Contraseña actualizada correctamente.",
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
                btnGuardar.Enabled = true;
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
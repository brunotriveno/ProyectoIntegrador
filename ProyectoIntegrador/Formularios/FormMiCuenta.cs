using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador.Formularios
{
    public partial class FormMiCuenta : Form
    {
        private readonly Color fondo = Color.FromArgb(18, 35, 82);
        private readonly Color tarjeta = Color.FromArgb(27, 48, 96);
        private readonly Color amarillo = Color.FromArgb(233, 198, 92);

        private readonly Autenticacion autenticacion = new Autenticacion();

        private readonly Panel pnlTarjeta = new Panel();
        private readonly Panel barraCantidad = new Panel();

        private readonly Label lblUsuario = new Label();
        private readonly Label lblCantidad = new Label();

        private readonly Button btnAgregar = new Button();
        private readonly Button btnCambiar = new Button();
        private readonly Button btnEliminar = new Button();

        private readonly string usuarioActual = "";

        public FormMiCuenta()
        {
            InitializeComponent();
            ConstruirInterfaz();
        }

        public FormMiCuenta(string usuario) : this()
        {
            usuarioActual = usuario;
            lblUsuario.Text = usuario;

            Shown += (s, e) => ActualizarCuentas();
        }

        private void ConstruirInterfaz()
        {
            Text = "HOMESAFE - Mi cuenta";
            ClientSize = new Size(500, 690);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = fondo;
            Font = new Font("Segoe UI", 10);

            pnlTarjeta.BackColor = tarjeta;
            pnlTarjeta.SetBounds(30, 20, 440, 650);

            Controls.Add(pnlTarjeta);

            PictureBox logo = new PictureBox
            {
                Image = Properties.Resources.LogoMishin,
                SizeMode = PictureBoxSizeMode.Zoom,
                Bounds = new Rectangle(175, 10, 90, 90)
            };

            pnlTarjeta.Controls.Add(logo);

            CrearEtiqueta("Mi cuenta",
                20, 105, 400, 40, 22, true, true);

            lblUsuario.SetBounds(20, 150, 400, 30);
            lblUsuario.ForeColor = amarillo;
            lblUsuario.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblUsuario.TextAlign = ContentAlignment.MiddleCenter;

            pnlTarjeta.Controls.Add(lblUsuario);

            CrearEtiqueta("Administrador",
                20, 180, 400, 25, 10, false, true);

            CrearEtiqueta("Cuentas registradas",
                35, 225, 270, 25, 11, true, false);

            lblCantidad.SetBounds(305, 225, 100, 25);
            lblCantidad.ForeColor = Color.White;
            lblCantidad.TextAlign = ContentAlignment.MiddleRight;

            pnlTarjeta.Controls.Add(lblCantidad);

            Panel barraFondo = new Panel
            {
                BackColor = fondo,
                Bounds = new Rectangle(35, 260, 370, 7)
            };

            barraCantidad.BackColor = amarillo;
            barraCantidad.SetBounds(0, 0, 0, 7);

            barraFondo.Controls.Add(barraCantidad);
            pnlTarjeta.Controls.Add(barraFondo);

            ConfigurarBoton(
                btnCambiar,
                "Cambiar contraseña",
                290);

            btnCambiar.Click += (s, e) => CambiarContrasena();

            ConfigurarBoton(
                btnAgregar,
                "Agregar administrador",
                355);

            btnAgregar.Click += (s, e) => AgregarAdministrador();
            ConfigurarBoton(
    btnEliminar,
    "Eliminar mi cuenta",
    420);

            btnEliminar.ForeColor = Color.LightCoral;

            btnEliminar.Click += (s, e) => EliminarCuenta();

            btnEliminar.Enabled = false;

            btnAgregar.Enabled = false;
            btnCambiar.Enabled = false;

            CrearEtiqueta("Credenciales protegidas",
                20, 545, 400, 25, 10, false, true);

            Button btnVolver = new Button
            {
                Text = "Volver al menú",
                Bounds = new Rectangle(35, 590, 370, 38),
                BackColor = amarillo,
                ForeColor = fondo,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };

            btnVolver.FlatAppearance.BorderSize = 0;

            pnlTarjeta.Controls.Add(btnVolver);

            CancelButton = btnVolver;
        }

        private void ConfigurarBoton(
            Button boton, string texto, int y)
        {
            boton.Text = texto;
            boton.SetBounds(35, y, 370, 50);
            boton.BackColor = fondo;
            boton.ForeColor = Color.White;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(36, 61, 115);

            boton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;

            pnlTarjeta.Controls.Add(boton);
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

        private void ActualizarCuentas()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuarioActual))
                    throw new InvalidOperationException(
                        "No existe una sesión válida.");

                int cantidad = autenticacion.ObtenerCantidadUsuarios();

                lblCantidad.Text = $"{cantidad} de 2";

                barraCantidad.Width =
                    Math.Min(370, cantidad * 185);

                btnCambiar.Enabled = true;
                btnAgregar.Enabled = cantidad < 2;
                btnEliminar.Enabled = cantidad > 1;
                Button btnCodigo = new Button();

                ConfigurarBoton(
                    btnCodigo,
                    "Generar código de recuperación",
                    485);

                btnCodigo.Click += (s, e) =>
                    GenerarCodigoRecuperacion();
                btnEliminar.Text = cantidad > 1
                    ? "Eliminar mi cuenta"
                    : "No puedes eliminar la última cuenta";

                btnAgregar.Text = cantidad < 2
                    ? "Agregar administrador"
                    : "Límite de cuentas alcanzado";
            }
            catch (Exception ex)
            {
                btnEliminar.Enabled = false;
                btnCambiar.Enabled = false;
                btnAgregar.Enabled = false;

                lblCantidad.Text = "Error";
                barraCantidad.Width = 0;

                MessageBox.Show(
                    ex.Message,
                    "HOMESAFE - Seguridad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GenerarCodigoRecuperacion()
        {
            if (string.IsNullOrWhiteSpace(usuarioActual))
                return;

            using Form ventana = new Form
            {
                Text = "HOMESAFE - Confirmar identidad",
                ClientSize = new Size(420, 240),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = fondo
            };

            Label aviso = new Label
            {
                Text = "Introduce tu contraseña actual.\n" +
                       "El código anterior dejará de funcionar.",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Bounds = new Rectangle(25, 15, 370, 50)
            };

            TextBox txtContrasena = new TextBox
            {
                Bounds = new Rectangle(25, 75, 370, 35),
                BackColor = tarjeta,
                ForeColor = Color.White,
                UseSystemPasswordChar = true,
                MaxLength = 128,
                Font = new Font("Segoe UI", 13)
            };

            Button btnGenerar = new Button
            {
                Text = "Generar código",
                Bounds = new Rectangle(25, 130, 370, 40),
                BackColor = amarillo,
                ForeColor = fondo,
                FlatStyle = FlatStyle.Flat
            };

            Button btnCancelar = new Button
            {
                Text = "Cancelar",
                Bounds = new Rectangle(25, 185, 370, 35),
                BackColor = tarjeta,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };

            btnGenerar.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(txtContrasena.Text))
                    return;

                try
                {
                    string codigo = autenticacion.GenerarCodigoRecuperacion(
                        usuarioActual,
                        txtContrasena.Text);

                    txtContrasena.Clear();

                    using (FormCodigoRecuperacion formulario =
                        new FormCodigoRecuperacion(codigo))
                    {
                        formulario.ShowDialog(ventana);
                    }

                    ventana.DialogResult = DialogResult.OK;
                    ventana.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "HOMESAFE - Seguridad",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtContrasena.Clear();
                }
            };

            ventana.Controls.Add(aviso);
            ventana.Controls.Add(txtContrasena);
            ventana.Controls.Add(btnGenerar);
            ventana.Controls.Add(btnCancelar);

            ventana.AcceptButton = btnGenerar;
            ventana.CancelButton = btnCancelar;

            ventana.ShowDialog(this);
        }

        private void EliminarCuenta()
        {
            if (string.IsNullOrWhiteSpace(usuarioActual))
                return;

            DialogResult respuesta = MessageBox.Show(
                "¿Estás seguro de eliminar tu cuenta?\n\n" +
                "Esta acción no se puede deshacer.\n" +
                "Los datos del albergue se conservarán.",
                "HOMESAFE - Eliminar cuenta",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (respuesta != DialogResult.Yes)
                return;

            using Form ventana = new Form
            {
                Text = "Confirmar identidad",
                ClientSize = new Size(420, 210),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = fondo,
                Font = new Font("Segoe UI", 10)
            };

            Label etiqueta = new Label
            {
                Text = "Introduce tu contraseña actual",
                ForeColor = Color.White,
                Bounds = new Rectangle(25, 20, 370, 30)
            };

            TextBox txtContrasena = new TextBox
            {
                Bounds = new Rectangle(25, 60, 370, 35),
                UseSystemPasswordChar = true,
                MaxLength = 128,
                Font = new Font("Segoe UI", 13),
                BackColor = tarjeta,
                ForeColor = Color.White
            };

            Button btnConfirmar = new Button
            {
                Text = "Eliminar definitivamente",
                Bounds = new Rectangle(25, 110, 370, 40),
                BackColor = Color.FromArgb(160, 45, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            btnConfirmar.FlatAppearance.BorderSize = 0;

            Button btnCancelar = new Button
            {
                Text = "Cancelar",
                Bounds = new Rectangle(25, 160, 370, 30),
                BackColor = tarjeta,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };

            btnConfirmar.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(txtContrasena.Text))
                {
                    MessageBox.Show("Introduce tu contraseña.");
                    return;
                }

                try
                {
                    autenticacion.EliminarUsuario(
                        usuarioActual,
                        txtContrasena.Text);

                    txtContrasena.Clear();

                    ventana.DialogResult = DialogResult.OK;
                    ventana.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "HOMESAFE - Seguridad",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtContrasena.Clear();
                    txtContrasena.Focus();
                }
            };

            ventana.Controls.Add(etiqueta);
            ventana.Controls.Add(txtContrasena);
            ventana.Controls.Add(btnConfirmar);
            ventana.Controls.Add(btnCancelar);

            ventana.AcceptButton = btnConfirmar;
            ventana.CancelButton = btnCancelar;

            if (ventana.ShowDialog(this) == DialogResult.OK)
            {
                MessageBox.Show(
                    "Tu cuenta fue eliminada correctamente.",
                    "HOMESAFE",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
        }
        private void CambiarContrasena()
        {
            using (FormCambiarContrasena formulario =
                new FormCambiarContrasena(usuarioActual))
            {
                if (formulario.ShowDialog(this) == DialogResult.OK)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
        }

        private void AgregarAdministrador()
        {
            using (FormAgregarUsuario formulario =
                new FormAgregarUsuario(usuarioActual))
            {
                formulario.ShowDialog(this);
            }

            ActualizarCuentas();
        }
    }
}
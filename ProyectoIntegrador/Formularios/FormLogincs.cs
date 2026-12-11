using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador.Formularios
{
    public partial class FormLogincs : Form
    {
        private readonly Color fondo =
            Color.FromArgb(18, 35, 82);

        private readonly Color encabezado =
            Color.FromArgb(12, 25, 58);

        private readonly Color tarjeta =
            Color.FromArgb(27, 48, 96);

        private readonly Color amarillo =
            Color.FromArgb(233, 198, 92);

        private readonly Color textoSecundario =
            Color.FromArgb(190, 203, 225);

        private Panel pnlLogin = new Panel();
        private Panel pnlContenido = new Panel();

        private Button btnMostrar = new Button();

        public FormLogincs()
        {
            InitializeComponent();
            CrearLogin();
            AcceptButton = btnIngresar;
        }

        private void CrearLogin()
        {
            SuspendLayout();

            Text = "HOMESAFE - Inicio de sesión";
            BackColor = fondo;
            ClientSize = new Size(1000, 700);
            MinimumSize = new Size(650, 650);
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = true;
            DoubleBuffered = true;

            Panel barra = new Panel();
            barra.Dock = DockStyle.Top;
            barra.Height = 70;
            barra.BackColor = encabezado;

            Label marca = new Label();
            marca.Text = "HOMESAFE";
            marca.Font = new Font(
                "Segoe UI", 21, FontStyle.Bold);
            marca.ForeColor = Color.White;
            marca.Location = new Point(25, 0);
            marca.Size = new Size(250, 70);
            marca.TextAlign = ContentAlignment.MiddleLeft;

            Label albergue = new Label();
            albergue.Text = "Mishin Cine Café";
            albergue.Font = new Font("Segoe UI", 11);
            albergue.ForeColor = Color.White;
            albergue.Dock = DockStyle.Right;
            albergue.Width = 200;
            albergue.TextAlign = ContentAlignment.MiddleCenter;

            barra.Controls.Add(marca);
            barra.Controls.Add(albergue);

            Panel inferior = new Panel();
            inferior.Dock = DockStyle.Bottom;
            inferior.Height = 45;
            inferior.BackColor = encabezado;

            Label version = new Label();
            version.Text = "HOMESAFE  |  v1.0";
            version.Font = new Font("Segoe UI", 9);
            version.ForeColor = textoSecundario;
            version.Dock = DockStyle.Right;
            version.Width = 180;
            version.TextAlign = ContentAlignment.MiddleCenter;

            inferior.Controls.Add(version);

            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.BackColor = fondo;
            pnlContenido.AutoScroll = true;

            pnlLogin.Size = new Size(420, 470);
            pnlLogin.BackColor = tarjeta;

            Label icono = new Label();
            icono.Text = "⌂";
            icono.Font = new Font("Segoe UI", 40);
            icono.ForeColor = Color.White;
            icono.TextAlign = ContentAlignment.MiddleCenter;
            icono.SetBounds(175, 15, 70, 65);

            lblTitulo.AutoSize = false;
            lblTitulo.Text = "Iniciar sesión";
            lblTitulo.Font = new Font(
                "Segoe UI", 25, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.SetBounds(20, 85, 380, 45);

            Label subtitulo = new Label();
            subtitulo.Text = "Acceso al sistema administrativo";
            subtitulo.Font = new Font("Segoe UI", 10);
            subtitulo.ForeColor = textoSecundario;
            subtitulo.TextAlign = ContentAlignment.MiddleCenter;
            subtitulo.SetBounds(20, 132, 380, 25);

            Panel linea = new Panel();
            linea.BackColor = amarillo;
            linea.SetBounds(185, 168, 50, 3);

            lblUsuario.AutoSize = false;
            lblUsuario.Text = "Usuario";
            lblUsuario.Font = new Font("Segoe UI", 11);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.SetBounds(35, 190, 350, 25);

            Panel campoUsuario = new Panel();
            campoUsuario.BackColor = fondo;
            campoUsuario.SetBounds(35, 220, 350, 42);

            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.BackColor = fondo;
            txtUsuario.ForeColor = Color.White;
            txtUsuario.Font = new Font("Segoe UI", 12);
            txtUsuario.SetBounds(14, 10, 322, 25);

            campoUsuario.Controls.Add(txtUsuario);

            lblContrasena.AutoSize = false;
            lblContrasena.Text = "Contraseña";
            lblContrasena.Font = new Font("Segoe UI", 11);
            lblContrasena.ForeColor = Color.White;
            lblContrasena.SetBounds(35, 275, 350, 25);

            Panel campoContrasena = new Panel();
            campoContrasena.BackColor = fondo;
            campoContrasena.SetBounds(35, 305, 350, 42);

            txtContrasena.BorderStyle = BorderStyle.None;
            txtContrasena.BackColor = fondo;
            txtContrasena.ForeColor = Color.White;
            txtContrasena.Font = new Font("Segoe UI", 12);
            txtContrasena.PasswordChar = '\0';
            txtContrasena.UseSystemPasswordChar = true;
            txtContrasena.SetBounds(14, 10, 260, 25);

            btnMostrar.Text = "Ver";
            btnMostrar.Font = new Font("Segoe UI", 9);
            btnMostrar.ForeColor = textoSecundario;
            btnMostrar.BackColor = fondo;
            btnMostrar.FlatStyle = FlatStyle.Flat;
            btnMostrar.FlatAppearance.BorderSize = 0;
            btnMostrar.Cursor = Cursors.Hand;
            btnMostrar.SetBounds(280, 5, 65, 32);

            btnMostrar.Click += (sender, e) =>
            {
                txtContrasena.UseSystemPasswordChar =
                    !txtContrasena.UseSystemPasswordChar;

                btnMostrar.Text =
                    txtContrasena.UseSystemPasswordChar
                    ? "Ver"
                    : "Ocultar";

                txtContrasena.Focus();
                txtContrasena.SelectionStart = txtContrasena.TextLength;
                txtContrasena.SelectionLength = 0;
            };

            campoContrasena.Controls.Add(txtContrasena);
            campoContrasena.Controls.Add(btnMostrar);

            btnIngresar.Text = "Iniciar sesión  →";
            btnIngresar.Font = new Font(
                "Segoe UI", 12, FontStyle.Bold);
            btnIngresar.ForeColor = fondo;
            btnIngresar.BackColor = amarillo;
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.FlatAppearance.BorderSize = 0;

            btnIngresar.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(245, 215, 120);

            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.SetBounds(35, 370, 350, 45);

            Label seguridad = new Label();
            seguridad.Text =
                "Acceso exclusivo para personal autorizado";

            seguridad.Font = new Font("Segoe UI", 9);
            seguridad.ForeColor = textoSecundario;
            seguridad.TextAlign = ContentAlignment.MiddleCenter;
            seguridad.SetBounds(20, 430, 380, 25);

            pnlLogin.Controls.Add(icono);
            pnlLogin.Controls.Add(lblTitulo);
            pnlLogin.Controls.Add(subtitulo);
            pnlLogin.Controls.Add(linea);
            pnlLogin.Controls.Add(lblUsuario);
            pnlLogin.Controls.Add(campoUsuario);
            pnlLogin.Controls.Add(lblContrasena);
            pnlLogin.Controls.Add(campoContrasena);
            pnlLogin.Controls.Add(btnIngresar);
            pnlLogin.Controls.Add(seguridad);

            campoUsuario.TabIndex = 0;
            campoContrasena.TabIndex = 1;
            txtUsuario.TabIndex = 0;
            txtContrasena.TabIndex = 0;
            btnMostrar.TabIndex = 1;
            btnMostrar.TabStop = false;
            btnIngresar.TabIndex = 2;

            pnlContenido.Controls.Add(pnlLogin);

            Controls.Add(pnlContenido);
            Controls.Add(inferior);
            Controls.Add(barra);

            pnlContenido.BringToFront();

            Redondear(pnlLogin, 20);
            Redondear(campoUsuario, 8);
            Redondear(campoContrasena, 8);
            Redondear(btnIngresar, 8);

            pnlContenido.Resize += (sender, e) =>
            {
                CentrarLogin();
            };

            ResumeLayout(true);
            CentrarLogin();
        }

        private void CentrarLogin()
        {
            pnlLogin.Location = new Point(
                Math.Max(15,
                    (pnlContenido.ClientSize.Width -
                    pnlLogin.Width) / 2),

                Math.Max(15,
                    (pnlContenido.ClientSize.Height -
                    pnlLogin.Height) / 2)
            );
        }

        private void Redondear(Control control, int radio)
        {
            int diametro = radio * 2;

            using (GraphicsPath ruta = new GraphicsPath())
            {
                ruta.AddArc(
                    0, 0,
                    diametro, diametro,
                    180, 90);

                ruta.AddArc(
                    control.Width - diametro, 0,
                    diametro, diametro,
                    270, 90);

                ruta.AddArc(
                    control.Width - diametro,
                    control.Height - diametro,
                    diametro, diametro,
                    0, 90);

                ruta.AddArc(
                    0,
                    control.Height - diametro,
                    diametro, diametro,
                    90, 90);

                ruta.CloseFigure();

                Region anterior = control.Region;
                control.Region = new Region(ruta);
                anterior?.Dispose();
            }
        }

        private void FormLogincs_Load(object sender, EventArgs e)
        {
            CentrarLogin();
            txtUsuario.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void OcultarContrasena()
        {
            txtContrasena.UseSystemPasswordChar = true;
            btnMostrar.Text = "Ver";
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            OcultarContrasena();

            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show(
                    "Por favor, completa todos los campos.",
                    "Campos vacíos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Autenticacion autenticacion = new Autenticacion();

            if (autenticacion.ValidarUsuario(usuario, contrasena))
            {
                FrmMenuPrincipal menuPrincipal =
                    new FrmMenuPrincipal();

                menuPrincipal.FormClosed += (s, args) =>
                {
                    if (menuPrincipal.SesionCerrada)
                    {
                        txtUsuario.Clear();
                        txtContrasena.Clear();

                        OcultarContrasena();

                        Show();
                        Activate();
                        txtUsuario.Focus();
                    }
                    else
                    {
                        Close();
                    }
                };

                txtContrasena.Clear();

                menuPrincipal.Show();
                Hide();
            }
            else
            {
                MessageBox.Show(
                    "Usuario o contraseña incorrectos.",
                    "Error de acceso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtContrasena.Clear();
                txtContrasena.Focus();
            }
        }
    }
}
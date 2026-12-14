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
        private readonly Autenticacion autenticacion = new Autenticacion();

        private readonly System.Windows.Forms.Timer temporizadorBloqueo =
            new System.Windows.Forms.Timer();

        private readonly Label lblEstadoAcceso = new Label();

        public FormLogincs()
        {
            InitializeComponent();
            CrearLogin();
            AcceptButton = btnIngresar;

            lblEstadoAcceso.SetBounds(20, 505, 380, 30);
            lblEstadoAcceso.Font = new Font("Segoe UI", 10);
            lblEstadoAcceso.ForeColor = textoSecundario;
            lblEstadoAcceso.TextAlign = ContentAlignment.MiddleCenter;

            pnlLogin.Controls.Add(lblEstadoAcceso);
            lblEstadoAcceso.BringToFront();

            temporizadorBloqueo.Interval = 1000;

            temporizadorBloqueo.Tick += (s, e) =>
                ActualizarBloqueo();

            txtUsuario.TextChanged += (s, e) =>
                ActualizarBloqueo();

            FormClosed += (s, e) =>
                temporizadorBloqueo.Dispose();

            ActualizarBloqueo();
        }

        private void CrearLogin()
        {
            SuspendLayout();

            Text = "HOMESAFE - Inicio de sesión";
            BackColor = fondo;
            ClientSize = new Size(1000, 760);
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

            pnlLogin.Size = new Size(420, 590);
            pnlLogin.BackColor = tarjeta;

            PictureBox logoMishin = new PictureBox();
            logoMishin.Image = global::ProyectoIntegrador.Properties.Resources.LogoMishin;
            logoMishin.SizeMode = PictureBoxSizeMode.Zoom;
            logoMishin.BackColor = tarjeta;
            logoMishin.SetBounds(130, 12, 160, 150);
            logoMishin.TabStop = false;

            lblTitulo.AutoSize = false;
            lblTitulo.Text = "Iniciar sesión";
            lblTitulo.Font = new Font(
                "Segoe UI", 25, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.SetBounds(20, 168, 380, 45);

            Label subtitulo = new Label();
            subtitulo.Text = "Acceso al sistema administrativo";
            subtitulo.Font = new Font("Segoe UI", 10);
            subtitulo.ForeColor = textoSecundario;
            subtitulo.TextAlign = ContentAlignment.MiddleCenter;
            subtitulo.SetBounds(20, 215, 380, 25);

            Panel linea = new Panel();
            linea.BackColor = amarillo;
            linea.SetBounds(185, 249, 50, 3);

            lblUsuario.AutoSize = false;
            lblUsuario.Text = "Usuario";
            lblUsuario.Font = new Font("Segoe UI", 11);
            lblUsuario.ForeColor = Color.White;
            lblUsuario.SetBounds(35, 268, 350, 25);

            Panel campoUsuario = new Panel();
            campoUsuario.BackColor = fondo;
            campoUsuario.SetBounds(35, 298, 350, 42);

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
            lblContrasena.SetBounds(35, 353, 350, 25);

            Panel campoContrasena = new Panel();
            campoContrasena.BackColor = fondo;
            campoContrasena.SetBounds(35, 383, 350, 42);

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
            btnIngresar.SetBounds(35, 448, 350, 45);

            LinkLabel enlaceRecuperar = new LinkLabel
            {
                Text = "¿Olvidaste tu contraseña?",
                LinkColor = amarillo,
                ActiveLinkColor = Color.White,
                VisitedLinkColor = amarillo,
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 540, 380, 30),
                AutoSize = false,
                BackColor = Color.Transparent,
                TabIndex = 3
            };

            enlaceRecuperar.LinkClicked += (s, e) =>
            {
                using (FormRecuperarContrasena formulario =
                    new FormRecuperarContrasena(txtUsuario.Text.Trim()))
                {
                    if (formulario.ShowDialog(this) == DialogResult.OK)
                    {
                        txtContrasena.Clear();
                        ActualizarBloqueo();
                        txtContrasena.Focus();
                    }
                }
            };

            pnlLogin.Controls.Add(enlaceRecuperar);

            Label seguridad = new Label();
            seguridad.Text =
                "Acceso exclusivo para personal autorizado";

            seguridad.Font = new Font("Segoe UI", 9);
            seguridad.ForeColor = textoSecundario;
            seguridad.TextAlign = ContentAlignment.MiddleCenter;
            seguridad.SetBounds(20, 505, 380, 25);

            pnlLogin.Controls.Add(logoMishin);
            pnlLogin.Controls.Add(lblTitulo);
            pnlLogin.Controls.Add(subtitulo);
            pnlLogin.Controls.Add(linea);
            pnlLogin.Controls.Add(lblUsuario);
            pnlLogin.Controls.Add(campoUsuario);
            pnlLogin.Controls.Add(lblContrasena);
            pnlLogin.Controls.Add(campoContrasena);
            pnlLogin.Controls.Add(btnIngresar);
            enlaceRecuperar.BringToFront();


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

        private void ActualizarBloqueo()
        {
            try
            {
                int segundos = autenticacion.ObtenerSegundosBloqueo(
                    txtUsuario.Text.Trim());

                if (segundos > 0)
                {
                    btnIngresar.Enabled = false;
                    btnIngresar.BackColor = Color.FromArgb(65, 80, 110);
                    btnIngresar.ForeColor = Color.White;

                    btnIngresar.Text = $"Bloqueado - {segundos}s";

                    lblEstadoAcceso.Text =
                        "Demasiados intentos fallidos";

                    lblEstadoAcceso.ForeColor = Color.LightCoral;

                    temporizadorBloqueo.Start();
                }
                else
                {
                    temporizadorBloqueo.Stop();

                    btnIngresar.Enabled = true;
                    btnIngresar.BackColor = amarillo;
                    btnIngresar.ForeColor = fondo;
                    btnIngresar.Text = "Iniciar sesión  →";

                    lblEstadoAcceso.Text =
                        "Acceso exclusivo para personal autorizado";

                    lblEstadoAcceso.ForeColor = textoSecundario;
                }
            }
            catch
            {
                temporizadorBloqueo.Stop();

                btnIngresar.Enabled = false;

                lblEstadoAcceso.Text =
                    "Error en el archivo de credenciales";

                lblEstadoAcceso.ForeColor = Color.LightCoral;
            }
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
                string.IsNullOrEmpty(contrasena))
            {
                MessageBox.Show(
                    "Por favor, completa todos los campos.",
                    "Campos vacíos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                if (autenticacion.ObtenerSegundosBloqueo(usuario) > 0)
                {
                    ActualizarBloqueo();
                    return;
                }

                if (autenticacion.ValidarUsuario(usuario, contrasena))
                {
                    temporizadorBloqueo.Stop();

                    FrmMenuPrincipal menuPrincipal =
     new FrmMenuPrincipal(usuario);

                    menuPrincipal.FormClosed += (s, args) =>
                    {
                        if (menuPrincipal.SesionCerrada)
                        {
                            txtUsuario.Clear();
                            txtContrasena.Clear();

                            OcultarContrasena();

                            Show();
                            Activate();

                            ActualizarBloqueo();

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
                    txtContrasena.Clear();

                    ActualizarBloqueo();

                    if (btnIngresar.Enabled)
                    {
                        lblEstadoAcceso.Text =
                            "Usuario o contraseña incorrectos";

                        lblEstadoAcceso.ForeColor = Color.LightCoral;

                        txtContrasena.Focus();
                    }
                }
            }
            catch
            {
                MessageBox.Show(
                    "No se pudieron verificar las credenciales.",
                    "Error de autenticación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                ActualizarBloqueo();
            }
        }
    }
    }

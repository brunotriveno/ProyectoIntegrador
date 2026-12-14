using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador.Formularios
{
    public partial class FrmMenuPrincipal : Form
    {
        private readonly Color fondo = Color.FromArgb(18, 35, 82);
        private readonly Color encabezado = Color.FromArgb(12, 25, 58);
        private readonly Color tarjeta = Color.FromArgb(27, 48, 96);
        private readonly Color tarjetaHover = Color.FromArgb(36, 61, 115);
        private readonly Color amarillo = Color.FromArgb(233, 198, 92);

        private Panel pnlContenido = new Panel();
        private Panel pnlInferior = new Panel();

        private Panel tarjetaAlmacen = new Panel();
        private Panel tarjetaAdopcion = new Panel();
        private Panel tarjetaSolicitudes = new Panel();

        private Label lblBienvenida = new Label();
        private Label lblSubtitulo = new Label();
        private Label lblConexion = new Label();

        private Panel linea = new Panel();
        private readonly string usuarioActual = "";

        public FrmMenuPrincipal(string nombreUsuario) : this()
        {
            usuarioActual = nombreUsuario;
        }

        public FrmMenuPrincipal()
        {
            InitializeComponent();
            CrearMenu();
        }

        private void FrmMenuPrincipal_Load(object sender, EventArgs e)
        {
            DistribuirControles();
            VerificarConexion();
        }

        private void CrearMenu()
        {
            SuspendLayout();

            Text = "HOMESAFE - Inicio";
            BackColor = fondo;
            MinimumSize = new Size(900, 650);
            WindowState = FormWindowState.Maximized;
            DoubleBuffered = true;

            pnlEncabezado.Controls.Clear();
            pnlEncabezado.BackColor = encabezado;
            pnlEncabezado.Height = 80;
            pnlEncabezado.Dock = DockStyle.Top;

            Label lblMarca = new Label();
            lblMarca.Text = "HOMESAFE";
            lblMarca.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            lblMarca.ForeColor = Color.White;
            lblMarca.Location = new Point(30, 0);
            lblMarca.Size = new Size(300, 80);
            lblMarca.TextAlign = ContentAlignment.MiddleLeft;

            Label lblAlbergue = new Label();
            lblAlbergue.Text = "Mishin Cine Café";
            lblAlbergue.Font = new Font("Segoe UI", 12);
            lblAlbergue.ForeColor = Color.White;
            lblAlbergue.Dock = DockStyle.Right;
            lblAlbergue.Width = 230;
            lblAlbergue.TextAlign = ContentAlignment.MiddleCenter;

            Panel pnlDerecho = new Panel();
            pnlDerecho.Dock = DockStyle.Right;
            pnlDerecho.Width = 550;
            pnlDerecho.BackColor = encabezado;

            lblAlbergue.Dock = DockStyle.None;
            lblAlbergue.Location = new Point(0, 0);
            lblAlbergue.Size = new Size(210, 80);
            lblAlbergue.Font = new Font("Segoe UI", 11);
            lblAlbergue.TextAlign = ContentAlignment.MiddleCenter;

            Panel separador = new Panel();
            separador.BackColor = Color.FromArgb(65, 80, 115);
            separador.Location = new Point(215, 23);
            separador.Size = new Size(1, 34);

            Button btnCerrarSesion = new Button();

            btnCerrarSesion.Text = "Cerrar sesión  ↪";
            btnCerrarSesion.Font = new Font(
                "Segoe UI", 11, FontStyle.Regular);

            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.BackColor = encabezado;
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;

            btnCerrarSesion.FlatAppearance.BorderSize = 1;

            btnCerrarSesion.FlatAppearance.BorderColor =
                Color.FromArgb(65, 80, 115);

            btnCerrarSesion.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(36, 61, 115);

            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Cursor = Cursors.Hand;

            btnCerrarSesion.Location = new Point(375, 20);
            btnCerrarSesion.Size = new Size(150, 40);

            btnCerrarSesion.Click += (sender, e) =>
            {
                CerrarSesion();
            };

            Redondear(btnCerrarSesion, 8);

            Button btnMiCuenta = new Button();

            btnMiCuenta.Text = "Mi cuenta";
            btnMiCuenta.Font = new Font("Segoe UI", 11);
            btnMiCuenta.ForeColor = Color.White;
            btnMiCuenta.BackColor = encabezado;
            btnMiCuenta.FlatStyle = FlatStyle.Flat;
            btnMiCuenta.FlatAppearance.BorderSize = 1;

            btnMiCuenta.FlatAppearance.BorderColor =
                Color.FromArgb(65, 80, 115);

            btnMiCuenta.FlatAppearance.MouseOverBackColor =
                tarjetaHover;

            btnMiCuenta.UseVisualStyleBackColor = false;
            btnMiCuenta.Cursor = Cursors.Hand;
            btnMiCuenta.SetBounds(235, 20, 125, 40);

            btnMiCuenta.Click += (sender, e) =>
            {
                AbrirMiCuenta();
            };

            Redondear(btnMiCuenta, 8);

            pnlDerecho.Controls.Add(btnMiCuenta);

            pnlDerecho.Controls.Add(lblAlbergue);
            pnlDerecho.Controls.Add(separador);
            pnlDerecho.Controls.Add(btnCerrarSesion);

            pnlEncabezado.Controls.Add(lblMarca);
            pnlEncabezado.Controls.Add(pnlDerecho);

            lblInicio.Visible = false;

            pnlInferior.Dock = DockStyle.Bottom;
            pnlInferior.Height = 50;
            pnlInferior.BackColor = encabezado;

            lblConexion.Text = "Comprobando conexión...";
            lblConexion.ForeColor = Color.White;
            lblConexion.Font = new Font("Segoe UI", 10);
            lblConexion.Dock = DockStyle.Left;
            lblConexion.Width = 300;
            lblConexion.Padding = new Padding(25, 0, 0, 0);
            lblConexion.TextAlign = ContentAlignment.MiddleLeft;

            Label lblVersion = new Label();
            lblVersion.Text = "HOMESAFE  |  v1.0";
            lblVersion.Font = new Font("Segoe UI", 10);
            lblVersion.ForeColor = Color.Gainsboro;
            lblVersion.Dock = DockStyle.Right;
            lblVersion.Width = 200;
            lblVersion.TextAlign = ContentAlignment.MiddleCenter;

            pnlInferior.Controls.Add(lblConexion);
            pnlInferior.Controls.Add(lblVersion);

            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.BackColor = fondo;

            lblBienvenida.Text = "Bienvenido a HOMESAFE";
            lblBienvenida.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblBienvenida.ForeColor = Color.White;
            lblBienvenida.TextAlign = ContentAlignment.MiddleCenter;

            lblSubtitulo.Text =
                "Selecciona el módulo que deseas administrar";

            lblSubtitulo.Font = new Font("Segoe UI", 12);
            lblSubtitulo.ForeColor = Color.FromArgb(190, 203, 225);
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;

            linea.BackColor = amarillo;
            linea.Size = new Size(60, 3);

            pnlContenido.Controls.Add(lblBienvenida);
            pnlContenido.Controls.Add(lblSubtitulo);
            pnlContenido.Controls.Add(linea);

            CrearTarjeta(
                tarjetaAlmacen,
                picAlmacen,
                btnAlmacen,
                "Almacén",
                "Inventario y alimentos"
            );

            CrearTarjeta(
                tarjetaAdopcion,
                picAdopcion,
                btnAdopcion,
                "Adopciones",
                "Centro de adopción"
            );

            CrearTarjeta(
                tarjetaSolicitudes,
                picSolicitudes,
                btnSolicitudes,
                "Solicitudes",
                "Solicitudes y donaciones"
            );

            Controls.Add(pnlContenido);
            Controls.Add(pnlInferior);

            pnlContenido.BringToFront();

            pnlContenido.Resize += (sender, e) =>
            {
                DistribuirControles();
            };

            ResumeLayout(true);
            DistribuirControles();
        }

        private void AbrirMiCuenta()
        {
            if (string.IsNullOrWhiteSpace(usuarioActual))
            {
                MessageBox.Show(
                    "No existe una sesión válida.",
                    "HOMESAFE",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using (FormMiCuenta formulario =
                new FormMiCuenta(usuarioActual))
            {
                if (formulario.ShowDialog(this) == DialogResult.OK)
                {
                    SesionCerrada = true;
                    Close();
                }
            }
        }

        private void CerrarSesion()
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Deseas cerrar sesión?\n\n" +
                "Para volver a ingresar deberás introducir tus credenciales.",
                "HOMESAFE - Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            if (respuesta == DialogResult.Yes)
            {
                SesionCerrada = true;
                Close();
            }
        }

        public bool SesionCerrada { get; private set; } = false;

        private void CrearTarjeta(
            Panel panel,
            PictureBox imagen,
            Button boton,
            string titulo,
            string descripcion)
        {
            panel.BackColor = tarjeta;
            panel.Cursor = Cursors.Hand;

            Image imagenOriginal = imagen.Image;

            imagen.Image = null;
            imagen.SizeMode = PictureBoxSizeMode.Normal;

            imagen.Paint += (sender, e) =>
            {
                if (imagenOriginal == null)
                    return;

                if (imagen.Width <= 0 || imagen.Height <= 0)
                    return;

                float escala = Math.Max(
                    (float)imagen.Width / imagenOriginal.Width,
                    (float)imagen.Height / imagenOriginal.Height
                );

                float anchoImagen = imagenOriginal.Width * escala;
                float altoImagen = imagenOriginal.Height * escala;

                float x = (imagen.Width - anchoImagen) / 2;
                float y = (imagen.Height - altoImagen) / 2;

                e.Graphics.InterpolationMode =
                    InterpolationMode.HighQualityBicubic;

                e.Graphics.PixelOffsetMode =
                    PixelOffsetMode.HighQuality;

                e.Graphics.DrawImage(
                    imagenOriginal,
                    x,
                    y,
                    anchoImagen,
                    altoImagen
                );
            };

            imagen.Resize += (sender, e) =>
            {
                imagen.Invalidate();
            };

            imagen.Disposed += (sender, e) =>
            {
                imagenOriginal?.Dispose();
            };
            imagen.Cursor = Cursors.Hand;
            imagen.BackColor = tarjeta;

            Label lblTitulo = new Label();
            lblTitulo.Text = titulo;
            lblTitulo.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Cursor = Cursors.Hand;

            Label lblDescripcion = new Label();
            lblDescripcion.Text = descripcion;
            lblDescripcion.Font = new Font("Segoe UI", 10);
            lblDescripcion.ForeColor = Color.FromArgb(190, 203, 225);
            lblDescripcion.TextAlign = ContentAlignment.MiddleCenter;
            lblDescripcion.Cursor = Cursors.Hand;

            boton.Text = "Ingresar  →";
            boton.AutoSize = false;
            boton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            boton.ForeColor = Color.White;
            boton.BackColor = fondo;
            boton.UseVisualStyleBackColor = false;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = encabezado;
            boton.Cursor = Cursors.Hand;

            panel.Controls.Add(imagen);
            panel.Controls.Add(lblTitulo);
            panel.Controls.Add(lblDescripcion);
            panel.Controls.Add(boton);

            panel.Resize += (sender, e) =>
            {
                int ancho = panel.ClientSize.Width;
                int alto = panel.ClientSize.Height;

                if (ancho < 50 || alto < 160)
                    return;

                int ladoImagen = Math.Min(
     ancho - 30,
     alto - 150
 );

                imagen.SetBounds(
                    (ancho - ladoImagen) / 2,
                    15,
                    ladoImagen,
                    ladoImagen
                );

                lblTitulo.SetBounds(
                    5,
                    alto - 130,
                    ancho - 10,
                    35
                );

                lblDescripcion.SetBounds(
                    5,
                    alto - 95,
                    ancho - 10,
                    25
                );

                boton.SetBounds(
                    20,
                    alto - 55,
                    ancho - 40,
                    38
                );

                Redondear(panel, 18);
                Redondear(imagen, 12);
                Redondear(boton, 8);
            };

            foreach (Control control in panel.Controls)
            {
                control.MouseEnter += (sender, e) =>
                {
                    panel.BackColor = tarjetaHover;
                    imagen.BackColor = tarjetaHover;
                };

                control.MouseLeave += (sender, e) =>
                {
                    RestaurarTarjeta(panel, imagen);
                };

                if (control != boton)
                {
                    control.Click += (sender, e) =>
                    {
                        boton.PerformClick();
                    };
                }
            }

            panel.MouseEnter += (sender, e) =>
            {
                panel.BackColor = tarjetaHover;
                imagen.BackColor = tarjetaHover;
            };

            panel.MouseLeave += (sender, e) =>
            {
                RestaurarTarjeta(panel, imagen);
            };

            panel.Click += (sender, e) =>
            {
                boton.PerformClick();
            };

            pnlContenido.Controls.Add(panel);
        }

        private void RestaurarTarjeta(
            Panel panel,
            PictureBox imagen)
        {
            Point posicion = panel.PointToClient(Cursor.Position);

            if (!panel.ClientRectangle.Contains(posicion))
            {
                panel.BackColor = tarjeta;
                imagen.BackColor = tarjeta;
            }
        }

        private void DistribuirControles()
        {
            int ancho = pnlContenido.ClientSize.Width;
            int alto = pnlContenido.ClientSize.Height;

            if (ancho < 100 || alto < 100)
                return;

            int espacio = 30;

            int anchoTarjeta = Math.Min(
                340,
                (ancho - 120 - espacio * 2) / 3
            );

            anchoTarjeta = Math.Max(200, anchoTarjeta);

            int altoTarjeta = Math.Min(
                anchoTarjeta + 100,
                alto - 160
            );

            altoTarjeta = Math.Max(260, altoTarjeta);

            int anchoTotal =
                anchoTarjeta * 3 + espacio * 2;

            int inicioX = (ancho - anchoTotal) / 2;

            int altoTotal = altoTarjeta + 125;

            int inicioY = Math.Max(
                10,
                (alto - altoTotal) / 2
            );

            lblBienvenida.SetBounds(
                0,
                inicioY,
                ancho,
                55
            );

            lblSubtitulo.SetBounds(
                0,
                inicioY + 55,
                ancho,
                30
            );

            linea.Location = new Point(
                (ancho - linea.Width) / 2,
                inicioY + 95
            );

            int posicionY = inicioY + 125;

            tarjetaAlmacen.SetBounds(
                inicioX,
                posicionY,
                anchoTarjeta,
                altoTarjeta
            );

            tarjetaAdopcion.SetBounds(
                inicioX + anchoTarjeta + espacio,
                posicionY,
                anchoTarjeta,
                altoTarjeta
            );

            tarjetaSolicitudes.SetBounds(
                inicioX + (anchoTarjeta + espacio) * 2,
                posicionY,
                anchoTarjeta,
                altoTarjeta
            );
        }

        private void Redondear(Control control, int radio)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            int diametro = radio * 2;

            using (GraphicsPath ruta = new GraphicsPath())
            {
                ruta.AddArc(
                    0, 0,
                    diametro, diametro,
                    180, 90
                );

                ruta.AddArc(
                    control.Width - diametro, 0,
                    diametro, diametro,
                    270, 90
                );

                ruta.AddArc(
                    control.Width - diametro,
                    control.Height - diametro,
                    diametro, diametro,
                    0, 90
                );

                ruta.AddArc(
                    0,
                    control.Height - diametro,
                    diametro, diametro,
                    90, 90
                );

                ruta.CloseFigure();

                Region anterior = control.Region;

                control.Region = new Region(ruta);

                anterior?.Dispose();
            }
        }

        private async void VerificarConexion()
        {
            try
            {
                using (SqlConnection con = Conexion.ObtenerConexion())
                {
                    await con.OpenAsync();

                    if (IsDisposed)
                        return;

                    lblConexion.Text = "●  Base de datos conectada";
                    lblConexion.ForeColor = Color.LightGreen;
                }
            }
            catch
            {
                if (IsDisposed)
                    return;

                lblConexion.Text = "●  Sin conexión a SQL Server";
                lblConexion.ForeColor = Color.Salmon;
            }
        }

        private void btnAdopcion_Click(object sender, EventArgs e)
        {
            CentroDeAdopcion.FormCentroAdopciones formulario =
                new CentroDeAdopcion.FormCentroAdopciones();

            formulario.FormClosed += (s, args) =>
            {
                if (!IsDisposed)
                {
                    Show();
                    Activate();
                    VerificarConexion();
                }
            };

            formulario.Show();
            Hide();
        }

        private void btnAlmacen_Click(object sender, EventArgs e)
        {
            almacen almacenForm = new almacen();

            almacenForm.FormClosed += (s, args) =>
            {
                if (!IsDisposed)
                {
                    Show();
                    Activate();
                    VerificarConexion();
                }
            };

            almacenForm.Show();
            Hide();
        }

        private void btnSolicitudes_Click(object sender, EventArgs e)
        {
            using (ProyectoIntegrador.FrmSolicitudes solicitudes =
                new ProyectoIntegrador.FrmSolicitudes())
            {
                solicitudes.ShowDialog(this);
            }

            VerificarConexion();
        }
    }
}


using ProyectoIntegrador.Formularios;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using ProyectoIntegrador.Servicios;
using System.Windows.Forms;

namespace ProyectoIntegrador.CentroDeAdopcion
{
    public partial class FormCentroAdopciones : Form
    {
        private readonly Dictionary<string, Label> etiquetasEstado = new Dictionary<string, Label>();

        public FormCentroAdopciones()
        {
            InitializeComponent();

            ConstruirInterfaz();
            Shown += (sender, e) => { CargarNuevosGatos(); ActualizarEstados(); };
        }



        private void ConstruirInterfaz()
        {
            SuspendLayout();

            Text = "HOMESAFE - Centro de Adopciones";
            MinimumSize = new Size(850, 600);
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(18, 35, 82);
            Font = new Font("Segoe UI", 10);
            DoubleBuffered = true;

            Panel encabezado = new Panel();
            encabezado.Dock = DockStyle.Top;
            encabezado.Height = 100;
            encabezado.BackColor = Color.FromArgb(12, 25, 58);

            Label titulo = new Label();
            titulo.Text = "Centro de Adopciones";
            titulo.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            titulo.ForeColor = Color.White;
            titulo.AutoSize = true;
            titulo.Location = new Point(30, 12);

            Label subtitulo = new Label();
            subtitulo.Text = "Encuentra a tu nuevo compañero de vida";
            subtitulo.ForeColor = Color.Gainsboro;
            subtitulo.AutoSize = true;
            subtitulo.Location = new Point(35, 60);

            Button volver = new Button();
            volver.Text = "← Volver al inicio";
            volver.Dock = DockStyle.Right;
            volver.Width = 180;
            volver.BackColor = Color.FromArgb(12, 25, 58);
            volver.ForeColor = Color.White;
            volver.FlatStyle = FlatStyle.Flat;
            volver.FlatAppearance.BorderSize = 0;
            volver.Cursor = Cursors.Hand;
            volver.Click += (sender, e) => Close();

            encabezado.Controls.Add(titulo);
            encabezado.Controls.Add(subtitulo);
            encabezado.Controls.Add(volver);

            Panel administracion = new Panel();
            administracion.Dock = DockStyle.Top;
            administracion.Height = 65;
            administracion.Padding = new Padding(20, 12, 20, 12);
            administracion.BackColor = Color.FromArgb(18, 35, 82);

            Button btnAgregar = new Button();
            btnAgregar.Text = "+ Añadir gato";
            btnAgregar.Dock = DockStyle.Right;
            btnAgregar.Width = 150;
            btnAgregar.BackColor = Color.FromArgb(233, 198, 92);
            btnAgregar.ForeColor = Color.FromArgb(12, 25, 58);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.Click += (sender, e) => AgregarGato();

            Button btnQuitar = new Button();
            btnQuitar.Text = "- Quitar gato";
            btnQuitar.Dock = DockStyle.Right;
            btnQuitar.Width = 150;
            btnQuitar.BackColor = Color.FromArgb(170, 45, 55);
            btnQuitar.ForeColor = Color.White;
            btnQuitar.FlatStyle = FlatStyle.Flat;
            btnQuitar.FlatAppearance.BorderSize = 0;
            btnQuitar.Cursor = Cursors.Hand;
            btnQuitar.Click += (sender, e) => QuitarGato();

            Panel espacio = new Panel();
            espacio.Dock = DockStyle.Right;
            espacio.Width = 12;

            administracion.Controls.Add(btnAgregar);
            administracion.Controls.Add(espacio);
            administracion.Controls.Add(btnQuitar);

            FlowLayoutPanel catalogo = new FlowLayoutPanel();
            catalogo.Name = "flpCatalogo";
            catalogo.Dock = DockStyle.Fill;
            catalogo.BackColor = Color.FromArgb(18, 35, 82);
            catalogo.AutoScroll = true;
            catalogo.WrapContents = true;
            catalogo.FlowDirection = FlowDirection.LeftToRight;
            catalogo.Padding = new Padding(20);

            Controls.Add(catalogo);
            Controls.Add(administracion);
            Controls.Add(encabezado);

            catalogo.SuspendLayout();



            // CREAR TARJETAS DE GATITOS

            CrearTarjeta(
                "Mamy",
                "GAT001",
                Properties.Resources.GAT001,
                "Hembra",
                "Por confirmar",
                "Por confirmar",
                "Rescatada junto a sus crías recién nacidas. Fue acogida en Mishin para recibir cuidados y encontrar un hogar seguro."
            );
            CrearTarjeta(
                "Taranjosito",
                "GAT002",
                Properties.Resources.GAT002,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su historia y personalidad pendiente de confirmar."
            );
            CrearTarjeta(
                "Nena de Mamy",
                "GAT003",
                Properties.Resources.GAT003,
                "Hembra",
                "Por confirmar",
                "Por confirmar",
                "Es una de las crías de Mamy. Su información sobre personalidad y cuidados está pendiente de completar."
            );




            CrearTarjeta(
                "Bebe beis",
                "GAT004",
                Properties.Resources.GAT004,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su historia, personalidad y cuidados pendiente de confirmar."
            );
            CrearTarjeta(
                "Batman",
                "GAT005",
                Properties.Resources.GAT005,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su historia, personalidad y cuidados pendiente de confirmar."
            );
            CrearTarjeta(
                "Bebote (Lémur)",
                "GAT006",
                Properties.Resources.GAT006,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su historia, personalidad y cuidados pendiente de confirmar."
            );




            CrearTarjeta(
                "Figaro",
                "GAT007",
                Properties.Resources.GAT007,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su historia, personalidad y cuidados pendiente de confirmar."
            );
            CrearTarjeta(
                "Bebote de Mamy",
                "GAT008",
                Properties.Resources.GAT008,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "No se deja agarrar fácilmente, pero es un buen apoyo emocional para otros gatos. Necesita paciencia y un hogar que respete su espacio."
            );
            CrearTarjeta(
                "Cleo",
                "GAT009",
                Properties.Resources.GAT009,
                "Hembra",
                "1 año",
                "Por confirmar",
                "Es una gata que forma parte de la familia de Mishin. Tiene una hija adoptiva y una hijita muy amorosa. Su historia refleja el vínculo que puede formarse entre gatos."
            );




            CrearTarjeta(
                "Pulguita",
                "GAT010",
                Properties.Resources.GAT010,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Pulguita ya fue adoptada. Su ficha puede conservarse como parte del historial de Mishin."
            );
            CrearTarjeta(
                "Luna",
                "GAT011",
                Properties.Resources.GAT011,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su historia, personalidad y cuidados pendiente de confirmar."
            );
            CrearTarjeta(
                "Che",
                "GAT012",
                Properties.Resources.GAT012,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su historia, personalidad y cuidados pendiente de confirmar."
            );


            CrearTarjeta(
                "Golda",
                "GAT013",
                Properties.Resources.GAT013,
                "Por confirmar",
                "2 años",
                "Por confirmar",
                "Forma parte de los gatitos rescatados junto a la familia de Cleo. Su historia y personalidad están pendientes de completar."
            );

            CrearTarjeta(
                "Cerquilla",
                "GAT014",
                Properties.Resources.GAT014,
                "Hembra",
                "Entre 2 y 4 años",
                "Por confirmar",
                "Es una gatita muy tranquila, le encanta el Churu y suele recibir molestias de las otras gatas. Necesita un hogar tranquilo y cariñoso."
            );
            CrearTarjeta(
                "Picolino",
                "GAT015",
                Properties.Resources.GAT015,
                "Macho",
                "9 meses",
                "Sí",
                "Es un gato de gran tamaño, muy manso y tranquilo. Está esterilizado y puede ser un excelente compañero."
            );




            CrearTarjeta(
                "Malita Mayor",
                "GAT016",
                Properties.Resources.GAT016,
                "Por confirmar",
                "9 meses",
                "Sí",
                "Es una gatita de 9 meses, esterilizada y vacunada. Está bajo el cuidado de Mishin y busca un hogar responsable."
            );
            CrearTarjeta(
                "Pelusa",
                "GAT017",
                Properties.Resources.GAT017,
                "Por confirmar",
                "9 meses",
                "Sí",
                "Es una gatita de 9 meses, esterilizada y vacunada. Se encuentra bajo el cuidado de Mishin."
            );
            CrearTarjeta(
                "Negrita",
                "GAT018",
                Properties.Resources.GAT018,
                "Hembra",
                "9 meses",
                "Sí",
                "Es una gatita de 9 meses, esterilizada y vacunada. Se encuentra bajo el cuidado de Mishin."
            );




            CrearTarjeta(
                "Negrito",
                "GAT019",
                Properties.Resources.GAT019,
                "Macho",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su edad, personalidad y cuidados pendiente de confirmar."
            );
            CrearTarjeta(
                "Clefy",
                "GAT020",
                Properties.Resources.GAT020,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su historia, personalidad y cuidados pendiente de confirmar."
            );
            CrearTarjeta(
                "Orejones",
                "GAT021",
                Properties.Resources.GAT021,
                "Por confirmar",
                "2 meses y medio",
                "No aplica por ahora",
                "Forma parte de un grupo de cuatro bebés. Son gatitos juguetones que todavía necesitan cuidados y atención mientras crecen."
            );



            CrearTarjeta(
                "Señora Gata Chismosa",
                "GAT022",
                Properties.Resources.GAT022,
                "Hembra",
                "Por confirmar",
                "Por confirmar",
                "Es conocida como la Señora Gata Chismosa. Suele observar lo que sucede desde el balcón."
            );
            CrearTarjeta(
                "Mamita",
                "GAT023",
                Properties.Resources.GAT023,
                "Hembra",
                "Por confirmar",
                "Por confirmar",
                "Es una mamá muy amorosa y cuidadosa. Tuvo cinco bebés, es muy limpia y los atiende constantemente. Sus crías estarán disponibles para adopción cuando cumplan tres meses."
            );
            CrearTarjeta(
                "Gatito rescatado",
                "GAT024",
                Properties.Resources.GAT024,
                "Por confirmar",
                "Por confirmar",
                "Por confirmar",
                "Información sobre su nombre, historia y características pendiente de identificar."
            );

            catalogo.ResumeLayout(true);
            ResumeLayout(true);



        }


        private void CrearTarjeta(
            string nombre,
            string codigo,
            Image fotografia,
            string sexo,
            string edad,
            string esterilizacion,
            string descripcion)
        {
            FlowLayoutPanel catalogo = Controls
                .Find("flpCatalogo", true)
                .FirstOrDefault() as FlowLayoutPanel;

            if (catalogo == null)
                return;

            Panel tarjeta = new Panel();
            tarjeta.Size = new Size(245, 340);
            tarjeta.BackColor = Color.FromArgb(27, 48, 96);
            tarjeta.Margin = new Padding(12);

            PictureBox foto = new PictureBox();
            foto.Size = new Size(215, 165);
            foto.Location = new Point(15, 15);
            foto.SizeMode = PictureBoxSizeMode.Zoom;

            if (fotografia != null)
            {
                Bitmap miniatura = CrearMiniatura(fotografia, 430, 330);
                foto.Image = miniatura;

                foto.Disposed += (sender, e) =>
                {
                    miniatura.Dispose();
                };
            }

            Label lblNombre = new Label();
            lblNombre.Text = nombre;
            lblNombre.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblNombre.ForeColor = Color.White;
            lblNombre.Location = new Point(15, 190);
            lblNombre.Size = new Size(215, 35);
            lblNombre.AutoEllipsis = true;

            Label lblCodigo = new Label();
            lblCodigo.Text = codigo;
            lblCodigo.Font = new Font("Segoe UI", 10);
            lblCodigo.ForeColor = Color.FromArgb(190, 203, 225);
            lblCodigo.Location = new Point(15, 225);
            lblCodigo.AutoSize = true;

            Label lblEstado = new Label();
            lblEstado.Text = "Consultando estado...";
            lblEstado.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblEstado.ForeColor = Color.Gainsboro;
            lblEstado.SetBounds(15, 252, 215, 25);
            etiquetasEstado.Add(codigo, lblEstado);
            tarjeta.Controls.Add(lblEstado);

            Button btnDetalles = new Button();
            btnDetalles.Text = "Ver detalles  →";
            btnDetalles.Size = new Size(215, 38);
            btnDetalles.Location = new Point(15, 290);
            btnDetalles.BackColor = Color.FromArgb(18, 35, 82);
            btnDetalles.ForeColor = Color.White;
            btnDetalles.FlatStyle = FlatStyle.Flat;
            btnDetalles.FlatAppearance.BorderSize = 0;
            btnDetalles.Cursor = Cursors.Hand;

            btnDetalles.Click += (sender, e) =>
            {
                using (FormDetallesGato detalles = new FormDetallesGato(
                    nombre,
                    codigo,
                    fotografia,
                    sexo,
                    edad,
                    esterilizacion,
                    descripcion))
                {
                    detalles.ShowDialog(this);
                }
                ActualizarEstados();
            };

            tarjeta.Controls.Add(foto);
            tarjeta.Controls.Add(lblNombre);
            tarjeta.Controls.Add(lblCodigo);
            tarjeta.Controls.Add(btnDetalles);

            catalogo.Controls.Add(tarjeta);
        }


        private string CarpetaFotos => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HOMESAFE", "Fotografias");

        private void CargarNuevosGatos()
        {
            try
            {
                using var conexion = Conexion.ObtenerConexion();
                conexion.Open();
                using var comando = new SqlCommand(@"SELECT codigo_gato, nombre, edad, sexo, esterilizado
                    FROM dbo.GATOS ORDER BY id_gato", conexion);
                using var lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    string codigo = lector.GetString(0).Trim();
                    if (etiquetasEstado.ContainsKey(codigo)) continue;
                    string ruta = Path.Combine(CarpetaFotos, codigo + ".jpg");
                    Bitmap imagen = new Bitmap(320, 240);
                    using (Graphics g = Graphics.FromImage(imagen))
                    {
                        g.Clear(Color.Gainsboro);
                        g.DrawString("Sin fotografía", SystemFonts.DefaultFont, Brushes.DimGray, 95, 110);
                    }
                    if (File.Exists(ruta))
                    {
                        try
                        {
                            using var original = Image.FromFile(ruta);
                            var copia = new Bitmap(original);
                            imagen.Dispose();
                            imagen = copia;
                        }
                        catch (Exception) { }
                    }
                    CrearTarjeta(lector.GetString(1), codigo, imagen,
                        lector.IsDBNull(3) ? "Por confirmar" : lector.GetString(3),
                        lector.IsDBNull(2) ? "Por confirmar" : lector.GetInt32(2) + " años",
                        lector.IsDBNull(4) ? "Por confirmar" : lector.GetBoolean(4) ? "Sí" : "No",
                        "Información adicional pendiente de completar.");
                    etiquetasEstado[codigo].Parent.Disposed += (sender, e) => imagen.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "No se pudieron cargar los gatos: " + ex.Message);
            }
        }

        private void AgregarGato()
        {
            using var ventana = new Form();
            ventana.Text = "HOMESAFE - Añadir gato";
            ventana.ClientSize = new Size(520, 460);
            ventana.StartPosition = FormStartPosition.CenterParent;
            ventana.FormBorderStyle = FormBorderStyle.FixedDialog;
            ventana.MaximizeBox = false;
            ventana.MinimizeBox = false;
            ventana.BackColor = Color.FromArgb(18, 35, 82);
            ventana.ForeColor = Color.White;
            ventana.Font = new Font("Segoe UI", 10);
            var nombre = new TextBox { MaxLength = 100 };
            var edad = new TextBox { MaxLength = 2 };
            var sexo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            var vacuna = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            var esteril = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
            sexo.Items.AddRange(new object[] { "Por confirmar", "Macho", "Hembra" });
            vacuna.Items.AddRange(new object[] { "Por confirmar", "Sí", "No" });
            esteril.Items.AddRange(new object[] { "Por confirmar", "Sí", "No" });
            sexo.SelectedIndex = vacuna.SelectedIndex = esteril.SelectedIndex = 0;
            void Campo(string texto, Control control, int y)
            {
                ventana.Controls.Add(new Label { Text = texto, Location = new Point(20, y), AutoSize = true });
                control.SetBounds(20, y + 23, 230, 30);
                ventana.Controls.Add(control);
            }
            Campo("Nombre *", nombre, 20);
            Campo("Edad en años (opcional)", edad, 85);
            Campo("Sexo", sexo, 150);
            Campo("Vacunado", vacuna, 215);
            Campo("Esterilizado", esteril, 280);
            using var vista = new PictureBox { SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White };
            vista.SetBounds(275, 25, 225, 235);
            ventana.Controls.Add(vista);
            Bitmap? foto = null;
            var elegir = new Button { Text = "Seleccionar fotografía", ForeColor = Color.Black };
            elegir.SetBounds(275, 275, 225, 40);
            ventana.Controls.Add(elegir);
            elegir.Click += (sender, e) =>
            {
                using var dialogo = new OpenFileDialog { Filter = "Imágenes|*.jpg;*.jpeg;*.png" };
                if (dialogo.ShowDialog(ventana) != DialogResult.OK) return;
                try
                {
                    if (new FileInfo(dialogo.FileName).Length > 20 * 1024 * 1024)
                        throw new Exception("Seleccione una imagen de hasta 20 MB.");
                    using var original = Image.FromFile(dialogo.FileName);
                    if ((long)original.Width * original.Height > 60000000)
                        throw new Exception("La imagen supera los 60 megapíxeles.");
                    var nueva = CrearMiniatura(original, 800, 800);
                    vista.Image = null;
                    foto?.Dispose();
                    foto = nueva;
                    vista.Image = foto;
                }
                catch (Exception ex) { MessageBox.Show(ventana, ex.Message); }
            };
            var guardar = new Button { Text = "Registrar gato", BackColor = Color.FromArgb(233, 198, 92), ForeColor = Color.Black };
            guardar.SetBounds(275, 380, 225, 45);
            ventana.Controls.Add(guardar);
            guardar.Click += (sender, e) =>
            {
                int anios = 0;
                if (string.IsNullOrWhiteSpace(nombre.Text) || foto == null ||
                    (edad.Text.Trim() != "" && (!int.TryParse(edad.Text, out anios) || anios < 0 || anios > 35)))
                {
                    MessageBox.Show(ventana, "Ingrese nombre, fotografía y una edad válida (0 a 35 años) o déjela vacía.");
                    return;
                }
                string? ruta = null;
                bool archivoCreado = false;
                bool confirmado = false;
                try
                {
                    Directory.CreateDirectory(CarpetaFotos);
                    using var conexion = Conexion.ObtenerConexion();
                    conexion.Open();
                    using var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable);
                    using var siguiente = new SqlCommand(@"SELECT CASE WHEN ISNULL(MAX(TRY_CONVERT(int, SUBSTRING(codigo_gato,4,17))),0) > IDENT_CURRENT('dbo.GATOS') THEN ISNULL(MAX(TRY_CONVERT(int, SUBSTRING(codigo_gato,4,17))),0)+1 ELSE CONVERT(int, IDENT_CURRENT('dbo.GATOS'))+1 END
                        FROM dbo.GATOS WITH (UPDLOCK,HOLDLOCK) WHERE codigo_gato LIKE 'GAT%'", conexion, transaccion);
                    int numero = Math.Max(25, Convert.ToInt32(siguiente.ExecuteScalar()));
                    string codigo;
                    do { codigo = "GAT" + numero.ToString("D3"); numero++; ruta = Path.Combine(CarpetaFotos, codigo + ".jpg"); }
                    while (File.Exists(ruta));
                    using var comando = new SqlCommand(@"INSERT INTO dbo.GATOS
                        (codigo_gato,nombre,edad,sexo,vacunado,esterilizado,fecha_ingreso,id_albergue,estado_adopcion)
                        VALUES (@codigo,@nombre,@edad,@sexo,@vacuna,@esteril,CAST(GETDATE() AS date),1,'Disponible')", conexion, transaccion);
                    comando.Parameters.Add("@codigo", SqlDbType.VarChar, 20).Value = codigo;
                    comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100).Value = nombre.Text.Trim();
                    comando.Parameters.Add("@edad", SqlDbType.Int).Value = edad.Text.Trim() == "" ? (object)DBNull.Value : anios;
                    comando.Parameters.Add("@sexo", SqlDbType.VarChar, 20).Value = sexo.SelectedIndex == 0 ? (object)DBNull.Value : sexo.Text;
                    comando.Parameters.Add("@vacuna", SqlDbType.Bit).Value = vacuna.SelectedIndex == 0 ? (object)DBNull.Value : vacuna.SelectedIndex == 1;
                    comando.Parameters.Add("@esteril", SqlDbType.Bit).Value = esteril.SelectedIndex == 0 ? (object)DBNull.Value : esteril.SelectedIndex == 1;
                    comando.ExecuteNonQuery();
                    var codec = ImageCodecInfo.GetImageEncoders().First(x => x.FormatID == ImageFormat.Jpeg.Guid);
                    using var parametros = new EncoderParameters(1);
                    parametros.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 85L);
                    using (var archivo = new FileStream(ruta, FileMode.CreateNew, FileAccess.Write))
                    {
                        archivoCreado = true;
                        foto.Save(archivo, codec, parametros);
                    }
                    transaccion.Commit();
                    confirmado = true;
                    ventana.DialogResult = DialogResult.OK;
                }
                catch (Exception ex)
                {
                    if (!confirmado && archivoCreado && ruta != null)
                    {
                        try { File.Delete(ruta); } catch (Exception) { }
                    }
                    MessageBox.Show(ventana, "No se pudo registrar: " + ex.Message);
                }
            };
            try
            {
                if (ventana.ShowDialog(this) == DialogResult.OK)
                {
                    CargarNuevosGatos();
                    ActualizarEstados();
                    MessageBox.Show(this, "Gato registrado correctamente.");
                }
            }
            finally { vista.Image = null; foto?.Dispose(); }
        }

        private void RetirarTarjeta(string codigo)
        {
            if (!etiquetasEstado.TryGetValue(codigo, out var etiqueta)) return;
            Control? tarjeta = etiqueta.Parent;
            etiquetasEstado.Remove(codigo);
            if (tarjeta != null)
            {
                tarjeta.Parent?.Controls.Remove(tarjeta);
                tarjeta.Dispose();
            }
        }

        private void QuitarGato()
        {
            try
            {
                var tabla = new DataTable();
                using (var conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();
                    using var comando = new SqlCommand(@"SELECT id_gato, codigo_gato, nombre, estado_adopcion
                        FROM dbo.GATOS ORDER BY codigo_gato", conexion);
                    using var lector = comando.ExecuteReader();
                    tabla.Load(lector);
                }
                using var ventana = new Form
                {
                    Text = "HOMESAFE - Quitar gato",
                    ClientSize = new Size(700, 460),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Color.FromArgb(18, 35, 82),
                    ForeColor = Color.White
                };
                var buscar = new TextBox { PlaceholderText = "Buscar por nombre o código" };
                buscar.SetBounds(20, 20, 660, 30);
                var lista = new DataGridView
                {
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    AutoGenerateColumns = false
                };
                lista.SetBounds(20, 65, 660, 320);
                lista.ForeColor = Color.Black;
                lista.DefaultCellStyle.ForeColor = Color.Black;
                lista.DefaultCellStyle.BackColor = Color.White;
                lista.DefaultCellStyle.SelectionForeColor = Color.White;
                lista.DefaultCellStyle.SelectionBackColor = Color.FromArgb(36, 61, 115);
                lista.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 244, 250);
                lista.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
                lista.EnableHeadersVisualStyles = false;
                lista.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 48, 96);
                lista.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                lista.Columns.Add(new DataGridViewTextBoxColumn { Name = "id_gato", DataPropertyName = "id_gato", Visible = false });
                lista.Columns.Add(new DataGridViewTextBoxColumn { Name = "codigo_gato", DataPropertyName = "codigo_gato", HeaderText = "Código" });
                lista.Columns.Add(new DataGridViewTextBoxColumn { Name = "nombre", DataPropertyName = "nombre", HeaderText = "Nombre" });
                lista.Columns.Add(new DataGridViewTextBoxColumn { Name = "estado_adopcion", DataPropertyName = "estado_adopcion", HeaderText = "Estado" });
                ventana.Controls.Add(lista);
                lista.DataSource = tabla.DefaultView;
                ventana.ShowInTaskbar = true;
                ventana.Shown += (sender, e) => ventana.Activate();
                buscar.TextChanged += (sender, e) =>
                {
                    string filtro = buscar.Text.Trim().Replace("'", "''");
                    filtro = string.Concat(filtro.Select(c => c == '[' ? "[[]" : c == ']' ? "[]]" : c == '%' ? "[%]" : c == '*' ? "[*]" : c.ToString()));
                    tabla.DefaultView.RowFilter = "nombre LIKE '%" + filtro + "%' OR codigo_gato LIKE '%" + filtro + "%'";
                };
                var quitar = new Button { Text = "Eliminar gato", BackColor = Color.FromArgb(170, 45, 55), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                quitar.SetBounds(490, 400, 190, 40);
                ventana.Controls.AddRange(new Control[] { buscar, quitar });
                quitar.Click += (sender, e) =>
                {
                    if (lista.SelectedRows.Count != 1) return;
                    var fila = lista.SelectedRows[0];
                    int id = Convert.ToInt32(fila.Cells["id_gato"].Value);
                    string codigo = Convert.ToString(fila.Cells["codigo_gato"].Value) ?? "";
                    string nombre = Convert.ToString(fila.Cells["nombre"].Value) ?? "";
                    if (MessageBox.Show(ventana, "¿Eliminar definitivamente a " + nombre + " (" + codigo + ")?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                    try
                    {
                        using var conexion = Conexion.ObtenerConexion();
                        conexion.Open();
                        using var transaccion = conexion.BeginTransaction(IsolationLevel.Serializable);
                        using var comando = new SqlCommand(@"DELETE FROM dbo.GATOS WHERE id_gato = @id AND codigo_gato = @codigo
                            AND NOT EXISTS (SELECT 1 FROM dbo.SOLICITUD WHERE id_gato = @id)
                            AND NOT EXISTS (SELECT 1 FROM dbo.ADOPCION WHERE id_gato = @id);
                            SELECT @@ROWCOUNT;", conexion, transaccion);
                        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        comando.Parameters.Add("@codigo", SqlDbType.VarChar, 20).Value = codigo;
                        if (Convert.ToInt32(comando.ExecuteScalar()) != 1)
                        {
                            transaccion.Rollback();
                            MessageBox.Show(ventana, "No se puede eliminar: el gato tiene historial o ya no existe.");
                            return;
                        }
                        transaccion.Commit();
                    }
                    catch (Exception ex) { MessageBox.Show(ventana, "No se pudo eliminar: " + ex.Message); return; }
                    RetirarTarjeta(codigo);
                    string aviso = "Gato eliminado correctamente.";
                    try
                    {
                        if (codigo.StartsWith("GAT", StringComparison.Ordinal) && int.TryParse(codigo.Substring(3), out _))
                            File.Delete(Path.Combine(CarpetaFotos, codigo + ".jpg"));
                    }
                    catch (Exception) { aviso += " No se pudo retirar la fotografía local."; }
                    MessageBox.Show(ventana, aviso);
                    ventana.DialogResult = DialogResult.OK;
                };
                ventana.ShowDialog(this);
            }
            catch (Exception ex) { MessageBox.Show(this, "No se pudo abrir la lista: " + ex.Message); }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    Show();
                    Activate();
                }
            }
        }

        private void ActualizarEstados()
        {
            foreach (Label etiqueta in etiquetasEstado.Values)
            {
                etiqueta.Text = "Estado no confirmado";
                etiqueta.ForeColor = Color.Gainsboro;
            }

            try
            {
                using (SqlConnection conexion = Conexion.ObtenerConexion())
                {
                    conexion.Open();
                    using (SqlCommand comando = new SqlCommand(
                        "SELECT codigo_gato, estado_adopcion FROM dbo.GATOS", conexion))
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        var existentes = new HashSet<string>();
                        while (lector.Read())
                        {
                            string codigo = lector.GetString(0).Trim();
                            existentes.Add(codigo);
                            string estado = lector.GetString(1).Trim();
                            if (!etiquetasEstado.TryGetValue(codigo, out var etiqueta))
                                continue;

                            etiqueta.Text = estado;
                            switch (estado)
                            {
                                case "Disponible":
                                    etiqueta.ForeColor = Color.FromArgb(108, 221, 160);
                                    break;
                                case "En proceso":
                                    etiqueta.ForeColor = Color.FromArgb(233, 198, 92);
                                    break;
                                default:
                                    etiqueta.ForeColor = Color.FromArgb(190, 203, 225);
                                    break;
                            }
                        }
                        foreach (string codigo in etiquetasEstado.Keys.ToArray())
                            if (!existentes.Contains(codigo)) RetirarTarjeta(codigo);
                    }
                }
            }
            catch (Exception ex)
            {
                foreach (Label etiqueta in etiquetasEstado.Values)
                {
                    etiqueta.Text = "Estado no confirmado";
                    etiqueta.ForeColor = Color.Gainsboro;
                }
                MessageBox.Show(this, "No se pudieron consultar los estados: " + ex.Message,
                    "Centro de adopciones", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Bitmap CrearMiniatura(Image original, int ancho, int alto)
        {
            float escala = Math.Min(
                (float)ancho / original.Width,
                (float)alto / original.Height
            );

            escala = Math.Min(escala, 1f);

            int nuevoAncho = Math.Max(1, (int)(original.Width * escala));
            int nuevoAlto = Math.Max(1, (int)(original.Height * escala));

            Bitmap miniatura = new Bitmap(nuevoAncho, nuevoAlto);

            using (Graphics g = Graphics.FromImage(miniatura))
            {
                g.InterpolationMode =
                    System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                g.DrawImage(original, 0, 0, nuevoAncho, nuevoAlto);
            }

            return miniatura;
        }



        private void VolverAlInicio()
        {
            ProyectoIntegrador.Formularios.FrmMenuPrincipal menu =
                Application.OpenForms
                .OfType<ProyectoIntegrador.Formularios.FrmMenuPrincipal>()
                .FirstOrDefault();

            if (menu != null)
            {
                menu.Show();
                this.Close();
            }
        }
        // MÉTODOS PARA CONSERVAR LOS EVENTOS DEL DISEÑADOR

        private void FormCentroAdopciones_Load(object sender, EventArgs e) { }

        private void buttonVolverInicio1_Click(object sender, EventArgs e)
        {
            VolverAlInicio();
        }

        private void buttonAdoptar1_Click(object sender, EventArgs e) { }

        private void button3_Click(object sender, EventArgs e) { }

        private void label11_Click(object sender, EventArgs e) { }

        private void button4_Click(object sender, EventArgs e) { }

        private void pictureBox4_Click(object sender, EventArgs e) { }

        private void flpGatosfondo_Paint(object sender, PaintEventArgs e) { }
    }
}

using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ProyectoIntegrador.Servicios;

namespace ProyectoIntegrador.Formularios
{
    public class almacen : Form
    {
        private readonly Color fondo =
            Color.FromArgb(18, 35, 82);

        private readonly Color encabezado =
            Color.FromArgb(12, 25, 58);

        private readonly Color tarjeta =
            Color.FromArgb(27, 48, 96);

        private readonly Color amarillo =
            Color.FromArgb(233, 198, 92);

        private Circulo circuloStock = new Circulo();
        private Circulo circuloDias = new Circulo();
        private NumericUpDown nudGatos = new NumericUpDown();
        private DataGridView dgvHistorial = new DataGridView();
        private Label lblRegistros = new Label();

        private decimal stock = 0;
        private int numeroGatos = 0;
        private readonly decimal consumoGato = 0.25m;

        public almacen()
        {
            CrearVentana();
            CargarGatos();
            CargarStock();
            CargarHistorial();
        }

        private void CargarGatos()
        {
            try
            {
                using (SqlConnection con =
                    Conexion.ObtenerConexion())
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM GATOS", con))
                    {
                        numeroGatos = Convert.ToInt32(
                            cmd.ExecuteScalar());
                    }
                }

                nudGatos.Value = numeroGatos;
                CalcularPrediccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar gatos: " + ex.Message);
            }
        }

        private void CargarStock()
        {
            try
            {
                using (SqlConnection con =
                    Conexion.ObtenerConexion())
                {
                    con.Open();

                    string sql =
                        "SELECT cantidad_kg FROM ALMACEN " +
                        "WHERE id_almacen = 1";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, con))
                    {
                        object resultado = cmd.ExecuteScalar();

                        if (resultado == null ||
                            resultado == DBNull.Value)
                        {
                            MessageBox.Show(
                                "No existe el registro del almacén.");
                            return;
                        }

                        stock = Convert.ToDecimal(resultado);
                    }
                }

                CalcularPrediccion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar almacén: " + ex.Message);
            }
        }

        private void CalcularPrediccion()
        {
            decimal consumoDiario =
                numeroGatos * consumoGato;

            decimal diasRestantes = 0;

            if (consumoDiario > 0)
            {
                diasRestantes = stock / consumoDiario;
            }

            circuloStock.Valor =
                stock.ToString("0.##") + " Kg";

            circuloDias.Valor =
                numeroGatos > 0
                ? diasRestantes.ToString("0.0") + " días"
                : "N/D";
        }

        private bool RegistrarMovimiento(
            decimal cantidad,
            string tipo)
        {
            if (cantidad <= 0 ||
                (tipo != "Entrada" && tipo != "Salida"))
            {
                MessageBox.Show("Movimiento no válido.");
                return false;
            }

            try
            {
                using (SqlConnection con =
                    Conexion.ObtenerConexion())
                {
                    con.Open();

                    using (SqlTransaction transaccion =
                        con.BeginTransaction())
                    {
                        try
                        {
                            string sql = @"
DECLARE @idAlimento INT;

SELECT @idAlimento = MIN(id_alimento)
FROM ALIMENTO
WHERE tipo_alimento = 'Croquetas'
AND unidad_medida = 'Kg';

IF @idAlimento IS NULL
    THROW 50001, 'No existe el alimento Croquetas en Kg.', 1;

DECLARE @Movimiento TABLE (
    IdAlmacen INT,
    StockAnterior DECIMAL(12,2),
    StockFinal DECIMAL(12,2)
);

UPDATE ALMACEN
SET cantidad_kg =
    CASE
        WHEN @tipo = 'Entrada'
        THEN cantidad_kg + @cantidad
        ELSE cantidad_kg - @cantidad
    END
OUTPUT
    inserted.id_almacen,
    deleted.cantidad_kg,
    inserted.cantidad_kg
INTO @Movimiento
WHERE id_almacen = 1
AND (
    @tipo = 'Entrada'
    OR cantidad_kg >= @cantidad
);

INSERT INTO MOVIMIENTO_INVENTARIO (
    fecha_hora,
    tipo_movimiento,
    cantidad,
    motivo,
    id_alimento,
    id_voluntario,
    id_donacion,
    stock_anterior,
    stock_final
)
SELECT
    GETDATE(),
    @tipo,
    @cantidad,
    CASE WHEN @tipo = 'Entrada'
         THEN 'Ingreso de croquetas'
         ELSE 'Retiro de croquetas' END,
    @idAlimento,
    NULL,
    NULL,
    StockAnterior,
    StockFinal
FROM @Movimiento;

SELECT COUNT(*) FROM @Movimiento;";

                            using (SqlCommand cmd =
                                new SqlCommand(
                                    sql,
                                    con,
                                    transaccion))
                            {
                                cmd.Parameters.Add(
                                    "@tipo",
                                    SqlDbType.VarChar,
                                    10).Value = tipo;

                                SqlParameter parametro =
                                    cmd.Parameters.Add(
                                        "@cantidad",
                                        SqlDbType.Decimal);

                                parametro.Precision = 12;
                                parametro.Scale = 2;
                                parametro.Value = cantidad;

                                int filas = Convert.ToInt32(
                                    cmd.ExecuteScalar());

                                if (filas == 0)
                                {
                                    transaccion.Rollback();

                                    MessageBox.Show(
                                        "No hay suficiente stock " +
                                        "o no existe el almacén.",
                                        "Movimiento rechazado",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning);

                                    return false;
                                }
                            }

                            transaccion.Commit();
                        }
                        catch
                        {
                            transaccion.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar movimiento: " +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }

            CargarStock();
            CargarHistorial();

            return true;
        }

        private void CargarHistorial()
        {
            try
            {
                using (SqlConnection con =
                    Conexion.ObtenerConexion())
                {
                    con.Open();

                    string sql = @"
SELECT
    m.id_movimiento AS [ID],
    m.fecha_hora AS [Fecha y hora],
    m.tipo_movimiento AS [Movimiento],
    m.cantidad AS [Cantidad (Kg)],
    m.stock_anterior AS [Stock anterior (Kg)],
    m.stock_final AS [Stock final (Kg)]
FROM MOVIMIENTO_INVENTARIO m
INNER JOIN ALIMENTO a ON m.id_alimento = a.id_alimento
WHERE a.tipo_alimento = 'Croquetas'
AND a.unidad_medida = 'Kg'
AND m.stock_anterior IS NOT NULL
AND m.stock_final IS NOT NULL
ORDER BY m.id_movimiento DESC;";

                    using (SqlDataAdapter adaptador =
                        new SqlDataAdapter(sql, con))
                    {
                        DataTable tabla = new DataTable();
                        adaptador.Fill(tabla);

                        dgvHistorial.DataSource = null;
                        dgvHistorial.Columns.Clear();
                        dgvHistorial.AutoGenerateColumns = true;
                        dgvHistorial.DataSource = tabla;

                        dgvHistorial.Columns["ID"]
                            .FillWeight = 35;

                        dgvHistorial.Columns["Fecha y hora"]
                            .FillWeight = 120;

                        dgvHistorial.Columns["Fecha y hora"]
                            .DefaultCellStyle.Format =
                            "dd/MM/yyyy HH:mm:ss";

                        dgvHistorial.Columns["Cantidad (Kg)"]
                            .DefaultCellStyle.Format = "0.00";

                        dgvHistorial.Columns["Stock anterior (Kg)"]
                            .DefaultCellStyle.Format = "0.00";

                        dgvHistorial.Columns["Stock final (Kg)"]
                            .DefaultCellStyle.Format = "0.00";

                        lblRegistros.Text =
                            tabla.Rows.Count +
                            " movimientos registrados";

                        dgvHistorial.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                lblRegistros.Text =
                    "No se pudo actualizar el historial";

                MessageBox.Show(
                    "Error al cargar historial: " +
                    ex.Message);
            }
        }

        private void AgregarCroquetas()
        {
            using (Form ventana = new Form())
            {
                ventana.Text = "Administrar croquetas";
                ventana.StartPosition =
                    FormStartPosition.CenterParent;

                ventana.ClientSize = new Size(400, 240);
                ventana.BackColor = fondo;
                ventana.FormBorderStyle =
                    FormBorderStyle.FixedDialog;

                ventana.MaximizeBox = false;
                ventana.MinimizeBox = false;

                Label titulo = new Label();
                titulo.Text = "Administrar croquetas";
                titulo.ForeColor = Color.White;
                titulo.Font = new Font(
                    "Segoe UI", 17, FontStyle.Bold);

                titulo.TextAlign =
                    ContentAlignment.MiddleCenter;

                titulo.SetBounds(20, 15, 360, 40);

                Label texto = new Label();
                texto.Text = "Cantidad de croquetas (Kg):";
                texto.ForeColor = Color.White;
                texto.Font = new Font("Segoe UI", 11);
                texto.SetBounds(35, 75, 330, 25);

                NumericUpDown cantidad =
                    new NumericUpDown();

                cantidad.DecimalPlaces = 2;
                cantidad.Increment = 0.25m;
                cantidad.Minimum = 0.01m;
                cantidad.Maximum = 10000;
                cantidad.Value = 1;
                cantidad.Font = new Font("Segoe UI", 13);
                cantidad.BackColor = tarjeta;
                cantidad.ForeColor = Color.White;
                cantidad.SetBounds(35, 110, 330, 35);

                Button guardar = CrearBoton("Agregar");
                guardar.SetBounds(35, 175, 155, 40);

                Button quitar = CrearBoton("Quitar");
                quitar.SetBounds(210, 175, 155, 40);

                guardar.Click += (sender, e) =>
                {
                    if (RegistrarMovimiento(
                        cantidad.Value, "Entrada"))
                    {
                        MessageBox.Show(
                            "Croquetas agregadas correctamente.");

                        ventana.Close();
                    }
                };

                quitar.Click += (sender, e) =>
                {
                    if (RegistrarMovimiento(
                        cantidad.Value, "Salida"))
                    {
                        MessageBox.Show(
                            "Croquetas retiradas correctamente.");

                        ventana.Close();
                    }
                };

                ventana.Controls.Add(titulo);
                ventana.Controls.Add(texto);
                ventana.Controls.Add(cantidad);
                ventana.Controls.Add(guardar);
                ventana.Controls.Add(quitar);

                ventana.ShowDialog(this);
            }
        }

        private Button CrearBoton(string texto)
        {
            Button boton = new Button();

            boton.Text = texto;
            boton.Font = new Font(
                "Segoe UI", 11, FontStyle.Bold);

            boton.ForeColor = Color.White;
            boton.BackColor = tarjeta;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;

            boton.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(36, 61, 115);

            boton.UseVisualStyleBackColor = false;
            boton.Cursor = Cursors.Hand;

            return boton;
        }

        private void CrearVentana()
        {
            Text = "HOMESAFE - Almacén";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(1200, 800);
            MinimumSize = new Size(900, 700);
            WindowState = FormWindowState.Maximized;
            BackColor = fondo;
            DoubleBuffered = true;

            Panel barra = new Panel();
            barra.Dock = DockStyle.Top;
            barra.Height = 70;
            barra.BackColor = encabezado;

            Label marca = new Label();
            marca.Text = "HOMESAFE  |  Almacén";
            marca.ForeColor = Color.White;
            marca.Font = new Font(
                "Segoe UI", 20, FontStyle.Bold);

            marca.Dock = DockStyle.Left;
            marca.Width = 450;
            marca.Padding = new Padding(20, 0, 0, 0);
            marca.TextAlign =
                ContentAlignment.MiddleLeft;

            Button btnInicio = CrearBoton("⌂  Inicio");
            btnInicio.Dock = DockStyle.Right;
            btnInicio.Width = 140;
            btnInicio.BackColor = encabezado;

            btnInicio.Click += (sender, e) =>
            {
                Close();
            };

            barra.Controls.Add(marca);
            barra.Controls.Add(btnInicio);

            Panel contenido = new Panel();
            contenido.Dock = DockStyle.Fill;
            contenido.Padding = new Padding(30, 20, 30, 20);

            TableLayoutPanel distribucion =
                new TableLayoutPanel();

            distribucion.Dock = DockStyle.Fill;
            distribucion.ColumnCount = 1;
            distribucion.RowCount = 5;

            distribucion.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            distribucion.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 240));

            distribucion.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            distribucion.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            distribucion.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            distribucion.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 30));

            TableLayoutPanel indicadores =
                new TableLayoutPanel();

            indicadores.Dock = DockStyle.Fill;
            indicadores.ColumnCount = 3;
            indicadores.RowCount = 1;

            for (int i = 0; i < 3; i++)
            {
                indicadores.ColumnStyles.Add(
                    new ColumnStyle(
                        SizeType.Percent, 100f / 3));
            }

            Panel panelStock = CrearIndicador(
                circuloStock,
                "Croquetas disponibles");

            circuloStock.Valor = "0 Kg";

            Panel panelDias = CrearIndicador(
                circuloDias,
                "Duración estimada");

            circuloDias.Valor = "0 días";

            Panel panelAdministrar = new Panel();
            panelAdministrar.Dock = DockStyle.Fill;

            Button btnAdministrar =
                CrearBoton("＋");

            btnAdministrar.Font = new Font(
                "Segoe UI", 40);

            btnAdministrar.Size = new Size(150, 150);

            using (GraphicsPath ruta = new GraphicsPath())
            {
                ruta.AddEllipse(
                    0, 0,
                    btnAdministrar.Width,
                    btnAdministrar.Height);

                btnAdministrar.Region = new Region(ruta);
            }

            Label lblAdministrar = new Label();
            lblAdministrar.Text = "Administrar croquetas";
            lblAdministrar.ForeColor = Color.White;
            lblAdministrar.Font = new Font("Segoe UI", 13);
            lblAdministrar.TextAlign =
                ContentAlignment.MiddleCenter;

            lblAdministrar.Dock = DockStyle.Bottom;
            lblAdministrar.Height = 55;

            panelAdministrar.Controls.Add(btnAdministrar);
            panelAdministrar.Controls.Add(lblAdministrar);

            panelAdministrar.Resize += (sender, e) =>
            {
                btnAdministrar.Location = new Point(
                    (panelAdministrar.Width - 150) / 2,
                    20);
            };

            btnAdministrar.Click += (sender, e) =>
            {
                AgregarCroquetas();
            };

            indicadores.Controls.Add(panelStock, 0, 0);
            indicadores.Controls.Add(panelAdministrar, 1, 0);
            indicadores.Controls.Add(panelDias, 2, 0);

            FlowLayoutPanel panelGatos =
                new FlowLayoutPanel();

            panelGatos.Dock = DockStyle.Fill;
            panelGatos.FlowDirection =
                FlowDirection.LeftToRight;

            panelGatos.WrapContents = false;
            panelGatos.Padding = new Padding(0, 8, 0, 0);

            Label lblGatos = new Label();
            lblGatos.Text = "Número de gatos:";
            lblGatos.ForeColor = Color.White;
            lblGatos.Font = new Font("Segoe UI", 11);
            lblGatos.Size = new Size(160, 30);
            lblGatos.TextAlign =
                ContentAlignment.MiddleLeft;

            nudGatos.Minimum = 0;
            nudGatos.Maximum = int.MaxValue;
            nudGatos.Width = 110;
            nudGatos.Font = new Font("Segoe UI", 11);
            nudGatos.BackColor = tarjeta;
            nudGatos.ForeColor = Color.White;

            nudGatos.ValueChanged += (sender, e) =>
            {
                numeroGatos = (int)nudGatos.Value;
                CalcularPrediccion();
            };

            panelGatos.Controls.Add(lblGatos);
            panelGatos.Controls.Add(nudGatos);

            Panel barraHistorial = new Panel();
            barraHistorial.Dock = DockStyle.Fill;

            Label tituloHistorial = new Label();
            tituloHistorial.Text = "Historial de movimientos";
            tituloHistorial.ForeColor = Color.White;
            tituloHistorial.Font = new Font(
                "Segoe UI", 17, FontStyle.Bold);

            tituloHistorial.Dock = DockStyle.Left;
            tituloHistorial.Width = 400;
            tituloHistorial.TextAlign =
                ContentAlignment.MiddleLeft;

            Button btnActualizar =
                CrearBoton("↻  Actualizar");

            btnActualizar.Dock = DockStyle.Right;
            btnActualizar.Width = 145;

            btnActualizar.Click += (sender, e) =>
            {
                CargarStock();
                CargarHistorial();
            };

            barraHistorial.Controls.Add(tituloHistorial);
            barraHistorial.Controls.Add(btnActualizar);

            ConfigurarHistorial();

            lblRegistros.Dock = DockStyle.Fill;
            lblRegistros.ForeColor =
                Color.FromArgb(190, 203, 225);

            lblRegistros.Font = new Font("Segoe UI", 10);
            lblRegistros.TextAlign =
                ContentAlignment.MiddleLeft;

            distribucion.Controls.Add(indicadores, 0, 0);
            distribucion.Controls.Add(panelGatos, 0, 1);
            distribucion.Controls.Add(barraHistorial, 0, 2);
            distribucion.Controls.Add(dgvHistorial, 0, 3);
            distribucion.Controls.Add(lblRegistros, 0, 4);

            contenido.Controls.Add(distribucion);

            Controls.Add(contenido);
            Controls.Add(barra);
        }

        private Panel CrearIndicador(
            Circulo circulo,
            string texto)
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;

            circulo.Size = new Size(150, 150);

            Label etiqueta = new Label();
            etiqueta.Text = texto;
            etiqueta.ForeColor = Color.White;
            etiqueta.Font = new Font("Segoe UI", 13);
            etiqueta.TextAlign =
                ContentAlignment.MiddleCenter;

            etiqueta.Dock = DockStyle.Bottom;
            etiqueta.Height = 55;

            panel.Controls.Add(circulo);
            panel.Controls.Add(etiqueta);

            panel.Resize += (sender, e) =>
            {
                circulo.Location = new Point(
                    (panel.Width - circulo.Width) / 2,
                    20);
            };

            return panel;
        }

        private void ConfigurarHistorial()
        {
            dgvHistorial.Dock = DockStyle.Fill;
            dgvHistorial.BackgroundColor = tarjeta;
            dgvHistorial.BorderStyle = BorderStyle.None;

            dgvHistorial.ReadOnly = true;
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AllowUserToResizeRows = false;
            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.MultiSelect = false;

            dgvHistorial.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvHistorial.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistorial.AutoGenerateColumns = true;
            dgvHistorial.EnableHeadersVisualStyles = false;

            dgvHistorial.ColumnHeadersHeight = 45;
            dgvHistorial.RowTemplate.Height = 38;

            dgvHistorial.GridColor =
                Color.FromArgb(40, 59, 103);

            dgvHistorial.ColumnHeadersDefaultCellStyle
                .BackColor = encabezado;

            dgvHistorial.ColumnHeadersDefaultCellStyle
                .ForeColor = Color.White;

            dgvHistorial.ColumnHeadersDefaultCellStyle
                .Font = new Font(
                    "Segoe UI", 10, FontStyle.Bold);

            dgvHistorial.ColumnHeadersDefaultCellStyle
                .Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvHistorial.DefaultCellStyle
                .BackColor = tarjeta;

            dgvHistorial.DefaultCellStyle
                .ForeColor = Color.White;

            dgvHistorial.DefaultCellStyle
                .Font = new Font("Segoe UI", 10);

            dgvHistorial.DefaultCellStyle
                .SelectionBackColor =
                Color.FromArgb(36, 61, 115);

            dgvHistorial.DefaultCellStyle
                .SelectionForeColor = Color.White;

            dgvHistorial.DefaultCellStyle
                .Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvHistorial.AlternatingRowsDefaultCellStyle
                .BackColor = Color.FromArgb(23, 42, 88);

            dgvHistorial.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                if (dgvHistorial.Columns[e.ColumnIndex]
                    .Name == "Movimiento")
                {
                    string tipo =
                        Convert.ToString(e.Value) ?? "";

                    e.CellStyle.ForeColor =
                        tipo == "Entrada"
                        ? Color.LightGreen
                        : Color.LightSalmon;
                }
            };
        }

        private class Circulo : Control
        {
            private string valor = "";

            [System.ComponentModel.DesignerSerializationVisibility(
                System.ComponentModel
                    .DesignerSerializationVisibility.Hidden)]
            public string Valor
            {
                get { return valor; }
                set
                {
                    valor = value;
                    Invalidate();
                }
            }

            public Circulo()
            {
                SetStyle(
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                e.Graphics.SmoothingMode =
                    SmoothingMode.AntiAlias;

                using (Pen lapiz = new Pen(Color.White, 2))
                {
                    e.Graphics.DrawEllipse(
                        lapiz,
                        1,
                        1,
                        Width - 3,
                        Height - 3);
                }

                using (Font fuente =
                    new Font("Segoe UI", 20))
                using (Brush pincel =
                    new SolidBrush(Color.White))
                using (StringFormat formato =
                    new StringFormat())
                {
                    formato.Alignment =
                        StringAlignment.Center;

                    formato.LineAlignment =
                        StringAlignment.Center;

                    e.Graphics.DrawString(
                        Valor,
                        fuente,
                        pincel,
                        ClientRectangle,
                        formato);
                }
            }
        }
    }
}
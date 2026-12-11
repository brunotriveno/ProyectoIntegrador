namespace ProyectoIntegrador.Formularios
{
    partial class FrmMenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuPrincipal));
            pnlEncabezado = new Panel();
            lblInicio = new Label();
            picAlmacen = new PictureBox();
            picAdopcion = new PictureBox();
            picSolicitudes = new PictureBox();
            btnAlmacen = new Button();
            btnAdopcion = new Button();
            btnSolicitudes = new Button();
            ((System.ComponentModel.ISupportInitialize)picAlmacen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAdopcion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSolicitudes).BeginInit();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(12, 25, 58);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(1200, 80);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblInicio
            // 
            lblInicio.Location = new Point(0, 0);
            lblInicio.Name = "lblInicio";
            lblInicio.Size = new Size(100, 23);
            lblInicio.TabIndex = 1;
            lblInicio.Text = "INICIO";
            lblInicio.Visible = false;
            // 
            // picAlmacen
            // 
            picAlmacen.Image = (Image)resources.GetObject("picAlmacen.Image");
            picAlmacen.Location = new Point(0, 0);
            picAlmacen.Name = "picAlmacen";
            picAlmacen.Size = new Size(100, 50);
            picAlmacen.SizeMode = PictureBoxSizeMode.Zoom;
            picAlmacen.TabIndex = 2;
            picAlmacen.TabStop = false;
            // 
            // picAdopcion
            // 
            picAdopcion.Image = (Image)resources.GetObject("picAdopcion.Image");
            picAdopcion.Location = new Point(0, 0);
            picAdopcion.Name = "picAdopcion";
            picAdopcion.Size = new Size(100, 50);
            picAdopcion.SizeMode = PictureBoxSizeMode.Zoom;
            picAdopcion.TabIndex = 3;
            picAdopcion.TabStop = false;
            // 
            // picSolicitudes
            // 
            picSolicitudes.Image = (Image)resources.GetObject("picSolicitudes.Image");
            picSolicitudes.Location = new Point(0, 0);
            picSolicitudes.Name = "picSolicitudes";
            picSolicitudes.Size = new Size(100, 50);
            picSolicitudes.SizeMode = PictureBoxSizeMode.Zoom;
            picSolicitudes.TabIndex = 4;
            picSolicitudes.TabStop = false;
            // 
            // btnAlmacen
            // 
            btnAlmacen.Location = new Point(0, 0);
            btnAlmacen.Name = "btnAlmacen";
            btnAlmacen.Size = new Size(75, 23);
            btnAlmacen.TabIndex = 0;
            btnAlmacen.Text = "Almacén";
            btnAlmacen.Click += btnAlmacen_Click;
            // 
            // btnAdopcion
            // 
            btnAdopcion.Location = new Point(0, 0);
            btnAdopcion.Name = "btnAdopcion";
            btnAdopcion.Size = new Size(75, 23);
            btnAdopcion.TabIndex = 1;
            btnAdopcion.Text = "Adopciones";
            btnAdopcion.Click += btnAdopcion_Click;
            // 
            // btnSolicitudes
            // 
            btnSolicitudes.Location = new Point(0, 0);
            btnSolicitudes.Name = "btnSolicitudes";
            btnSolicitudes.Size = new Size(75, 23);
            btnSolicitudes.TabIndex = 2;
            btnSolicitudes.Text = "Solicitudes";
            btnSolicitudes.Click += btnSolicitudes_Click;
            // 
            // FrmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 35, 82);
            ClientSize = new Size(1200, 700);
            Controls.Add(pnlEncabezado);
            Controls.Add(lblInicio);
            Controls.Add(picAlmacen);
            Controls.Add(picAdopcion);
            Controls.Add(picSolicitudes);
            Controls.Add(btnAlmacen);
            Controls.Add(btnAdopcion);
            Controls.Add(btnSolicitudes);
            Name = "FrmMenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HOMESAFE - Inicio";
            WindowState = FormWindowState.Maximized;
            Load += FrmMenuPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)picAlmacen).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAdopcion).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSolicitudes).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlEncabezado;
        private Label lblInicio;

        private PictureBox picAlmacen;
        private PictureBox picAdopcion;
        private PictureBox picSolicitudes;

        private Button btnAlmacen;
        private Button btnAdopcion;
        private Button btnSolicitudes;
    }
}
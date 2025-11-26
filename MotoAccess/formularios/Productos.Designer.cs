namespace InterfazProductos
{
    partial class frmProductos
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductos));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gbxMenu = new System.Windows.Forms.GroupBox();
            this.lblMenuReportes = new System.Windows.Forms.Label();
            this.lblMenuUsuarios = new System.Windows.Forms.Label();
            this.lblMenuCategorias = new System.Windows.Forms.Label();
            this.lblMenuHora = new System.Windows.Forms.Label();
            this.lblMenuUbicacion = new System.Windows.Forms.Label();
            this.lblMenuProductos = new System.Windows.Forms.Label();
            this.lblMenuCotizaciones = new System.Windows.Forms.Label();
            this.lblMenuInicio = new System.Windows.Forms.Label();
            this.lblMenuLogo = new System.Windows.Forms.Label();
            this.lblMenuVentas = new System.Windows.Forms.Label();
            this.lblMenuFecha = new System.Windows.Forms.Label();
            this.lblMenuFondo = new System.Windows.Forms.Label();
            this.gbxInformacionProducto = new System.Windows.Forms.GroupBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cmbCategoria = new System.Windows.Forms.ComboBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblIDProducto = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtIDProducto = new System.Windows.Forms.TextBox();
            this.lblFoto = new System.Windows.Forms.Label();
            this.pbxProducto = new System.Windows.Forms.PictureBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.tblProductos = new System.Windows.Forms.DataGridView();
            this.idProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nombreProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.precioProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stockProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaRegistro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.gbxBuscarProducto = new System.Windows.Forms.GroupBox();
            this.btnBuscarIDProducto = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.lblGestion = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.gbxMenu.SuspendLayout();
            this.gbxInformacionProducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxProducto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblProductos)).BeginInit();
            this.gbxBuscarProducto.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbxMenu
            // 
            this.gbxMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbxMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.gbxMenu.Controls.Add(this.lblMenuReportes);
            this.gbxMenu.Controls.Add(this.lblMenuUsuarios);
            this.gbxMenu.Controls.Add(this.lblMenuCategorias);
            this.gbxMenu.Controls.Add(this.lblMenuHora);
            this.gbxMenu.Controls.Add(this.lblMenuUbicacion);
            this.gbxMenu.Controls.Add(this.lblMenuProductos);
            this.gbxMenu.Controls.Add(this.lblMenuCotizaciones);
            this.gbxMenu.Controls.Add(this.lblMenuInicio);
            this.gbxMenu.Controls.Add(this.lblMenuLogo);
            this.gbxMenu.Controls.Add(this.lblMenuVentas);
            this.gbxMenu.Controls.Add(this.lblMenuFecha);
            this.gbxMenu.Controls.Add(this.lblMenuFondo);
            this.gbxMenu.Location = new System.Drawing.Point(-8, -9);
            this.gbxMenu.Margin = new System.Windows.Forms.Padding(0);
            this.gbxMenu.Name = "gbxMenu";
            this.gbxMenu.Padding = new System.Windows.Forms.Padding(0);
            this.gbxMenu.Size = new System.Drawing.Size(1274, 63);
            this.gbxMenu.TabIndex = 0;
            this.gbxMenu.TabStop = false;
            // 
            // lblMenuReportes
            // 
            this.lblMenuReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuReportes.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuReportes.Location = new System.Drawing.Point(659, 9);
            this.lblMenuReportes.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuReportes.Name = "lblMenuReportes";
            this.lblMenuReportes.Size = new System.Drawing.Size(99, 54);
            this.lblMenuReportes.TabIndex = 75;
            this.lblMenuReportes.Text = "Reportes";
            this.lblMenuReportes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuReportes.Click += new System.EventHandler(this.lblMenuReportes_Click);
            this.lblMenuReportes.MouseEnter += new System.EventHandler(this.lblMenuReportes_MouseEnter);
            this.lblMenuReportes.MouseLeave += new System.EventHandler(this.lblMenuReportes_MouseLeave);
            // 
            // lblMenuUsuarios
            // 
            this.lblMenuUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuUsuarios.Location = new System.Drawing.Point(560, 9);
            this.lblMenuUsuarios.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuUsuarios.Name = "lblMenuUsuarios";
            this.lblMenuUsuarios.Size = new System.Drawing.Size(99, 55);
            this.lblMenuUsuarios.TabIndex = 71;
            this.lblMenuUsuarios.Text = "Usuarios";
            this.lblMenuUsuarios.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuUsuarios.Click += new System.EventHandler(this.lblMenuUsuarios_Click);
            this.lblMenuUsuarios.MouseEnter += new System.EventHandler(this.lblMenuUsuarios_MouseEnter);
            this.lblMenuUsuarios.MouseLeave += new System.EventHandler(this.lblMenuUsuarios_MouseLeave);
            // 
            // lblMenuCategorias
            // 
            this.lblMenuCategorias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuCategorias.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuCategorias.ForeColor = System.Drawing.Color.Black;
            this.lblMenuCategorias.Location = new System.Drawing.Point(440, 8);
            this.lblMenuCategorias.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuCategorias.Name = "lblMenuCategorias";
            this.lblMenuCategorias.Size = new System.Drawing.Size(120, 55);
            this.lblMenuCategorias.TabIndex = 74;
            this.lblMenuCategorias.Text = "Categorías";
            this.lblMenuCategorias.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuCategorias.Click += new System.EventHandler(this.lblMenuCategorias_Click);
            this.lblMenuCategorias.MouseEnter += new System.EventHandler(this.lblMenuCategorias_MouseEnter);
            this.lblMenuCategorias.MouseLeave += new System.EventHandler(this.lblMenuCategorias_MouseLeave);
            // 
            // lblMenuHora
            // 
            this.lblMenuHora.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMenuHora.AutoSize = true;
            this.lblMenuHora.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuHora.ForeColor = System.Drawing.Color.White;
            this.lblMenuHora.Location = new System.Drawing.Point(955, 13);
            this.lblMenuHora.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuHora.Name = "lblMenuHora";
            this.lblMenuHora.Size = new System.Drawing.Size(53, 20);
            this.lblMenuHora.TabIndex = 9;
            this.lblMenuHora.Text = "Hora:";
            this.lblMenuHora.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMenuUbicacion
            // 
            this.lblMenuUbicacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMenuUbicacion.AutoSize = true;
            this.lblMenuUbicacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuUbicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuUbicacion.ForeColor = System.Drawing.Color.White;
            this.lblMenuUbicacion.Location = new System.Drawing.Point(788, 33);
            this.lblMenuUbicacion.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuUbicacion.Name = "lblMenuUbicacion";
            this.lblMenuUbicacion.Size = new System.Drawing.Size(93, 20);
            this.lblMenuUbicacion.TabIndex = 8;
            this.lblMenuUbicacion.Text = "Ubicacion:";
            this.lblMenuUbicacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMenuProductos
            // 
            this.lblMenuProductos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblMenuProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuProductos.ForeColor = System.Drawing.Color.White;
            this.lblMenuProductos.Location = new System.Drawing.Point(329, 8);
            this.lblMenuProductos.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuProductos.Name = "lblMenuProductos";
            this.lblMenuProductos.Size = new System.Drawing.Size(111, 55);
            this.lblMenuProductos.TabIndex = 70;
            this.lblMenuProductos.Text = "Productos";
            this.lblMenuProductos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuProductos.Click += new System.EventHandler(this.lblMenuProductos_Click);
            // 
            // lblMenuCotizaciones
            // 
            this.lblMenuCotizaciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuCotizaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuCotizaciones.ForeColor = System.Drawing.Color.Black;
            this.lblMenuCotizaciones.Location = new System.Drawing.Point(189, 9);
            this.lblMenuCotizaciones.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuCotizaciones.Name = "lblMenuCotizaciones";
            this.lblMenuCotizaciones.Size = new System.Drawing.Size(140, 53);
            this.lblMenuCotizaciones.TabIndex = 72;
            this.lblMenuCotizaciones.Text = "Cotizaciones";
            this.lblMenuCotizaciones.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuCotizaciones.Click += new System.EventHandler(this.lblMenuCotizaciones_Click);
            this.lblMenuCotizaciones.MouseEnter += new System.EventHandler(this.lblMenuCotizaciones_MouseEnter);
            this.lblMenuCotizaciones.MouseLeave += new System.EventHandler(this.lblMenuCotizaciones_MouseLeave);
            // 
            // lblMenuInicio
            // 
            this.lblMenuInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuInicio.ForeColor = System.Drawing.Color.Black;
            this.lblMenuInicio.Location = new System.Drawing.Point(0, 8);
            this.lblMenuInicio.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuInicio.Name = "lblMenuInicio";
            this.lblMenuInicio.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblMenuInicio.Size = new System.Drawing.Size(96, 55);
            this.lblMenuInicio.TabIndex = 73;
            this.lblMenuInicio.Text = "Inicio";
            this.lblMenuInicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuInicio.Click += new System.EventHandler(this.lblMenuInicio_Click);
            this.lblMenuInicio.MouseEnter += new System.EventHandler(this.lblMenuInicio_MouseEnter);
            this.lblMenuInicio.MouseLeave += new System.EventHandler(this.lblMenuInicio_MouseLeave);
            // 
            // lblMenuLogo
            // 
            this.lblMenuLogo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMenuLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuLogo.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuLogo.Image = global::MotoAccess.Properties.Resources.logo_horizontal_transparente;
            this.lblMenuLogo.Location = new System.Drawing.Point(1054, 9);
            this.lblMenuLogo.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuLogo.Name = "lblMenuLogo";
            this.lblMenuLogo.Size = new System.Drawing.Size(220, 55);
            this.lblMenuLogo.TabIndex = 0;
            this.lblMenuLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMenuVentas
            // 
            this.lblMenuVentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuVentas.ForeColor = System.Drawing.Color.Black;
            this.lblMenuVentas.Location = new System.Drawing.Point(96, 8);
            this.lblMenuVentas.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuVentas.Name = "lblMenuVentas";
            this.lblMenuVentas.Size = new System.Drawing.Size(93, 55);
            this.lblMenuVentas.TabIndex = 69;
            this.lblMenuVentas.Text = "Ventas";
            this.lblMenuVentas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuVentas.Click += new System.EventHandler(this.lblMenuVentas_Click);
            this.lblMenuVentas.MouseEnter += new System.EventHandler(this.lblMenuVentas_MouseEnter);
            this.lblMenuVentas.MouseLeave += new System.EventHandler(this.lblMenuVentas_MouseLeave);
            // 
            // lblMenuFecha
            // 
            this.lblMenuFecha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMenuFecha.AutoSize = true;
            this.lblMenuFecha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuFecha.ForeColor = System.Drawing.Color.White;
            this.lblMenuFecha.Location = new System.Drawing.Point(788, 13);
            this.lblMenuFecha.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuFecha.Name = "lblMenuFecha";
            this.lblMenuFecha.Size = new System.Drawing.Size(64, 20);
            this.lblMenuFecha.TabIndex = 4;
            this.lblMenuFecha.Text = "Fecha:";
            this.lblMenuFecha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMenuFondo
            // 
            this.lblMenuFondo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMenuFondo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuFondo.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuFondo.Location = new System.Drawing.Point(5, 9);
            this.lblMenuFondo.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuFondo.Name = "lblMenuFondo";
            this.lblMenuFondo.Size = new System.Drawing.Size(1269, 57);
            this.lblMenuFondo.TabIndex = 5;
            this.lblMenuFondo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuFondo.UseCompatibleTextRendering = true;
            // 
            // gbxInformacionProducto
            // 
            this.gbxInformacionProducto.Controls.Add(this.lblCategoria);
            this.gbxInformacionProducto.Controls.Add(this.cmbCategoria);
            this.gbxInformacionProducto.Controls.Add(this.lblPrecio);
            this.gbxInformacionProducto.Controls.Add(this.lblStock);
            this.gbxInformacionProducto.Controls.Add(this.lblNombre);
            this.gbxInformacionProducto.Controls.Add(this.lblIDProducto);
            this.gbxInformacionProducto.Controls.Add(this.txtPrecio);
            this.gbxInformacionProducto.Controls.Add(this.txtStock);
            this.gbxInformacionProducto.Controls.Add(this.txtNombre);
            this.gbxInformacionProducto.Controls.Add(this.txtIDProducto);
            this.gbxInformacionProducto.Controls.Add(this.lblFoto);
            this.gbxInformacionProducto.Controls.Add(this.pbxProducto);
            this.gbxInformacionProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxInformacionProducto.Location = new System.Drawing.Point(12, 158);
            this.gbxInformacionProducto.Name = "gbxInformacionProducto";
            this.gbxInformacionProducto.Size = new System.Drawing.Size(604, 253);
            this.gbxInformacionProducto.TabIndex = 1;
            this.gbxInformacionProducto.TabStop = false;
            this.gbxInformacionProducto.Text = "Informacion del producto";
            // 
            // lblCategoria
            // 
            this.lblCategoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoria.Location = new System.Drawing.Point(257, 90);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(126, 48);
            this.lblCategoria.TabIndex = 14;
            this.lblCategoria.Text = "Categoria:";
            this.lblCategoria.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbCategoria
            // 
            this.cmbCategoria.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategoria.FormattingEnabled = true;
            this.cmbCategoria.ItemHeight = 24;
            this.cmbCategoria.Location = new System.Drawing.Point(385, 107);
            this.cmbCategoria.Name = "cmbCategoria";
            this.cmbCategoria.Size = new System.Drawing.Size(200, 32);
            this.cmbCategoria.TabIndex = 6;
            this.cmbCategoria.SelectedIndexChanged += new System.EventHandler(this.cmbCategoria_SelectedIndexChanged);
            // 
            // lblPrecio
            // 
            this.lblPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.Location = new System.Drawing.Point(289, 180);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(94, 23);
            this.lblPrecio.TabIndex = 13;
            this.lblPrecio.Text = "Precio:";
            this.lblPrecio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStock
            // 
            this.lblStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStock.Location = new System.Drawing.Point(295, 145);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(90, 23);
            this.lblStock.TabIndex = 12;
            this.lblStock.Text = "Stock:";
            this.lblStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNombre
            // 
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(274, 61);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(111, 23);
            this.lblNombre.TabIndex = 10;
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblIDProducto
            // 
            this.lblIDProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIDProducto.Location = new System.Drawing.Point(240, 31);
            this.lblIDProducto.Name = "lblIDProducto";
            this.lblIDProducto.Size = new System.Drawing.Size(145, 23);
            this.lblIDProducto.TabIndex = 9;
            this.lblIDProducto.Text = "IDProducto:";
            this.lblIDProducto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrecio.Location = new System.Drawing.Point(385, 189);
            this.txtPrecio.Multiline = true;
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(200, 37);
            this.txtPrecio.TabIndex = 8;
            this.txtPrecio.TextChanged += new System.EventHandler(this.txtPrecio_TextChanged);
            this.txtPrecio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPrecio_KeyPress);
            // 
            // txtStock
            // 
            this.txtStock.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStock.Location = new System.Drawing.Point(385, 145);
            this.txtStock.Multiline = true;
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(200, 34);
            this.txtStock.TabIndex = 7;
            this.txtStock.TextChanged += new System.EventHandler(this.txtStock_TextChanged);
            this.txtStock.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtStock_KeyPress);
            // 
            // txtNombre
            // 
            this.txtNombre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(385, 63);
            this.txtNombre.Multiline = true;
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(200, 38);
            this.txtNombre.TabIndex = 5;
            // 
            // txtIDProducto
            // 
            this.txtIDProducto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIDProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIDProducto.Location = new System.Drawing.Point(385, 16);
            this.txtIDProducto.Multiline = true;
            this.txtIDProducto.Name = "txtIDProducto";
            this.txtIDProducto.Size = new System.Drawing.Size(200, 41);
            this.txtIDProducto.TabIndex = 4;
            this.txtIDProducto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIDProducto_KeyPress);
            // 
            // lblFoto
            // 
            this.lblFoto.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFoto.Location = new System.Drawing.Point(69, 188);
            this.lblFoto.Name = "lblFoto";
            this.lblFoto.Size = new System.Drawing.Size(113, 23);
            this.lblFoto.TabIndex = 3;
            this.lblFoto.Text = "Foto";
            this.lblFoto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pbxProducto
            // 
            this.pbxProducto.Image = ((System.Drawing.Image)(resources.GetObject("pbxProducto.Image")));
            this.pbxProducto.Location = new System.Drawing.Point(70, 76);
            this.pbxProducto.Name = "pbxProducto";
            this.pbxProducto.Size = new System.Drawing.Size(113, 98);
            this.pbxProducto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbxProducto.TabIndex = 2;
            this.pbxProducto.TabStop = false;
            this.pbxProducto.Click += new System.EventHandler(this.pbxProducto_Click);
            // 
            // lblBuscar
            // 
            this.lblBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBuscar.Location = new System.Drawing.Point(6, 28);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(162, 27);
            this.lblBuscar.TabIndex = 1;
            this.lblBuscar.Text = "IDProducto:";
            this.lblBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtBuscar
            // 
            this.txtBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscar.Location = new System.Drawing.Point(161, 23);
            this.txtBuscar.Multiline = true;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(177, 32);
            this.txtBuscar.TabIndex = 0;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            this.txtBuscar.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtBuscar_KeyPress);
            // 
            // tblProductos
            // 
            this.tblProductos.AllowUserToDeleteRows = false;
            this.tblProductos.AllowUserToResizeColumns = false;
            this.tblProductos.AllowUserToResizeRows = false;
            this.tblProductos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tblProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.ButtonShadow;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tblProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.tblProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblProductos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idProducto,
            this.nombreProducto,
            this.IDCategoria,
            this.precioProducto,
            this.stockProducto,
            this.FechaRegistro});
            this.tblProductos.Location = new System.Drawing.Point(12, 417);
            this.tblProductos.Name = "tblProductos";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tblProductos.RowHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.tblProductos.RowHeadersVisible = false;
            this.tblProductos.RowHeadersWidth = 60;
            this.tblProductos.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.tblProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tblProductos.Size = new System.Drawing.Size(926, 252);
            this.tblProductos.TabIndex = 2;
            // 
            // idProducto
            // 
            this.idProducto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.idProducto.HeaderText = "IDProducto";
            this.idProducto.Name = "idProducto";
            this.idProducto.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.idProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // nombreProducto
            // 
            this.nombreProducto.HeaderText = "Nombre";
            this.nombreProducto.Name = "nombreProducto";
            this.nombreProducto.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.nombreProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // IDCategoria
            // 
            this.IDCategoria.HeaderText = "IDCategoria";
            this.IDCategoria.Name = "IDCategoria";
            this.IDCategoria.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.IDCategoria.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // precioProducto
            // 
            this.precioProducto.HeaderText = "Precio";
            this.precioProducto.Name = "precioProducto";
            this.precioProducto.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.precioProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // stockProducto
            // 
            this.stockProducto.HeaderText = "Stock";
            this.stockProducto.Name = "stockProducto";
            this.stockProducto.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.stockProducto.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // FechaRegistro
            // 
            this.FechaRegistro.HeaderText = "FechaRegistro";
            this.FechaRegistro.Name = "FechaRegistro";
            // 
            // gbxBuscarProducto
            // 
            this.gbxBuscarProducto.Controls.Add(this.btnBuscarIDProducto);
            this.gbxBuscarProducto.Controls.Add(this.txtBuscar);
            this.gbxBuscarProducto.Controls.Add(this.lblBuscar);
            this.gbxBuscarProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxBuscarProducto.Location = new System.Drawing.Point(12, 86);
            this.gbxBuscarProducto.Name = "gbxBuscarProducto";
            this.gbxBuscarProducto.Size = new System.Drawing.Size(471, 66);
            this.gbxBuscarProducto.TabIndex = 6;
            this.gbxBuscarProducto.TabStop = false;
            this.gbxBuscarProducto.Text = "Buscar producto existente";
            // 
            // btnBuscarIDProducto
            // 
            this.btnBuscarIDProducto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarIDProducto.BackColor = System.Drawing.Color.DimGray;
            this.btnBuscarIDProducto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarIDProducto.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnBuscarIDProducto.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkGray;
            this.btnBuscarIDProducto.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
            this.btnBuscarIDProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarIDProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarIDProducto.ForeColor = System.Drawing.Color.White;
            this.btnBuscarIDProducto.Location = new System.Drawing.Point(357, 25);
            this.btnBuscarIDProducto.Name = "btnBuscarIDProducto";
            this.btnBuscarIDProducto.Size = new System.Drawing.Size(86, 34);
            this.btnBuscarIDProducto.TabIndex = 38;
            this.btnBuscarIDProducto.Text = "Buscar";
            this.btnBuscarIDProducto.UseVisualStyleBackColor = false;
            this.btnBuscarIDProducto.Click += new System.EventHandler(this.btnBuscarIDProducto_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.Gray;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(631, 348);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(106, 36);
            this.btnLimpiar.TabIndex = 5;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Red;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(631, 298);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(106, 39);
            this.btnEliminar.TabIndex = 4;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.DarkGreen;
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatAppearance.BorderColor = System.Drawing.Color.DarkGreen;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(631, 247);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(106, 39);
            this.btnRegistrar.TabIndex = 3;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // lblGestion
            // 
            this.lblGestion.AutoSize = true;
            this.lblGestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGestion.Location = new System.Drawing.Point(12, 54);
            this.lblGestion.Name = "lblGestion";
            this.lblGestion.Size = new System.Drawing.Size(263, 29);
            this.lblGestion.TabIndex = 32;
            this.lblGestion.Text = "Gestión de productos";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // frmProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.lblGestion);
            this.Controls.Add(this.gbxBuscarProducto);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.tblProductos);
            this.Controls.Add(this.gbxInformacionProducto);
            this.Controls.Add(this.gbxMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1280, 718);
            this.Name = "frmProductos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MotoAccess";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Productos_FormClosing);
            this.Load += new System.EventHandler(this.Productos_Load);
            this.gbxMenu.ResumeLayout(false);
            this.gbxMenu.PerformLayout();
            this.gbxInformacionProducto.ResumeLayout(false);
            this.gbxInformacionProducto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxProducto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblProductos)).EndInit();
            this.gbxBuscarProducto.ResumeLayout(false);
            this.gbxBuscarProducto.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbxMenu;
        private System.Windows.Forms.Label lblMenuFecha;
        private System.Windows.Forms.Label lblMenuFondo;
        private System.Windows.Forms.GroupBox gbxInformacionProducto;
        private System.Windows.Forms.DataGridView tblProductos;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblFoto;
        private System.Windows.Forms.PictureBox pbxProducto;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblIDProducto;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtIDProducto;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblMenuLogo;
        private System.Windows.Forms.Label lblMenuUbicacion;
        private System.Windows.Forms.Label lblMenuHora;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.GroupBox gbxBuscarProducto;
        private System.Windows.Forms.Button btnBuscarIDProducto;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblMenuUsuarios;
        private System.Windows.Forms.Label lblMenuCategorias;
        private System.Windows.Forms.Label lblMenuProductos;
        private System.Windows.Forms.Label lblMenuCotizaciones;
        private System.Windows.Forms.Label lblMenuInicio;
        private System.Windows.Forms.Label lblMenuVentas;
        private System.Windows.Forms.Label lblMenuReportes;
        private System.Windows.Forms.Label lblGestion;
        private System.Windows.Forms.DataGridViewTextBoxColumn idProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn nombreProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn precioProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn stockProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaRegistro;
        private System.Windows.Forms.Timer timer1;
    }
}


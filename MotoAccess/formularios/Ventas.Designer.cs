namespace InterfazVenta
{
    partial class frmVentas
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmVentas));
            this.gbxBuscarVenta = new System.Windows.Forms.GroupBox();
            this.lblIDVenta = new System.Windows.Forms.Label();
            this.btnBuscarVenta = new System.Windows.Forms.Button();
            this.txtIDVenta = new System.Windows.Forms.TextBox();
            this.gbxInfoProducto = new System.Windows.Forms.GroupBox();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.txtProducto = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblProducto = new System.Windows.Forms.Label();
            this.lblStock = new System.Windows.Forms.Label();
            this.btnBuscarProducto = new System.Windows.Forms.Button();
            this.txtIDProducto = new System.Windows.Forms.TextBox();
            this.lblIDProducto = new System.Windows.Forms.Label();
            this.tblVentas = new System.Windows.Forms.DataGridView();
            this.IDVenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Fecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDCotizacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.gbxTablaVentas = new System.Windows.Forms.GroupBox();
            this.gbxOp = new System.Windows.Forms.GroupBox();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.txtCambio = new System.Windows.Forms.TextBox();
            this.lblCambio = new System.Windows.Forms.Label();
            this.txtPagaCon = new System.Windows.Forms.TextBox();
            this.lblPagaCon = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.txtDescuento = new System.Windows.Forms.TextBox();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.chkDescuento = new System.Windows.Forms.CheckBox();
            this.lblVentas = new System.Windows.Forms.Label();
            this.gbxBuscarCotizacion = new System.Windows.Forms.GroupBox();
            this.lblIDCotizacion = new System.Windows.Forms.Label();
            this.btnBuscarCotizacion = new System.Windows.Forms.Button();
            this.txtIDCotizacion = new System.Windows.Forms.TextBox();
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
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.gbxBuscarVenta.SuspendLayout();
            this.gbxInfoProducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblVentas)).BeginInit();
            this.gbxTablaVentas.SuspendLayout();
            this.gbxOp.SuspendLayout();
            this.gbxBuscarCotizacion.SuspendLayout();
            this.gbxMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbxBuscarVenta
            // 
            this.gbxBuscarVenta.Controls.Add(this.lblIDVenta);
            this.gbxBuscarVenta.Controls.Add(this.btnBuscarVenta);
            this.gbxBuscarVenta.Controls.Add(this.txtIDVenta);
            this.gbxBuscarVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxBuscarVenta.Location = new System.Drawing.Point(12, 101);
            this.gbxBuscarVenta.Name = "gbxBuscarVenta";
            this.gbxBuscarVenta.Size = new System.Drawing.Size(459, 75);
            this.gbxBuscarVenta.TabIndex = 34;
            this.gbxBuscarVenta.TabStop = false;
            this.gbxBuscarVenta.Text = "Buscar venta";
            // 
            // lblIDVenta
            // 
            this.lblIDVenta.AutoSize = true;
            this.lblIDVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIDVenta.Location = new System.Drawing.Point(43, 31);
            this.lblIDVenta.Name = "lblIDVenta";
            this.lblIDVenta.Size = new System.Drawing.Size(97, 29);
            this.lblIDVenta.TabIndex = 38;
            this.lblIDVenta.Text = "IDVenta";
            // 
            // btnBuscarVenta
            // 
            this.btnBuscarVenta.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarVenta.BackColor = System.Drawing.Color.DimGray;
            this.btnBuscarVenta.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarVenta.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btnBuscarVenta.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkGray;
            this.btnBuscarVenta.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
            this.btnBuscarVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarVenta.ForeColor = System.Drawing.Color.White;
            this.btnBuscarVenta.Location = new System.Drawing.Point(352, 29);
            this.btnBuscarVenta.Name = "btnBuscarVenta";
            this.btnBuscarVenta.Size = new System.Drawing.Size(92, 31);
            this.btnBuscarVenta.TabIndex = 37;
            this.btnBuscarVenta.Text = "Buscar";
            this.btnBuscarVenta.UseVisualStyleBackColor = false;
            this.btnBuscarVenta.Click += new System.EventHandler(this.btnBuscarVenta_Click);
            // 
            // txtIDVenta
            // 
            this.txtIDVenta.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIDVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIDVenta.Location = new System.Drawing.Point(144, 25);
            this.txtIDVenta.Multiline = true;
            this.txtIDVenta.Name = "txtIDVenta";
            this.txtIDVenta.Size = new System.Drawing.Size(191, 34);
            this.txtIDVenta.TabIndex = 0;
            this.txtIDVenta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIDVenta_KeyPress);
            // 
            // gbxInfoProducto
            // 
            this.gbxInfoProducto.BackColor = System.Drawing.SystemColors.Control;
            this.gbxInfoProducto.Controls.Add(this.nudCantidad);
            this.gbxInfoProducto.Controls.Add(this.txtStock);
            this.gbxInfoProducto.Controls.Add(this.txtProducto);
            this.gbxInfoProducto.Controls.Add(this.txtPrecio);
            this.gbxInfoProducto.Controls.Add(this.btnAgregar);
            this.gbxInfoProducto.Controls.Add(this.lblCantidad);
            this.gbxInfoProducto.Controls.Add(this.lblPrecio);
            this.gbxInfoProducto.Controls.Add(this.lblProducto);
            this.gbxInfoProducto.Controls.Add(this.lblStock);
            this.gbxInfoProducto.Controls.Add(this.btnBuscarProducto);
            this.gbxInfoProducto.Controls.Add(this.txtIDProducto);
            this.gbxInfoProducto.Controls.Add(this.lblIDProducto);
            this.gbxInfoProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxInfoProducto.Location = new System.Drawing.Point(12, 182);
            this.gbxInfoProducto.Name = "gbxInfoProducto";
            this.gbxInfoProducto.Size = new System.Drawing.Size(870, 168);
            this.gbxInfoProducto.TabIndex = 39;
            this.gbxInfoProducto.TabStop = false;
            this.gbxInfoProducto.Text = "Información de Producto";
            // 
            // nudCantidad
            // 
            this.nudCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudCantidad.Location = new System.Drawing.Point(554, 110);
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(65, 35);
            this.nudCantidad.TabIndex = 45;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.ValueChanged += new System.EventHandler(this.nudCantidad_ValueChanged);
            // 
            // txtStock
            // 
            this.txtStock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStock.Location = new System.Drawing.Point(733, 35);
            this.txtStock.Name = "txtStock";
            this.txtStock.ReadOnly = true;
            this.txtStock.Size = new System.Drawing.Size(54, 35);
            this.txtStock.TabIndex = 44;
            // 
            // txtProducto
            // 
            this.txtProducto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProducto.Location = new System.Drawing.Point(144, 112);
            this.txtProducto.Name = "txtProducto";
            this.txtProducto.ReadOnly = true;
            this.txtProducto.Size = new System.Drawing.Size(191, 35);
            this.txtProducto.TabIndex = 43;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrecio.Location = new System.Drawing.Point(553, 35);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.ReadOnly = true;
            this.txtPrecio.Size = new System.Drawing.Size(95, 35);
            this.txtPrecio.TabIndex = 41;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregar.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregar.FlatAppearance.BorderColor = System.Drawing.Color.DarkGreen;
            this.btnAgregar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnAgregar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregar.ForeColor = System.Drawing.SystemColors.Control;
            this.btnAgregar.Location = new System.Drawing.Point(683, 108);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(104, 40);
            this.btnAgregar.TabIndex = 40;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // lblCantidad
            // 
            this.lblCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(439, 114);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(109, 29);
            this.lblCantidad.TabIndex = 40;
            this.lblCantidad.Text = "Cantidad";
            // 
            // lblPrecio
            // 
            this.lblPrecio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecio.Location = new System.Drawing.Point(471, 38);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(83, 29);
            this.lblPrecio.TabIndex = 39;
            this.lblPrecio.Text = "Precio";
            // 
            // lblProducto
            // 
            this.lblProducto.AutoSize = true;
            this.lblProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProducto.Location = new System.Drawing.Point(30, 115);
            this.lblProducto.Name = "lblProducto";
            this.lblProducto.Size = new System.Drawing.Size(110, 29);
            this.lblProducto.TabIndex = 38;
            this.lblProducto.Text = "Producto";
            // 
            // lblStock
            // 
            this.lblStock.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStock.AutoSize = true;
            this.lblStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStock.Location = new System.Drawing.Point(654, 36);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(73, 29);
            this.lblStock.TabIndex = 37;
            this.lblStock.Text = "Stock";
            // 
            // btnBuscarProducto
            // 
            this.btnBuscarProducto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarProducto.BackColor = System.Drawing.Color.DimGray;
            this.btnBuscarProducto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarProducto.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btnBuscarProducto.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkGray;
            this.btnBuscarProducto.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
            this.btnBuscarProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarProducto.ForeColor = System.Drawing.Color.White;
            this.btnBuscarProducto.Location = new System.Drawing.Point(352, 36);
            this.btnBuscarProducto.Name = "btnBuscarProducto";
            this.btnBuscarProducto.Size = new System.Drawing.Size(92, 31);
            this.btnBuscarProducto.TabIndex = 36;
            this.btnBuscarProducto.Text = "Buscar";
            this.btnBuscarProducto.UseVisualStyleBackColor = false;
            this.btnBuscarProducto.Click += new System.EventHandler(this.btnBuscarProducto_Click);
            // 
            // txtIDProducto
            // 
            this.txtIDProducto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIDProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIDProducto.Location = new System.Drawing.Point(144, 35);
            this.txtIDProducto.Multiline = true;
            this.txtIDProducto.Name = "txtIDProducto";
            this.txtIDProducto.Size = new System.Drawing.Size(191, 33);
            this.txtIDProducto.TabIndex = 3;
            this.txtIDProducto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIDProducto_KeyPress);
            // 
            // lblIDProducto
            // 
            this.lblIDProducto.AutoSize = true;
            this.lblIDProducto.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIDProducto.Location = new System.Drawing.Point(7, 39);
            this.lblIDProducto.Name = "lblIDProducto";
            this.lblIDProducto.Size = new System.Drawing.Size(133, 29);
            this.lblIDProducto.TabIndex = 2;
            this.lblIDProducto.Text = "IDProducto";
            // 
            // tblVentas
            // 
            this.tblVentas.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tblVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tblVentas.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tblVentas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.tblVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblVentas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDVenta,
            this.Total,
            this.Fecha,
            this.IDCotizacion});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.tblVentas.DefaultCellStyle = dataGridViewCellStyle2;
            this.tblVentas.Location = new System.Drawing.Point(6, 13);
            this.tblVentas.Name = "tblVentas";
            this.tblVentas.RowHeadersVisible = false;
            this.tblVentas.Size = new System.Drawing.Size(740, 294);
            this.tblVentas.TabIndex = 42;
            // 
            // IDVenta
            // 
            this.IDVenta.HeaderText = "IDVenta";
            this.IDVenta.Name = "IDVenta";
            // 
            // Total
            // 
            this.Total.HeaderText = "Total";
            this.Total.Name = "Total";
            // 
            // Fecha
            // 
            this.Fecha.HeaderText = "Fecha";
            this.Fecha.Name = "Fecha";
            // 
            // IDCotizacion
            // 
            this.IDCotizacion.HeaderText = "IDCotizacion";
            this.IDCotizacion.Name = "IDCotizacion";
            // 
            // btnEliminar
            // 
            this.btnEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminar.BackColor = System.Drawing.Color.Red;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.Red;
            this.btnEliminar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Firebrick;
            this.btnEliminar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.SystemColors.Control;
            this.btnEliminar.Location = new System.Drawing.Point(762, 48);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(102, 36);
            this.btnEliminar.TabIndex = 43;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // gbxTablaVentas
            // 
            this.gbxTablaVentas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.gbxTablaVentas.Controls.Add(this.tblVentas);
            this.gbxTablaVentas.Controls.Add(this.btnEliminar);
            this.gbxTablaVentas.Location = new System.Drawing.Point(12, 356);
            this.gbxTablaVentas.Name = "gbxTablaVentas";
            this.gbxTablaVentas.Size = new System.Drawing.Size(870, 313);
            this.gbxTablaVentas.TabIndex = 58;
            this.gbxTablaVentas.TabStop = false;
            // 
            // gbxOp
            // 
            this.gbxOp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.gbxOp.Controls.Add(this.btnLimpiar);
            this.gbxOp.Controls.Add(this.btnRegistrar);
            this.gbxOp.Controls.Add(this.txtCambio);
            this.gbxOp.Controls.Add(this.lblCambio);
            this.gbxOp.Controls.Add(this.txtPagaCon);
            this.gbxOp.Controls.Add(this.lblPagaCon);
            this.gbxOp.Controls.Add(this.txtTotal);
            this.gbxOp.Controls.Add(this.lblTotal);
            this.gbxOp.Controls.Add(this.txtDescuento);
            this.gbxOp.Controls.Add(this.lblDescuento);
            this.gbxOp.Controls.Add(this.txtSubtotal);
            this.gbxOp.Controls.Add(this.lblSubtotal);
            this.gbxOp.Controls.Add(this.chkDescuento);
            this.gbxOp.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxOp.Location = new System.Drawing.Point(923, 118);
            this.gbxOp.Name = "gbxOp";
            this.gbxOp.Size = new System.Drawing.Size(300, 480);
            this.gbxOp.TabIndex = 59;
            this.gbxOp.TabStop = false;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLimpiar.BackColor = System.Drawing.Color.Gray;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.Gray;
            this.btnLimpiar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnLimpiar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Silver;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.SystemColors.Control;
            this.btnLimpiar.Location = new System.Drawing.Point(171, 404);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(121, 46);
            this.btnLimpiar.TabIndex = 69;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegistrar.BackColor = System.Drawing.Color.Green;
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatAppearance.BorderColor = System.Drawing.Color.Green;
            this.btnRegistrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnRegistrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.ForeColor = System.Drawing.SystemColors.Control;
            this.btnRegistrar.Location = new System.Drawing.Point(10, 404);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(121, 46);
            this.btnRegistrar.TabIndex = 68;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // txtCambio
            // 
            this.txtCambio.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCambio.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCambio.Location = new System.Drawing.Point(131, 322);
            this.txtCambio.Name = "txtCambio";
            this.txtCambio.ReadOnly = true;
            this.txtCambio.Size = new System.Drawing.Size(161, 35);
            this.txtCambio.TabIndex = 67;
            // 
            // lblCambio
            // 
            this.lblCambio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCambio.AutoSize = true;
            this.lblCambio.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCambio.Location = new System.Drawing.Point(32, 322);
            this.lblCambio.Name = "lblCambio";
            this.lblCambio.Size = new System.Drawing.Size(97, 29);
            this.lblCambio.TabIndex = 66;
            this.lblCambio.Text = "Cambio";
            // 
            // txtPagaCon
            // 
            this.txtPagaCon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPagaCon.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPagaCon.Location = new System.Drawing.Point(131, 258);
            this.txtPagaCon.Name = "txtPagaCon";
            this.txtPagaCon.Size = new System.Drawing.Size(161, 35);
            this.txtPagaCon.TabIndex = 65;
            this.txtPagaCon.TextChanged += new System.EventHandler(this.txtPagaCon_TextChanged);
            this.txtPagaCon.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPagaCon_KeyPress);
            // 
            // lblPagaCon
            // 
            this.lblPagaCon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPagaCon.AutoSize = true;
            this.lblPagaCon.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPagaCon.Location = new System.Drawing.Point(5, 261);
            this.lblPagaCon.Name = "lblPagaCon";
            this.lblPagaCon.Size = new System.Drawing.Size(120, 29);
            this.lblPagaCon.TabIndex = 64;
            this.lblPagaCon.Text = "Paga con:";
            // 
            // txtTotal
            // 
            this.txtTotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(131, 193);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(161, 35);
            this.txtTotal.TabIndex = 63;
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.Location = new System.Drawing.Point(57, 196);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(68, 29);
            this.lblTotal.TabIndex = 62;
            this.lblTotal.Text = "Total";
            // 
            // txtDescuento
            // 
            this.txtDescuento.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDescuento.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescuento.Location = new System.Drawing.Point(131, 130);
            this.txtDescuento.Name = "txtDescuento";
            this.txtDescuento.ReadOnly = true;
            this.txtDescuento.Size = new System.Drawing.Size(161, 35);
            this.txtDescuento.TabIndex = 61;
            // 
            // lblDescuento
            // 
            this.lblDescuento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescuento.Location = new System.Drawing.Point(8, 132);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(128, 29);
            this.lblDescuento.TabIndex = 60;
            this.lblDescuento.Text = "Descuento";
            // 
            // txtSubtotal
            // 
            this.txtSubtotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSubtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubtotal.Location = new System.Drawing.Point(131, 78);
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.Size = new System.Drawing.Size(161, 35);
            this.txtSubtotal.TabIndex = 59;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotal.Location = new System.Drawing.Point(26, 76);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(101, 29);
            this.lblSubtotal.TabIndex = 58;
            this.lblSubtotal.Text = "Subtotal";
            // 
            // chkDescuento
            // 
            this.chkDescuento.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chkDescuento.AutoSize = true;
            this.chkDescuento.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDescuento.Location = new System.Drawing.Point(145, 19);
            this.chkDescuento.Name = "chkDescuento";
            this.chkDescuento.Size = new System.Drawing.Size(147, 33);
            this.chkDescuento.TabIndex = 57;
            this.chkDescuento.Text = "Descuento";
            this.chkDescuento.UseVisualStyleBackColor = true;
            this.chkDescuento.CheckedChanged += new System.EventHandler(this.chkDescuento_CheckedChanged);
            // 
            // lblVentas
            // 
            this.lblVentas.AutoSize = true;
            this.lblVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVentas.Location = new System.Drawing.Point(12, 67);
            this.lblVentas.Name = "lblVentas";
            this.lblVentas.Size = new System.Drawing.Size(105, 31);
            this.lblVentas.TabIndex = 60;
            this.lblVentas.Text = "Ventas";
            // 
            // gbxBuscarCotizacion
            // 
            this.gbxBuscarCotizacion.Controls.Add(this.lblIDCotizacion);
            this.gbxBuscarCotizacion.Controls.Add(this.btnBuscarCotizacion);
            this.gbxBuscarCotizacion.Controls.Add(this.txtIDCotizacion);
            this.gbxBuscarCotizacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxBuscarCotizacion.Location = new System.Drawing.Point(477, 101);
            this.gbxBuscarCotizacion.Name = "gbxBuscarCotizacion";
            this.gbxBuscarCotizacion.Size = new System.Drawing.Size(405, 75);
            this.gbxBuscarCotizacion.TabIndex = 39;
            this.gbxBuscarCotizacion.TabStop = false;
            this.gbxBuscarCotizacion.Text = "Buscar cotización";
            // 
            // lblIDCotizacion
            // 
            this.lblIDCotizacion.AutoSize = true;
            this.lblIDCotizacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIDCotizacion.Location = new System.Drawing.Point(6, 30);
            this.lblIDCotizacion.Name = "lblIDCotizacion";
            this.lblIDCotizacion.Size = new System.Drawing.Size(148, 29);
            this.lblIDCotizacion.TabIndex = 38;
            this.lblIDCotizacion.Text = "IDCotización";
            // 
            // btnBuscarCotizacion
            // 
            this.btnBuscarCotizacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarCotizacion.BackColor = System.Drawing.Color.DimGray;
            this.btnBuscarCotizacion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarCotizacion.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btnBuscarCotizacion.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkGray;
            this.btnBuscarCotizacion.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
            this.btnBuscarCotizacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarCotizacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarCotizacion.ForeColor = System.Drawing.Color.White;
            this.btnBuscarCotizacion.Location = new System.Drawing.Point(299, 29);
            this.btnBuscarCotizacion.Name = "btnBuscarCotizacion";
            this.btnBuscarCotizacion.Size = new System.Drawing.Size(85, 33);
            this.btnBuscarCotizacion.TabIndex = 37;
            this.btnBuscarCotizacion.Text = "Buscar";
            this.btnBuscarCotizacion.UseVisualStyleBackColor = false;
            this.btnBuscarCotizacion.Click += new System.EventHandler(this.btnBuscarCotizacion_Click);
            // 
            // txtIDCotizacion
            // 
            this.txtIDCotizacion.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIDCotizacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIDCotizacion.Location = new System.Drawing.Point(160, 25);
            this.txtIDCotizacion.Multiline = true;
            this.txtIDCotizacion.Name = "txtIDCotizacion";
            this.txtIDCotizacion.Size = new System.Drawing.Size(133, 34);
            this.txtIDCotizacion.TabIndex = 0;
            this.txtIDCotizacion.TextChanged += new System.EventHandler(this.txtIDCotizacion_TextChanged);
            this.txtIDCotizacion.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIDCotizacion_KeyPress);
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
            this.gbxMenu.Location = new System.Drawing.Point(0, -9);
            this.gbxMenu.Margin = new System.Windows.Forms.Padding(0);
            this.gbxMenu.Name = "gbxMenu";
            this.gbxMenu.Padding = new System.Windows.Forms.Padding(0);
            this.gbxMenu.Size = new System.Drawing.Size(1267, 63);
            this.gbxMenu.TabIndex = 73;
            this.gbxMenu.TabStop = false;
            // 
            // lblMenuReportes
            // 
            this.lblMenuReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuReportes.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuReportes.ForeColor = System.Drawing.Color.Black;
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
            this.lblMenuHora.Location = new System.Drawing.Point(950, 13);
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
            this.lblMenuUbicacion.Location = new System.Drawing.Point(770, 33);
            this.lblMenuUbicacion.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuUbicacion.Name = "lblMenuUbicacion";
            this.lblMenuUbicacion.Size = new System.Drawing.Size(93, 20);
            this.lblMenuUbicacion.TabIndex = 8;
            this.lblMenuUbicacion.Text = "Ubicacion:";
            this.lblMenuUbicacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMenuProductos
            // 
            this.lblMenuProductos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuProductos.ForeColor = System.Drawing.Color.Black;
            this.lblMenuProductos.Location = new System.Drawing.Point(329, 8);
            this.lblMenuProductos.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuProductos.Name = "lblMenuProductos";
            this.lblMenuProductos.Size = new System.Drawing.Size(111, 55);
            this.lblMenuProductos.TabIndex = 70;
            this.lblMenuProductos.Text = "Productos";
            this.lblMenuProductos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuProductos.Click += new System.EventHandler(this.lblMenuProductos_Click);
            this.lblMenuProductos.MouseEnter += new System.EventHandler(this.lblMenuProductos_MouseEnter);
            this.lblMenuProductos.MouseLeave += new System.EventHandler(this.lblMenuProductos_MouseLeave);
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
            this.lblMenuLogo.Location = new System.Drawing.Point(1047, 9);
            this.lblMenuLogo.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuLogo.Name = "lblMenuLogo";
            this.lblMenuLogo.Size = new System.Drawing.Size(220, 55);
            this.lblMenuLogo.TabIndex = 0;
            this.lblMenuLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMenuVentas
            // 
            this.lblMenuVentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblMenuVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuVentas.ForeColor = System.Drawing.Color.White;
            this.lblMenuVentas.Location = new System.Drawing.Point(96, 8);
            this.lblMenuVentas.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuVentas.Name = "lblMenuVentas";
            this.lblMenuVentas.Size = new System.Drawing.Size(93, 55);
            this.lblMenuVentas.TabIndex = 69;
            this.lblMenuVentas.Text = "Ventas";
            this.lblMenuVentas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuVentas.Click += new System.EventHandler(this.lblMenuVentas_Click);
            // 
            // lblMenuFecha
            // 
            this.lblMenuFecha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMenuFecha.AutoSize = true;
            this.lblMenuFecha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuFecha.ForeColor = System.Drawing.Color.White;
            this.lblMenuFecha.Location = new System.Drawing.Point(770, 13);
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
            this.lblMenuFondo.Location = new System.Drawing.Point(0, 6);
            this.lblMenuFondo.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuFondo.Name = "lblMenuFondo";
            this.lblMenuFondo.Size = new System.Drawing.Size(1274, 57);
            this.lblMenuFondo.TabIndex = 5;
            this.lblMenuFondo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuFondo.UseCompatibleTextRendering = true;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // frmVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.gbxMenu);
            this.Controls.Add(this.gbxBuscarCotizacion);
            this.Controls.Add(this.lblVentas);
            this.Controls.Add(this.gbxOp);
            this.Controls.Add(this.gbxTablaVentas);
            this.Controls.Add(this.gbxInfoProducto);
            this.Controls.Add(this.gbxBuscarVenta);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmVentas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ventas";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Ventas_FormClosing);
            this.Load += new System.EventHandler(this.frmVentas_Load);
            this.gbxBuscarVenta.ResumeLayout(false);
            this.gbxBuscarVenta.PerformLayout();
            this.gbxInfoProducto.ResumeLayout(false);
            this.gbxInfoProducto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tblVentas)).EndInit();
            this.gbxTablaVentas.ResumeLayout(false);
            this.gbxOp.ResumeLayout(false);
            this.gbxOp.PerformLayout();
            this.gbxBuscarCotizacion.ResumeLayout(false);
            this.gbxBuscarCotizacion.PerformLayout();
            this.gbxMenu.ResumeLayout(false);
            this.gbxMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox gbxBuscarVenta;
        private System.Windows.Forms.TextBox txtIDVenta;
        private System.Windows.Forms.GroupBox gbxInfoProducto;
        private System.Windows.Forms.Label lblIDProducto;
        private System.Windows.Forms.Button btnBuscarProducto;
        private System.Windows.Forms.TextBox txtIDProducto;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnBuscarVenta;
        private System.Windows.Forms.DataGridView tblVentas;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.GroupBox gbxTablaVentas;
        private System.Windows.Forms.GroupBox gbxOp;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.TextBox txtCambio;
        private System.Windows.Forms.Label lblCambio;
        private System.Windows.Forms.TextBox txtPagaCon;
        private System.Windows.Forms.Label lblPagaCon;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.TextBox txtDescuento;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.CheckBox chkDescuento;
        private System.Windows.Forms.Label lblVentas;
        private System.Windows.Forms.Label lblIDVenta;
        private System.Windows.Forms.GroupBox gbxBuscarCotizacion;
        private System.Windows.Forms.Label lblIDCotizacion;
        private System.Windows.Forms.Button btnBuscarCotizacion;
        private System.Windows.Forms.TextBox txtIDCotizacion;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.GroupBox gbxMenu;
        private System.Windows.Forms.Label lblMenuReportes;
        private System.Windows.Forms.Label lblMenuUsuarios;
        private System.Windows.Forms.Label lblMenuCategorias;
        private System.Windows.Forms.Label lblMenuHora;
        private System.Windows.Forms.Label lblMenuUbicacion;
        private System.Windows.Forms.Label lblMenuProductos;
        private System.Windows.Forms.Label lblMenuCotizaciones;
        private System.Windows.Forms.Label lblMenuInicio;
        private System.Windows.Forms.Label lblMenuFondo;
        private System.Windows.Forms.Label lblMenuLogo;
        private System.Windows.Forms.Label lblMenuVentas;
        private System.Windows.Forms.Label lblMenuFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDVenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn Fecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDCotizacion;
        private System.Windows.Forms.Timer timer1;
    }
}


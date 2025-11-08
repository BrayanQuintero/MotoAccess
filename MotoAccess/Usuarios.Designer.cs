namespace MotoAccess
{
    partial class frmUsuarios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUsuarios));
            this.lblTotalUsuarios = new System.Windows.Forms.Label();
            this.gbxInfo = new System.Windows.Forms.GroupBox();
            this.gbxRoles = new System.Windows.Forms.GroupBox();
            this.rdbEncargadoCaja = new System.Windows.Forms.RadioButton();
            this.rdbGerente = new System.Windows.Forms.RadioButton();
            this.rdbAlmacenista = new System.Windows.Forms.RadioButton();
            this.lblNombre = new System.Windows.Forms.Label();
            this.grBPermisos = new System.Windows.Forms.GroupBox();
            this.chkReportes = new System.Windows.Forms.CheckBox();
            this.chkUsuarios = new System.Windows.Forms.CheckBox();
            this.lblPermisos = new System.Windows.Forms.Label();
            this.chkVentas = new System.Windows.Forms.CheckBox();
            this.chkProductos = new System.Windows.Forms.CheckBox();
            this.chkCategorias = new System.Windows.Forms.CheckBox();
            this.chkCotizaciones = new System.Windows.Forms.CheckBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblContraseña = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblGestion = new System.Windows.Forms.Label();
            this.gbxBuscar = new System.Windows.Forms.GroupBox();
            this.btnBuscarUsuario = new System.Windows.Forms.Button();
            this.txtBuscarE = new System.Windows.Forms.Label();
            this.txtBuscarUsuario = new System.Windows.Forms.TextBox();
            this.tblUsuarios = new System.Windows.Forms.DataGridView();
            this.IDUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Contraseña = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Permisos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FechaRegistro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.gbxMenu = new System.Windows.Forms.GroupBox();
            this.lblMenuReportes = new System.Windows.Forms.Label();
            this.lblMenuUsuarios = new System.Windows.Forms.Label();
            this.lblMenuCategorias = new System.Windows.Forms.Label();
            this.lblMenuProductos = new System.Windows.Forms.Label();
            this.lblMenuCotizaciones = new System.Windows.Forms.Label();
            this.lblMenuVentas = new System.Windows.Forms.Label();
            this.lblMenuInicio = new System.Windows.Forms.Label();
            this.lblHora = new System.Windows.Forms.Label();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.lblMenuLogo = new System.Windows.Forms.Label();
            this.lblMenuFondo = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.gbxInfo.SuspendLayout();
            this.gbxRoles.SuspendLayout();
            this.grBPermisos.SuspendLayout();
            this.gbxBuscar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblUsuarios)).BeginInit();
            this.gbxMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTotalUsuarios
            // 
            this.lblTotalUsuarios.AutoSize = true;
            this.lblTotalUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUsuarios.Location = new System.Drawing.Point(558, 400);
            this.lblTotalUsuarios.Name = "lblTotalUsuarios";
            this.lblTotalUsuarios.Size = new System.Drawing.Size(223, 29);
            this.lblTotalUsuarios.TabIndex = 33;
            this.lblTotalUsuarios.Text = "Total de usuarios:";
            // 
            // gbxInfo
            // 
            this.gbxInfo.Controls.Add(this.gbxRoles);
            this.gbxInfo.Controls.Add(this.lblNombre);
            this.gbxInfo.Controls.Add(this.grBPermisos);
            this.gbxInfo.Controls.Add(this.txtNombre);
            this.gbxInfo.Controls.Add(this.lblContraseña);
            this.gbxInfo.Controls.Add(this.lblEmail);
            this.gbxInfo.Controls.Add(this.txtContraseña);
            this.gbxInfo.Controls.Add(this.txtEmail);
            this.gbxInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxInfo.Location = new System.Drawing.Point(10, 103);
            this.gbxInfo.Name = "gbxInfo";
            this.gbxInfo.Size = new System.Drawing.Size(645, 281);
            this.gbxInfo.TabIndex = 32;
            this.gbxInfo.TabStop = false;
            this.gbxInfo.Text = "Informacion del usuario";
            this.gbxInfo.UseCompatibleTextRendering = true;
            // 
            // gbxRoles
            // 
            this.gbxRoles.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.gbxRoles.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.gbxRoles.Controls.Add(this.rdbEncargadoCaja);
            this.gbxRoles.Controls.Add(this.rdbGerente);
            this.gbxRoles.Controls.Add(this.rdbAlmacenista);
            this.gbxRoles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gbxRoles.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxRoles.Location = new System.Drawing.Point(23, 187);
            this.gbxRoles.Name = "gbxRoles";
            this.gbxRoles.Size = new System.Drawing.Size(158, 88);
            this.gbxRoles.TabIndex = 27;
            this.gbxRoles.TabStop = false;
            this.gbxRoles.Text = "Roles";
            this.gbxRoles.UseCompatibleTextRendering = true;
            // 
            // rdbEncargadoCaja
            // 
            this.rdbEncargadoCaja.AutoSize = true;
            this.rdbEncargadoCaja.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbEncargadoCaja.Location = new System.Drawing.Point(16, 60);
            this.rdbEncargadoCaja.Name = "rdbEncargadoCaja";
            this.rdbEncargadoCaja.Size = new System.Drawing.Size(140, 20);
            this.rdbEncargadoCaja.TabIndex = 21;
            this.rdbEncargadoCaja.TabStop = true;
            this.rdbEncargadoCaja.Text = "Encargado de caja";
            this.rdbEncargadoCaja.UseVisualStyleBackColor = true;
            this.rdbEncargadoCaja.CheckedChanged += new System.EventHandler(this.rdbEncargadoCaja_CheckedChanged);
            // 
            // rdbGerente
            // 
            this.rdbGerente.AutoSize = true;
            this.rdbGerente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbGerente.Location = new System.Drawing.Point(16, 25);
            this.rdbGerente.Name = "rdbGerente";
            this.rdbGerente.Size = new System.Drawing.Size(73, 20);
            this.rdbGerente.TabIndex = 22;
            this.rdbGerente.TabStop = true;
            this.rdbGerente.Text = "Gerente";
            this.rdbGerente.UseVisualStyleBackColor = true;
            this.rdbGerente.CheckedChanged += new System.EventHandler(this.rdbGerente_CheckedChanged);
            // 
            // rdbAlmacenista
            // 
            this.rdbAlmacenista.AutoSize = true;
            this.rdbAlmacenista.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbAlmacenista.Location = new System.Drawing.Point(16, 43);
            this.rdbAlmacenista.Name = "rdbAlmacenista";
            this.rdbAlmacenista.Size = new System.Drawing.Size(99, 20);
            this.rdbAlmacenista.TabIndex = 23;
            this.rdbAlmacenista.TabStop = true;
            this.rdbAlmacenista.Text = "Almacenista";
            this.rdbAlmacenista.UseVisualStyleBackColor = true;
            this.rdbAlmacenista.CheckedChanged += new System.EventHandler(this.rdbAlmacenista_CheckedChanged);
            // 
            // lblNombre
            // 
            this.lblNombre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("MS Reference Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(51, 38);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(126, 29);
            this.lblNombre.TabIndex = 26;
            this.lblNombre.Text = "Nombre:";
            // 
            // grBPermisos
            // 
            this.grBPermisos.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.grBPermisos.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.grBPermisos.Controls.Add(this.chkReportes);
            this.grBPermisos.Controls.Add(this.chkUsuarios);
            this.grBPermisos.Controls.Add(this.lblPermisos);
            this.grBPermisos.Controls.Add(this.chkVentas);
            this.grBPermisos.Controls.Add(this.chkProductos);
            this.grBPermisos.Controls.Add(this.chkCategorias);
            this.grBPermisos.Controls.Add(this.chkCotizaciones);
            this.grBPermisos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grBPermisos.Location = new System.Drawing.Point(453, 46);
            this.grBPermisos.Name = "grBPermisos";
            this.grBPermisos.Size = new System.Drawing.Size(175, 164);
            this.grBPermisos.TabIndex = 28;
            this.grBPermisos.TabStop = false;
            this.grBPermisos.UseCompatibleTextRendering = true;
            this.grBPermisos.Enter += new System.EventHandler(this.grBPermisos_Enter);
            // 
            // chkReportes
            // 
            this.chkReportes.AutoSize = true;
            this.chkReportes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkReportes.Location = new System.Drawing.Point(9, 42);
            this.chkReportes.Name = "chkReportes";
            this.chkReportes.Size = new System.Drawing.Size(82, 20);
            this.chkReportes.TabIndex = 21;
            this.chkReportes.Text = "Reportes";
            this.chkReportes.UseVisualStyleBackColor = true;
            this.chkReportes.CheckedChanged += new System.EventHandler(this.chkReportes_CheckedChanged);
            // 
            // chkUsuarios
            // 
            this.chkUsuarios.AutoSize = true;
            this.chkUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUsuarios.Location = new System.Drawing.Point(9, 108);
            this.chkUsuarios.Name = "chkUsuarios";
            this.chkUsuarios.Size = new System.Drawing.Size(148, 20);
            this.chkUsuarios.TabIndex = 20;
            this.chkUsuarios.Text = "Gestion de Usuarios";
            this.chkUsuarios.UseVisualStyleBackColor = true;
            this.chkUsuarios.CheckedChanged += new System.EventHandler(this.chkUsuarios_CheckedChanged);
            // 
            // lblPermisos
            // 
            this.lblPermisos.AutoSize = true;
            this.lblPermisos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPermisos.Location = new System.Drawing.Point(26, 0);
            this.lblPermisos.Name = "lblPermisos";
            this.lblPermisos.Size = new System.Drawing.Size(87, 20);
            this.lblPermisos.TabIndex = 11;
            this.lblPermisos.Text = "Permisos:";
            // 
            // chkVentas
            // 
            this.chkVentas.AutoSize = true;
            this.chkVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkVentas.Location = new System.Drawing.Point(9, 21);
            this.chkVentas.Name = "chkVentas";
            this.chkVentas.Size = new System.Drawing.Size(68, 20);
            this.chkVentas.TabIndex = 14;
            this.chkVentas.Text = "Ventas";
            this.chkVentas.UseVisualStyleBackColor = true;
            this.chkVentas.CheckedChanged += new System.EventHandler(this.chkVentas_CheckedChanged);
            // 
            // chkProductos
            // 
            this.chkProductos.AutoSize = true;
            this.chkProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkProductos.Location = new System.Drawing.Point(9, 132);
            this.chkProductos.Name = "chkProductos";
            this.chkProductos.Size = new System.Drawing.Size(155, 20);
            this.chkProductos.TabIndex = 15;
            this.chkProductos.Text = "Gestion de Productos";
            this.chkProductos.UseVisualStyleBackColor = true;
            this.chkProductos.CheckedChanged += new System.EventHandler(this.chkProductos_CheckedChanged);
            // 
            // chkCategorias
            // 
            this.chkCategorias.AutoSize = true;
            this.chkCategorias.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCategorias.Location = new System.Drawing.Point(9, 63);
            this.chkCategorias.Name = "chkCategorias";
            this.chkCategorias.Size = new System.Drawing.Size(92, 20);
            this.chkCategorias.TabIndex = 17;
            this.chkCategorias.Text = "Categorías";
            this.chkCategorias.UseVisualStyleBackColor = true;
            this.chkCategorias.CheckedChanged += new System.EventHandler(this.chkCategorias_CheckedChanged);
            // 
            // chkCotizaciones
            // 
            this.chkCotizaciones.AutoSize = true;
            this.chkCotizaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCotizaciones.Location = new System.Drawing.Point(9, 86);
            this.chkCotizaciones.Name = "chkCotizaciones";
            this.chkCotizaciones.Size = new System.Drawing.Size(103, 20);
            this.chkCotizaciones.TabIndex = 19;
            this.chkCotizaciones.Text = "Cotizaciones";
            this.chkCotizaciones.UseVisualStyleBackColor = true;
            this.chkCotizaciones.CheckedChanged += new System.EventHandler(this.chkCotizaciones_CheckedChanged);
            // 
            // txtNombre
            // 
            this.txtNombre.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombre.Location = new System.Drawing.Point(183, 36);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(261, 35);
            this.txtNombre.TabIndex = 25;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // lblContraseña
            // 
            this.lblContraseña.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Font = new System.Drawing.Font("MS Reference Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContraseña.Location = new System.Drawing.Point(6, 141);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(171, 29);
            this.lblContraseña.TabIndex = 4;
            this.lblContraseña.Text = "Contraseña:";
            this.lblContraseña.Click += new System.EventHandler(this.lblContraseña_Click);
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("MS Reference Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(83, 88);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(94, 29);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email:";
            // 
            // txtContraseña
            // 
            this.txtContraseña.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtContraseña.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContraseña.Location = new System.Drawing.Point(183, 139);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(171, 35);
            this.txtContraseña.TabIndex = 2;
            this.txtContraseña.UseSystemPasswordChar = true;
            this.txtContraseña.TextChanged += new System.EventHandler(this.txtContraseña_TextChanged);
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(183, 86);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(261, 35);
            this.txtEmail.TabIndex = 1;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // lblGestion
            // 
            this.lblGestion.AutoSize = true;
            this.lblGestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGestion.Location = new System.Drawing.Point(12, 66);
            this.lblGestion.Name = "lblGestion";
            this.lblGestion.Size = new System.Drawing.Size(274, 31);
            this.lblGestion.TabIndex = 31;
            this.lblGestion.Text = "Gestión de usuarios";
            // 
            // gbxBuscar
            // 
            this.gbxBuscar.Controls.Add(this.btnBuscarUsuario);
            this.gbxBuscar.Controls.Add(this.txtBuscarE);
            this.gbxBuscar.Controls.Add(this.txtBuscarUsuario);
            this.gbxBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbxBuscar.Location = new System.Drawing.Point(10, 432);
            this.gbxBuscar.Name = "gbxBuscar";
            this.gbxBuscar.Size = new System.Drawing.Size(752, 80);
            this.gbxBuscar.TabIndex = 30;
            this.gbxBuscar.TabStop = false;
            this.gbxBuscar.Text = "Buscar usuario existente";
            // 
            // btnBuscarUsuario
            // 
            this.btnBuscarUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarUsuario.BackColor = System.Drawing.Color.DimGray;
            this.btnBuscarUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarUsuario.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnBuscarUsuario.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkGray;
            this.btnBuscarUsuario.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
            this.btnBuscarUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarUsuario.ForeColor = System.Drawing.Color.White;
            this.btnBuscarUsuario.Location = new System.Drawing.Point(329, 31);
            this.btnBuscarUsuario.Name = "btnBuscarUsuario";
            this.btnBuscarUsuario.Size = new System.Drawing.Size(91, 35);
            this.btnBuscarUsuario.TabIndex = 39;
            this.btnBuscarUsuario.Text = "Buscar";
            this.btnBuscarUsuario.UseVisualStyleBackColor = false;
            this.btnBuscarUsuario.Click += new System.EventHandler(this.btnBuscarUsuario_Click);
            // 
            // txtBuscarE
            // 
            this.txtBuscarE.AutoSize = true;
            this.txtBuscarE.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscarE.Location = new System.Drawing.Point(6, 33);
            this.txtBuscarE.Name = "txtBuscarE";
            this.txtBuscarE.Size = new System.Drawing.Size(135, 29);
            this.txtBuscarE.TabIndex = 2;
            this.txtBuscarE.Text = "IDUsuario:";
            // 
            // txtBuscarUsuario
            // 
            this.txtBuscarUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscarUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscarUsuario.Location = new System.Drawing.Point(146, 31);
            this.txtBuscarUsuario.Name = "txtBuscarUsuario";
            this.txtBuscarUsuario.Size = new System.Drawing.Size(165, 35);
            this.txtBuscarUsuario.TabIndex = 0;
            // 
            // tblUsuarios
            // 
            this.tblUsuarios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tblUsuarios.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.tblUsuarios.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tblUsuarios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.tblUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tblUsuarios.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDUsuario,
            this.Nombre,
            this.Email,
            this.Contraseña,
            this.Rol,
            this.Permisos,
            this.FechaRegistro});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tblUsuarios.DefaultCellStyle = dataGridViewCellStyle2;
            this.tblUsuarios.Location = new System.Drawing.Point(10, 518);
            this.tblUsuarios.Name = "tblUsuarios";
            this.tblUsuarios.RowHeadersVisible = false;
            this.tblUsuarios.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.tblUsuarios.Size = new System.Drawing.Size(750, 132);
            this.tblUsuarios.TabIndex = 26;
            // 
            // IDUsuario
            // 
            this.IDUsuario.HeaderText = "IDUsuario";
            this.IDUsuario.Name = "IDUsuario";
            // 
            // Nombre
            // 
            this.Nombre.HeaderText = "Nombre";
            this.Nombre.Name = "Nombre";
            // 
            // Email
            // 
            this.Email.HeaderText = "Email";
            this.Email.Name = "Email";
            // 
            // Contraseña
            // 
            this.Contraseña.HeaderText = "Contraseña";
            this.Contraseña.Name = "Contraseña";
            // 
            // Rol
            // 
            this.Rol.HeaderText = "Rol";
            this.Rol.Name = "Rol";
            // 
            // Permisos
            // 
            this.Permisos.HeaderText = "Permisos";
            this.Permisos.Name = "Permisos";
            // 
            // FechaRegistro
            // 
            this.FechaRegistro.HeaderText = "FechaRegistro";
            this.FechaRegistro.Name = "FechaRegistro";
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Red;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnEliminar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Firebrick;
            this.btnEliminar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(222, 390);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(113, 36);
            this.btnEliminar.TabIndex = 29;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnLimpiar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnLimpiar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(349, 389);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(111, 37);
            this.btnLimpiar.TabIndex = 28;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.BackColor = System.Drawing.Color.DarkGreen;
            this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnRegistrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnRegistrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(93, 390);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(111, 36);
            this.btnRegistrar.TabIndex = 27;
            this.btnRegistrar.Text = "Registrar";
            this.btnRegistrar.UseVisualStyleBackColor = false;
            this.btnRegistrar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // gbxMenu
            // 
            this.gbxMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbxMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.gbxMenu.Controls.Add(this.lblMenuReportes);
            this.gbxMenu.Controls.Add(this.lblMenuUsuarios);
            this.gbxMenu.Controls.Add(this.lblMenuCategorias);
            this.gbxMenu.Controls.Add(this.lblMenuProductos);
            this.gbxMenu.Controls.Add(this.lblMenuCotizaciones);
            this.gbxMenu.Controls.Add(this.lblMenuVentas);
            this.gbxMenu.Controls.Add(this.lblMenuInicio);
            this.gbxMenu.Controls.Add(this.lblHora);
            this.gbxMenu.Controls.Add(this.lblUbicacion);
            this.gbxMenu.Controls.Add(this.lblMenuLogo);
            this.gbxMenu.Controls.Add(this.lblMenuFondo);
            this.gbxMenu.Controls.Add(this.lblFecha);
            this.gbxMenu.Location = new System.Drawing.Point(-1, -8);
            this.gbxMenu.Margin = new System.Windows.Forms.Padding(0);
            this.gbxMenu.Name = "gbxMenu";
            this.gbxMenu.Padding = new System.Windows.Forms.Padding(0);
            this.gbxMenu.Size = new System.Drawing.Size(1268, 63);
            this.gbxMenu.TabIndex = 35;
            this.gbxMenu.TabStop = false;
            // 
            // lblMenuReportes
            // 
            this.lblMenuReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuReportes.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuReportes.Location = new System.Drawing.Point(650, 9);
            this.lblMenuReportes.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuReportes.Name = "lblMenuReportes";
            this.lblMenuReportes.Size = new System.Drawing.Size(99, 54);
            this.lblMenuReportes.TabIndex = 87;
            this.lblMenuReportes.Text = "Reportes";
            this.lblMenuReportes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuReportes.Click += new System.EventHandler(this.lblMenuReportes_Click);
            // 
            // lblMenuUsuarios
            // 
            this.lblMenuUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblMenuUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuUsuarios.ForeColor = System.Drawing.Color.White;
            this.lblMenuUsuarios.Location = new System.Drawing.Point(551, 8);
            this.lblMenuUsuarios.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuUsuarios.Name = "lblMenuUsuarios";
            this.lblMenuUsuarios.Size = new System.Drawing.Size(99, 55);
            this.lblMenuUsuarios.TabIndex = 86;
            this.lblMenuUsuarios.Text = "Usuarios";
            this.lblMenuUsuarios.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuUsuarios.Click += new System.EventHandler(this.lblMenuUsuarios_Click);
            // 
            // lblMenuCategorias
            // 
            this.lblMenuCategorias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuCategorias.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuCategorias.ForeColor = System.Drawing.Color.Black;
            this.lblMenuCategorias.Location = new System.Drawing.Point(431, 8);
            this.lblMenuCategorias.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuCategorias.Name = "lblMenuCategorias";
            this.lblMenuCategorias.Size = new System.Drawing.Size(120, 55);
            this.lblMenuCategorias.TabIndex = 85;
            this.lblMenuCategorias.Text = "Categorías";
            this.lblMenuCategorias.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMenuProductos
            // 
            this.lblMenuProductos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuProductos.ForeColor = System.Drawing.Color.Black;
            this.lblMenuProductos.Location = new System.Drawing.Point(320, 8);
            this.lblMenuProductos.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuProductos.Name = "lblMenuProductos";
            this.lblMenuProductos.Size = new System.Drawing.Size(111, 55);
            this.lblMenuProductos.TabIndex = 84;
            this.lblMenuProductos.Text = "Productos";
            this.lblMenuProductos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMenuCotizaciones
            // 
            this.lblMenuCotizaciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuCotizaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuCotizaciones.ForeColor = System.Drawing.Color.Black;
            this.lblMenuCotizaciones.Location = new System.Drawing.Point(182, 10);
            this.lblMenuCotizaciones.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuCotizaciones.Name = "lblMenuCotizaciones";
            this.lblMenuCotizaciones.Size = new System.Drawing.Size(140, 53);
            this.lblMenuCotizaciones.TabIndex = 83;
            this.lblMenuCotizaciones.Text = "Cotizaciones";
            this.lblMenuCotizaciones.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMenuVentas
            // 
            this.lblMenuVentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuVentas.ForeColor = System.Drawing.Color.Black;
            this.lblMenuVentas.Location = new System.Drawing.Point(89, 8);
            this.lblMenuVentas.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuVentas.Name = "lblMenuVentas";
            this.lblMenuVentas.Size = new System.Drawing.Size(93, 55);
            this.lblMenuVentas.TabIndex = 82;
            this.lblMenuVentas.Text = "Ventas";
            this.lblMenuVentas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMenuInicio
            // 
            this.lblMenuInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuInicio.ForeColor = System.Drawing.Color.Black;
            this.lblMenuInicio.Location = new System.Drawing.Point(-7, 8);
            this.lblMenuInicio.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuInicio.Name = "lblMenuInicio";
            this.lblMenuInicio.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblMenuInicio.Size = new System.Drawing.Size(96, 55);
            this.lblMenuInicio.TabIndex = 81;
            this.lblMenuInicio.Text = "Inicio";
            this.lblMenuInicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHora
            // 
            this.lblHora.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHora.AutoSize = true;
            this.lblHora.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.Color.White;
            this.lblHora.Location = new System.Drawing.Point(949, 9);
            this.lblHora.Margin = new System.Windows.Forms.Padding(0);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(48, 20);
            this.lblHora.TabIndex = 9;
            this.lblHora.Text = "Hora:";
            this.lblHora.Click += new System.EventHandler(this.lblHora_Click);
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUbicacion.AutoSize = true;
            this.lblUbicacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblUbicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUbicacion.ForeColor = System.Drawing.Color.White;
            this.lblUbicacion.Location = new System.Drawing.Point(771, 30);
            this.lblUbicacion.Margin = new System.Windows.Forms.Padding(0);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(83, 20);
            this.lblUbicacion.TabIndex = 8;
            this.lblUbicacion.Text = "Ubicacion:";
            this.lblUbicacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUbicacion.Click += new System.EventHandler(this.lblUbicacion_Click);
            // 
            // lblMenuLogo
            // 
            this.lblMenuLogo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMenuLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuLogo.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuLogo.Image = global::MotoAccess.Properties.Resources.logo_horizontal_transparente;
            this.lblMenuLogo.Location = new System.Drawing.Point(1048, 9);
            this.lblMenuLogo.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuLogo.Name = "lblMenuLogo";
            this.lblMenuLogo.Size = new System.Drawing.Size(220, 55);
            this.lblMenuLogo.TabIndex = 0;
            this.lblMenuLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMenuFondo
            // 
            this.lblMenuFondo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMenuFondo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblMenuFondo.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuFondo.Location = new System.Drawing.Point(667, 8);
            this.lblMenuFondo.Margin = new System.Windows.Forms.Padding(0);
            this.lblMenuFondo.Name = "lblMenuFondo";
            this.lblMenuFondo.Size = new System.Drawing.Size(104, 57);
            this.lblMenuFondo.TabIndex = 5;
            this.lblMenuFondo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMenuFondo.UseCompatibleTextRendering = true;
            // 
            // lblFecha
            // 
            this.lblFecha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFecha.AutoSize = true;
            this.lblFecha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.White;
            this.lblFecha.Location = new System.Drawing.Point(794, 9);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(58, 20);
            this.lblFecha.TabIndex = 4;
            this.lblFecha.Text = "Fecha:";
            this.lblFecha.Click += new System.EventHandler(this.lblFecha_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // frmUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.gbxMenu);
            this.Controls.Add(this.lblTotalUsuarios);
            this.Controls.Add(this.gbxInfo);
            this.Controls.Add(this.lblGestion);
            this.Controls.Add(this.gbxBuscar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.tblUsuarios);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmUsuarios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MotoAccess";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Usuarios_FormClosing);
            this.Load += new System.EventHandler(this.Form5_Load);
            this.gbxInfo.ResumeLayout(false);
            this.gbxInfo.PerformLayout();
            this.gbxRoles.ResumeLayout(false);
            this.gbxRoles.PerformLayout();
            this.grBPermisos.ResumeLayout(false);
            this.grBPermisos.PerformLayout();
            this.gbxBuscar.ResumeLayout(false);
            this.gbxBuscar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tblUsuarios)).EndInit();
            this.gbxMenu.ResumeLayout(false);
            this.gbxMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTotalUsuarios;
        private System.Windows.Forms.GroupBox gbxInfo;
        private System.Windows.Forms.GroupBox grBPermisos;
        private System.Windows.Forms.CheckBox chkUsuarios;
        private System.Windows.Forms.Label lblPermisos;
        private System.Windows.Forms.CheckBox chkVentas;
        private System.Windows.Forms.CheckBox chkProductos;
        private System.Windows.Forms.CheckBox chkCategorias;
        private System.Windows.Forms.CheckBox chkCotizaciones;
        private System.Windows.Forms.GroupBox gbxRoles;
        private System.Windows.Forms.RadioButton rdbEncargadoCaja;
        private System.Windows.Forms.RadioButton rdbGerente;
        private System.Windows.Forms.RadioButton rdbAlmacenista;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblContraseña;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblGestion;
        private System.Windows.Forms.GroupBox gbxBuscar;
        private System.Windows.Forms.TextBox txtBuscarUsuario;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.DataGridView tblUsuarios;
        private System.Windows.Forms.GroupBox gbxMenu;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.Label lblMenuLogo;
        private System.Windows.Forms.Label lblMenuFondo;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label txtBuscarE;
        private System.Windows.Forms.Button btnBuscarUsuario;
        private System.Windows.Forms.CheckBox chkReportes;
        private System.Windows.Forms.Label lblMenuReportes;
        private System.Windows.Forms.Label lblMenuUsuarios;
        private System.Windows.Forms.Label lblMenuCategorias;
        private System.Windows.Forms.Label lblMenuProductos;
        private System.Windows.Forms.Label lblMenuCotizaciones;
        private System.Windows.Forms.Label lblMenuVentas;
        private System.Windows.Forms.Label lblMenuInicio;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn Contraseña;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rol;
        private System.Windows.Forms.DataGridViewTextBoxColumn Permisos;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaRegistro;
        private System.Windows.Forms.Timer timer1;
    }
}
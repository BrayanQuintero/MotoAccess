namespace MotoAccess
{
    partial class Usuarios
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Usuarios));
            this.lblTotalUsuarios = new System.Windows.Forms.Label();
            this.grBInfo = new System.Windows.Forms.GroupBox();
            this.grBPermisos = new System.Windows.Forms.GroupBox();
            this.chkUsuarios = new System.Windows.Forms.CheckBox();
            this.lblPermisos = new System.Windows.Forms.Label();
            this.chkVentas = new System.Windows.Forms.CheckBox();
            this.chkProductos = new System.Windows.Forms.CheckBox();
            this.chkClientes = new System.Windows.Forms.CheckBox();
            this.chkPromociones = new System.Windows.Forms.CheckBox();
            this.chkCotizaciones = new System.Windows.Forms.CheckBox();
            this.chkStock = new System.Windows.Forms.CheckBox();
            this.grBRoles = new System.Windows.Forms.GroupBox();
            this.lblRoles = new System.Windows.Forms.Label();
            this.rdbEncargadoCaja = new System.Windows.Forms.RadioButton();
            this.rdbGerente = new System.Windows.Forms.RadioButton();
            this.rdbAlmacenista = new System.Windows.Forms.RadioButton();
            this.lblNombreU = new System.Windows.Forms.Label();
            this.txtNombreU = new System.Windows.Forms.TextBox();
            this.lblContraseña = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grBBuscar = new System.Windows.Forms.GroupBox();
            this.txtBuscarE = new System.Windows.Forms.Label();
            this.txtBuscarUsuario = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.gbxMenu = new System.Windows.Forms.GroupBox();
            this.lblHora = new System.Windows.Forms.Label();
            this.lblUbicacion = new System.Windows.Forms.Label();
            this.lblInicio = new System.Windows.Forms.Label();
            this.lblCotizaciones = new System.Windows.Forms.Label();
            this.lblVentas = new System.Windows.Forms.Label();
            this.lbllogo = new System.Windows.Forms.Label();
            this.lblProductos = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblUsuarios = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.btnBuscarUsuario = new System.Windows.Forms.Button();
            this.grBInfo.SuspendLayout();
            this.grBPermisos.SuspendLayout();
            this.grBRoles.SuspendLayout();
            this.grBBuscar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gbxMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTotalUsuarios
            // 
            this.lblTotalUsuarios.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalUsuarios.AutoSize = true;
            this.lblTotalUsuarios.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUsuarios.Location = new System.Drawing.Point(652, 398);
            this.lblTotalUsuarios.Name = "lblTotalUsuarios";
            this.lblTotalUsuarios.Size = new System.Drawing.Size(118, 17);
            this.lblTotalUsuarios.TabIndex = 33;
            this.lblTotalUsuarios.Text = "Total de usuarios:";
            // 
            // grBInfo
            // 
            this.grBInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grBInfo.Controls.Add(this.grBRoles);
            this.grBInfo.Controls.Add(this.lblNombreU);
            this.grBInfo.Controls.Add(this.grBPermisos);
            this.grBInfo.Controls.Add(this.txtNombreU);
            this.grBInfo.Controls.Add(this.lblContraseña);
            this.grBInfo.Controls.Add(this.lblEmail);
            this.grBInfo.Controls.Add(this.txtContraseña);
            this.grBInfo.Controls.Add(this.txtEmail);
            this.grBInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grBInfo.Location = new System.Drawing.Point(10, 103);
            this.grBInfo.Name = "grBInfo";
            this.grBInfo.Size = new System.Drawing.Size(523, 265);
            this.grBInfo.TabIndex = 32;
            this.grBInfo.TabStop = false;
            this.grBInfo.Text = "Informacion del usuario";
            this.grBInfo.UseCompatibleTextRendering = true;
            // 
            // grBPermisos
            // 
            this.grBPermisos.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.grBPermisos.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.grBPermisos.Controls.Add(this.chkUsuarios);
            this.grBPermisos.Controls.Add(this.lblPermisos);
            this.grBPermisos.Controls.Add(this.chkVentas);
            this.grBPermisos.Controls.Add(this.chkProductos);
            this.grBPermisos.Controls.Add(this.chkClientes);
            this.grBPermisos.Controls.Add(this.chkPromociones);
            this.grBPermisos.Controls.Add(this.chkCotizaciones);
            this.grBPermisos.Controls.Add(this.chkStock);
            this.grBPermisos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grBPermisos.Location = new System.Drawing.Point(331, 28);
            this.grBPermisos.Name = "grBPermisos";
            this.grBPermisos.Size = new System.Drawing.Size(175, 188);
            this.grBPermisos.TabIndex = 28;
            this.grBPermisos.TabStop = false;
            this.grBPermisos.UseCompatibleTextRendering = true;
            // 
            // chkUsuarios
            // 
            this.chkUsuarios.AutoSize = true;
            this.chkUsuarios.Location = new System.Drawing.Point(42, 140);
            this.chkUsuarios.Name = "chkUsuarios";
            this.chkUsuarios.Size = new System.Drawing.Size(121, 17);
            this.chkUsuarios.TabIndex = 20;
            this.chkUsuarios.Text = "Gestion de Usuarios";
            this.chkUsuarios.UseVisualStyleBackColor = true;
            // 
            // lblPermisos
            // 
            this.lblPermisos.AutoSize = true;
            this.lblPermisos.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPermisos.Location = new System.Drawing.Point(26, 0);
            this.lblPermisos.Name = "lblPermisos";
            this.lblPermisos.Size = new System.Drawing.Size(78, 16);
            this.lblPermisos.TabIndex = 11;
            this.lblPermisos.Text = "Permisos:";
            // 
            // chkVentas
            // 
            this.chkVentas.AutoSize = true;
            this.chkVentas.Location = new System.Drawing.Point(42, 42);
            this.chkVentas.Name = "chkVentas";
            this.chkVentas.Size = new System.Drawing.Size(59, 17);
            this.chkVentas.TabIndex = 14;
            this.chkVentas.Text = "Ventas";
            this.chkVentas.UseVisualStyleBackColor = true;
            // 
            // chkProductos
            // 
            this.chkProductos.AutoSize = true;
            this.chkProductos.Location = new System.Drawing.Point(42, 163);
            this.chkProductos.Name = "chkProductos";
            this.chkProductos.Size = new System.Drawing.Size(128, 17);
            this.chkProductos.TabIndex = 15;
            this.chkProductos.Text = "Gestion de Productos";
            this.chkProductos.UseVisualStyleBackColor = true;
            // 
            // chkClientes
            // 
            this.chkClientes.AutoSize = true;
            this.chkClientes.Location = new System.Drawing.Point(42, 115);
            this.chkClientes.Name = "chkClientes";
            this.chkClientes.Size = new System.Drawing.Size(117, 17);
            this.chkClientes.TabIndex = 16;
            this.chkClientes.Text = "Gestion de Clientes";
            this.chkClientes.UseVisualStyleBackColor = true;
            // 
            // chkPromociones
            // 
            this.chkPromociones.AutoSize = true;
            this.chkPromociones.Location = new System.Drawing.Point(42, 92);
            this.chkPromociones.Name = "chkPromociones";
            this.chkPromociones.Size = new System.Drawing.Size(87, 17);
            this.chkPromociones.TabIndex = 17;
            this.chkPromociones.Text = "Promociones";
            this.chkPromociones.UseVisualStyleBackColor = true;
            // 
            // chkCotizaciones
            // 
            this.chkCotizaciones.AutoSize = true;
            this.chkCotizaciones.Location = new System.Drawing.Point(42, 69);
            this.chkCotizaciones.Name = "chkCotizaciones";
            this.chkCotizaciones.Size = new System.Drawing.Size(86, 17);
            this.chkCotizaciones.TabIndex = 19;
            this.chkCotizaciones.Text = "Cotizaciones";
            this.chkCotizaciones.UseVisualStyleBackColor = true;
            // 
            // chkStock
            // 
            this.chkStock.AutoSize = true;
            this.chkStock.Location = new System.Drawing.Point(42, 19);
            this.chkStock.Name = "chkStock";
            this.chkStock.Size = new System.Drawing.Size(52, 18);
            this.chkStock.TabIndex = 18;
            this.chkStock.Text = "Stock";
            this.chkStock.UseCompatibleTextRendering = true;
            this.chkStock.UseVisualStyleBackColor = true;
            // 
            // grBRoles
            // 
            this.grBRoles.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.grBRoles.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.grBRoles.Controls.Add(this.lblRoles);
            this.grBRoles.Controls.Add(this.rdbEncargadoCaja);
            this.grBRoles.Controls.Add(this.rdbGerente);
            this.grBRoles.Controls.Add(this.rdbAlmacenista);
            this.grBRoles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.grBRoles.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grBRoles.Location = new System.Drawing.Point(18, 147);
            this.grBRoles.Name = "grBRoles";
            this.grBRoles.Size = new System.Drawing.Size(200, 88);
            this.grBRoles.TabIndex = 27;
            this.grBRoles.TabStop = false;
            this.grBRoles.UseCompatibleTextRendering = true;
            // 
            // lblRoles
            // 
            this.lblRoles.AutoSize = true;
            this.lblRoles.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoles.Location = new System.Drawing.Point(15, 39);
            this.lblRoles.Name = "lblRoles";
            this.lblRoles.Size = new System.Drawing.Size(52, 16);
            this.lblRoles.TabIndex = 20;
            this.lblRoles.Text = "Roles:";
            // 
            // rdbEncargadoCaja
            // 
            this.rdbEncargadoCaja.AutoSize = true;
            this.rdbEncargadoCaja.Location = new System.Drawing.Point(81, 64);
            this.rdbEncargadoCaja.Name = "rdbEncargadoCaja";
            this.rdbEncargadoCaja.Size = new System.Drawing.Size(115, 17);
            this.rdbEncargadoCaja.TabIndex = 21;
            this.rdbEncargadoCaja.TabStop = true;
            this.rdbEncargadoCaja.Text = "Encargado de caja";
            this.rdbEncargadoCaja.UseVisualStyleBackColor = true;
            // 
            // rdbGerente
            // 
            this.rdbGerente.AutoSize = true;
            this.rdbGerente.Location = new System.Drawing.Point(81, 18);
            this.rdbGerente.Name = "rdbGerente";
            this.rdbGerente.Size = new System.Drawing.Size(63, 17);
            this.rdbGerente.TabIndex = 22;
            this.rdbGerente.TabStop = true;
            this.rdbGerente.Text = "Gerente";
            this.rdbGerente.UseVisualStyleBackColor = true;
            this.rdbGerente.CheckedChanged += new System.EventHandler(this.rdbVendedor_CheckedChanged);
            // 
            // rdbAlmacenista
            // 
            this.rdbAlmacenista.AutoSize = true;
            this.rdbAlmacenista.Location = new System.Drawing.Point(81, 41);
            this.rdbAlmacenista.Name = "rdbAlmacenista";
            this.rdbAlmacenista.Size = new System.Drawing.Size(82, 17);
            this.rdbAlmacenista.TabIndex = 23;
            this.rdbAlmacenista.TabStop = true;
            this.rdbAlmacenista.Text = "Almacenista";
            this.rdbAlmacenista.UseVisualStyleBackColor = true;
            // 
            // lblNombreU
            // 
            this.lblNombreU.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNombreU.AutoSize = true;
            this.lblNombreU.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreU.Location = new System.Drawing.Point(31, 47);
            this.lblNombreU.Name = "lblNombreU";
            this.lblNombreU.Size = new System.Drawing.Size(68, 16);
            this.lblNombreU.TabIndex = 26;
            this.lblNombreU.Text = "Nombre:";
            // 
            // txtNombreU
            // 
            this.txtNombreU.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombreU.Location = new System.Drawing.Point(117, 38);
            this.txtNombreU.Name = "txtNombreU";
            this.txtNombreU.Size = new System.Drawing.Size(191, 29);
            this.txtNombreU.TabIndex = 25;
            // 
            // lblContraseña
            // 
            this.lblContraseña.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblContraseña.AutoSize = true;
            this.lblContraseña.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContraseña.Location = new System.Drawing.Point(6, 113);
            this.lblContraseña.Name = "lblContraseña";
            this.lblContraseña.Size = new System.Drawing.Size(97, 16);
            this.lblContraseña.TabIndex = 4;
            this.lblContraseña.Text = "Contraseña:";
            // 
            // lblEmail
            // 
            this.lblEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("MS Reference Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(34, 77);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(51, 16);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email:";
            // 
            // txtContraseña
            // 
            this.txtContraseña.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtContraseña.Location = new System.Drawing.Point(117, 112);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(75, 29);
            this.txtContraseña.TabIndex = 2;
            this.txtContraseña.UseSystemPasswordChar = true;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.Location = new System.Drawing.Point(117, 77);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(191, 29);
            this.txtEmail.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(196, 24);
            this.label1.TabIndex = 31;
            this.label1.Text = "Gestión de usuarios";
            // 
            // grBBuscar
            // 
            this.grBBuscar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grBBuscar.Controls.Add(this.btnBuscarUsuario);
            this.grBBuscar.Controls.Add(this.txtBuscarE);
            this.grBBuscar.Controls.Add(this.txtBuscarUsuario);
            this.grBBuscar.Location = new System.Drawing.Point(35, 413);
            this.grBBuscar.Name = "grBBuscar";
            this.grBBuscar.Size = new System.Drawing.Size(752, 37);
            this.grBBuscar.TabIndex = 30;
            this.grBBuscar.TabStop = false;
            // 
            // txtBuscarE
            // 
            this.txtBuscarE.AutoSize = true;
            this.txtBuscarE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscarE.Location = new System.Drawing.Point(6, 9);
            this.txtBuscarE.Name = "txtBuscarE";
            this.txtBuscarE.Size = new System.Drawing.Size(120, 15);
            this.txtBuscarE.TabIndex = 2;
            this.txtBuscarE.Text = "Email del usuario";
            // 
            // txtBuscarUsuario
            // 
            this.txtBuscarUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBuscarUsuario.Location = new System.Drawing.Point(132, 9);
            this.txtBuscarUsuario.Name = "txtBuscarUsuario";
            this.txtBuscarUsuario.Size = new System.Drawing.Size(137, 20);
            this.txtBuscarUsuario.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(35, 456);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(752, 157);
            this.dataGridView1.TabIndex = 26;
            // 
            // btnBorrar
            // 
            this.btnBorrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBorrar.BackColor = System.Drawing.Color.Red;
            this.btnBorrar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBorrar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Firebrick;
            this.btnBorrar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnBorrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrar.Image = global::MotoAccess.Properties.Resources.delete;
            this.btnBorrar.Location = new System.Drawing.Point(243, 372);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(75, 36);
            this.btnBorrar.TabIndex = 29;
            this.btnBorrar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnCancelar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Image = global::MotoAccess.Properties.Resources.cancel;
            this.btnCancelar.Location = new System.Drawing.Point(341, 371);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(75, 37);
            this.btnCancelar.TabIndex = 28;
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAgregar.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregar.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnAgregar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Image = global::MotoAccess.Properties.Resources.add;
            this.btnAgregar.Location = new System.Drawing.Point(153, 371);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 37);
            this.btnAgregar.TabIndex = 27;
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // gbxMenu
            // 
            this.gbxMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gbxMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.gbxMenu.Controls.Add(this.lblHora);
            this.gbxMenu.Controls.Add(this.lblUbicacion);
            this.gbxMenu.Controls.Add(this.lblInicio);
            this.gbxMenu.Controls.Add(this.lblCotizaciones);
            this.gbxMenu.Controls.Add(this.lblVentas);
            this.gbxMenu.Controls.Add(this.lbllogo);
            this.gbxMenu.Controls.Add(this.lblProductos);
            this.gbxMenu.Controls.Add(this.label2);
            this.gbxMenu.Controls.Add(this.lblUsuarios);
            this.gbxMenu.Controls.Add(this.lblFecha);
            this.gbxMenu.Location = new System.Drawing.Point(-1, -8);
            this.gbxMenu.Margin = new System.Windows.Forms.Padding(0);
            this.gbxMenu.Name = "gbxMenu";
            this.gbxMenu.Padding = new System.Windows.Forms.Padding(0);
            this.gbxMenu.Size = new System.Drawing.Size(1268, 63);
            this.gbxMenu.TabIndex = 35;
            this.gbxMenu.TabStop = false;
            // 
            // lblHora
            // 
            this.lblHora.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHora.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHora.ForeColor = System.Drawing.Color.White;
            this.lblHora.Location = new System.Drawing.Point(949, 9);
            this.lblHora.Margin = new System.Windows.Forms.Padding(0);
            this.lblHora.Name = "lblHora";
            this.lblHora.Size = new System.Drawing.Size(99, 21);
            this.lblHora.TabIndex = 9;
            this.lblHora.Text = "Hora: 05:56";
            this.lblHora.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUbicacion
            // 
            this.lblUbicacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUbicacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblUbicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUbicacion.ForeColor = System.Drawing.Color.White;
            this.lblUbicacion.Location = new System.Drawing.Point(771, 30);
            this.lblUbicacion.Margin = new System.Windows.Forms.Padding(0);
            this.lblUbicacion.Name = "lblUbicacion";
            this.lblUbicacion.Size = new System.Drawing.Size(277, 33);
            this.lblUbicacion.TabIndex = 8;
            this.lblUbicacion.Text = "Ubicacion: Navojoa, Sonora";
            this.lblUbicacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInicio
            // 
            this.lblInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblInicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInicio.ForeColor = System.Drawing.Color.Black;
            this.lblInicio.Location = new System.Drawing.Point(0, 8);
            this.lblInicio.Margin = new System.Windows.Forms.Padding(0);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.Size = new System.Drawing.Size(96, 55);
            this.lblInicio.TabIndex = 7;
            this.lblInicio.Text = "Inicio";
            this.lblInicio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblInicio.Click += new System.EventHandler(this.lblInicio_Click);
            this.lblInicio.MouseHover += new System.EventHandler(this.lblInicio_MouseHover);
            // 
            // lblCotizaciones
            // 
            this.lblCotizaciones.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblCotizaciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCotizaciones.ForeColor = System.Drawing.Color.Black;
            this.lblCotizaciones.Location = new System.Drawing.Point(203, 8);
            this.lblCotizaciones.Margin = new System.Windows.Forms.Padding(0);
            this.lblCotizaciones.Name = "lblCotizaciones";
            this.lblCotizaciones.Size = new System.Drawing.Size(184, 55);
            this.lblCotizaciones.TabIndex = 6;
            this.lblCotizaciones.Text = "Cotizaciones";
            this.lblCotizaciones.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblVentas
            // 
            this.lblVentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVentas.ForeColor = System.Drawing.Color.Black;
            this.lblVentas.Location = new System.Drawing.Point(96, 8);
            this.lblVentas.Margin = new System.Windows.Forms.Padding(0);
            this.lblVentas.Name = "lblVentas";
            this.lblVentas.Size = new System.Drawing.Size(107, 55);
            this.lblVentas.TabIndex = 1;
            this.lblVentas.Text = "Ventas";
            this.lblVentas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbllogo
            // 
            this.lbllogo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbllogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lbllogo.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllogo.Image = global::MotoAccess.Properties.Resources.logo_horizontal_transparente;
            this.lbllogo.Location = new System.Drawing.Point(1048, 9);
            this.lbllogo.Margin = new System.Windows.Forms.Padding(0);
            this.lbllogo.Name = "lbllogo";
            this.lbllogo.Size = new System.Drawing.Size(220, 55);
            this.lbllogo.TabIndex = 0;
            this.lbllogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblProductos
            // 
            this.lblProductos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductos.ForeColor = System.Drawing.Color.Black;
            this.lblProductos.Location = new System.Drawing.Point(387, 6);
            this.lblProductos.Margin = new System.Windows.Forms.Padding(0);
            this.lblProductos.Name = "lblProductos";
            this.lblProductos.Size = new System.Drawing.Size(147, 57);
            this.lblProductos.TabIndex = 2;
            this.lblProductos.Text = "Productos";
            this.lblProductos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(667, 8);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(104, 57);
            this.label2.TabIndex = 5;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.UseCompatibleTextRendering = true;
            // 
            // lblUsuarios
            // 
            this.lblUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblUsuarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsuarios.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(249)))), ((int)(((byte)(248)))));
            this.lblUsuarios.Location = new System.Drawing.Point(534, 6);
            this.lblUsuarios.Margin = new System.Windows.Forms.Padding(0);
            this.lblUsuarios.Name = "lblUsuarios";
            this.lblUsuarios.Size = new System.Drawing.Size(133, 57);
            this.lblUsuarios.TabIndex = 3;
            this.lblUsuarios.Text = "Usuarios";
            this.lblUsuarios.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFecha
            // 
            this.lblFecha.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFecha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(49)))), ((int)(((byte)(49)))));
            this.lblFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFecha.ForeColor = System.Drawing.Color.White;
            this.lblFecha.Location = new System.Drawing.Point(794, 9);
            this.lblFecha.Margin = new System.Windows.Forms.Padding(0);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(146, 21);
            this.lblFecha.TabIndex = 4;
            this.lblFecha.Text = "Fecha: 01/10/2025";
            this.lblFecha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnBuscarUsuario
            // 
            this.btnBuscarUsuario.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBuscarUsuario.BackColor = System.Drawing.Color.DimGray;
            this.btnBuscarUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBuscarUsuario.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            this.btnBuscarUsuario.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkGray;
            this.btnBuscarUsuario.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DimGray;
            this.btnBuscarUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBuscarUsuario.ForeColor = System.Drawing.Color.White;
            this.btnBuscarUsuario.Location = new System.Drawing.Point(275, 5);
            this.btnBuscarUsuario.Name = "btnBuscarUsuario";
            this.btnBuscarUsuario.Size = new System.Drawing.Size(76, 27);
            this.btnBuscarUsuario.TabIndex = 39;
            this.btnBuscarUsuario.Text = "Buscar";
            this.btnBuscarUsuario.UseVisualStyleBackColor = false;
            // 
            // Usuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.gbxMenu);
            this.Controls.Add(this.lblTotalUsuarios);
            this.Controls.Add(this.grBInfo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grBBuscar);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.dataGridView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Usuarios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MotoAccess";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Usuarios_FormClosing);
            this.Load += new System.EventHandler(this.Form5_Load);
            this.grBInfo.ResumeLayout(false);
            this.grBInfo.PerformLayout();
            this.grBPermisos.ResumeLayout(false);
            this.grBPermisos.PerformLayout();
            this.grBRoles.ResumeLayout(false);
            this.grBRoles.PerformLayout();
            this.grBBuscar.ResumeLayout(false);
            this.grBBuscar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gbxMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTotalUsuarios;
        private System.Windows.Forms.GroupBox grBInfo;
        private System.Windows.Forms.GroupBox grBPermisos;
        private System.Windows.Forms.CheckBox chkUsuarios;
        private System.Windows.Forms.Label lblPermisos;
        private System.Windows.Forms.CheckBox chkVentas;
        private System.Windows.Forms.CheckBox chkProductos;
        private System.Windows.Forms.CheckBox chkClientes;
        private System.Windows.Forms.CheckBox chkPromociones;
        private System.Windows.Forms.CheckBox chkCotizaciones;
        private System.Windows.Forms.CheckBox chkStock;
        private System.Windows.Forms.GroupBox grBRoles;
        private System.Windows.Forms.Label lblRoles;
        private System.Windows.Forms.RadioButton rdbEncargadoCaja;
        private System.Windows.Forms.RadioButton rdbGerente;
        private System.Windows.Forms.RadioButton rdbAlmacenista;
        private System.Windows.Forms.Label lblNombreU;
        private System.Windows.Forms.TextBox txtNombreU;
        private System.Windows.Forms.Label lblContraseña;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grBBuscar;
        private System.Windows.Forms.TextBox txtBuscarUsuario;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox gbxMenu;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.Label lblCotizaciones;
        private System.Windows.Forms.Label lblVentas;
        private System.Windows.Forms.Label lbllogo;
        private System.Windows.Forms.Label lblProductos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblUsuarios;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label txtBuscarE;
        private System.Windows.Forms.Button btnBuscarUsuario;
    }
}
#nullable disable
partial class FormVentas
{
    /// <summary>
    /// Variable del diseñador necesaria.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Limpiar los recursos que se estén usando.
    /// </summary>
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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
        this.pnlEncabezado = new System.Windows.Forms.Panel();
        this.lblTitulo = new System.Windows.Forms.Label();
        this.lblSubtitulo = new System.Windows.Forms.Label();
        this.pnlFranja = new System.Windows.Forms.Panel();
        this.tabVentas = new System.Windows.Forms.TabControl();
        this.tabNueva = new System.Windows.Forms.TabPage();
        this.tabHistorial = new System.Windows.Forms.TabPage();
        this.pnlSeleccion = new System.Windows.Forms.Panel();
        this.lblCliente = new System.Windows.Forms.Label();
        this.cmbCliente = new System.Windows.Forms.ComboBox();
        this.lblProducto = new System.Windows.Forms.Label();
        this.cmbProducto = new System.Windows.Forms.ComboBox();
        this.lblCantidad = new System.Windows.Forms.Label();
        this.nudCantidad = new System.Windows.Forms.NumericUpDown();
        this.btnAgregar = new System.Windows.Forms.Button();
        this.gridCarrito = new System.Windows.Forms.DataGridView();
        this.pnlPie = new System.Windows.Forms.Panel();
        this.lblTotal = new System.Windows.Forms.Label();
        this.btnQuitar = new System.Windows.Forms.Button();
        this.btnVaciar = new System.Windows.Forms.Button();
        this.btnRegistrar = new System.Windows.Forms.Button();
        this.pnlFiltro = new System.Windows.Forms.Panel();
        this.lblDesde = new System.Windows.Forms.Label();
        this.dtpDesde = new System.Windows.Forms.DateTimePicker();
        this.lblHasta = new System.Windows.Forms.Label();
        this.dtpHasta = new System.Windows.Forms.DateTimePicker();
        this.btnFiltrar = new System.Windows.Forms.Button();
        this.btnVerTodas = new System.Windows.Forms.Button();
        this.gridVentas = new System.Windows.Forms.DataGridView();
        this.gridDetalle = new System.Windows.Forms.DataGridView();
        ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridCarrito)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridVentas)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
        this.pnlEncabezado.SuspendLayout();
        this.pnlFranja.SuspendLayout();
        this.tabVentas.SuspendLayout();
        this.tabNueva.SuspendLayout();
        this.tabHistorial.SuspendLayout();
        this.pnlSeleccion.SuspendLayout();
        this.pnlPie.SuspendLayout();
        this.pnlFiltro.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlEncabezado
        // 
        this.pnlEncabezado.Controls.Add(this.lblTitulo);
        this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
        this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
        this.pnlEncabezado.Size = new System.Drawing.Size(1060, 72);
        this.pnlEncabezado.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlEncabezado.Name = "pnlEncabezado";
        this.pnlEncabezado.TabIndex = 0;
        // 
        // lblTitulo
        // 
        this.lblTitulo.AutoSize = true;
        this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(251, 243, 230);
        this.lblTitulo.Location = new System.Drawing.Point(22, 8);
        this.lblTitulo.Text = "Ventas";
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        // 
        // lblSubtitulo
        // 
        this.lblSubtitulo.AutoSize = true;
        this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(232, 205, 168);
        this.lblSubtitulo.Location = new System.Drawing.Point(25, 46);
        this.lblSubtitulo.Text = "Arme una venta y consulte el historial";
        this.lblSubtitulo.Name = "lblSubtitulo";
        this.lblSubtitulo.TabIndex = 1;
        // 
        // pnlFranja
        // 
        this.pnlFranja.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.pnlFranja.Location = new System.Drawing.Point(0, 72);
        this.pnlFranja.Size = new System.Drawing.Size(1060, 4);
        this.pnlFranja.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlFranja.Name = "pnlFranja";
        this.pnlFranja.TabIndex = 1;
        // 
        // tabVentas
        // 
        this.tabVentas.Controls.Add(this.tabNueva);
        this.tabVentas.Controls.Add(this.tabHistorial);
        this.tabVentas.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.tabVentas.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.tabVentas.Location = new System.Drawing.Point(24, 92);
        this.tabVentas.Size = new System.Drawing.Size(1012, 568);
        this.tabVentas.SelectedIndex = 0;
        this.tabVentas.Name = "tabVentas";
        this.tabVentas.TabIndex = 2;
        // 
        // tabNueva
        // 
        this.tabNueva.Controls.Add(this.pnlSeleccion);
        this.tabNueva.Controls.Add(this.gridCarrito);
        this.tabNueva.Controls.Add(this.pnlPie);
        this.tabNueva.BackColor = System.Drawing.Color.FromArgb(251, 243, 230);
        this.tabNueva.Location = new System.Drawing.Point(4, 30);
        this.tabNueva.Padding = new System.Windows.Forms.Padding(3);
        this.tabNueva.Size = new System.Drawing.Size(1004, 534);
        this.tabNueva.Text = "Nueva venta";
        this.tabNueva.Name = "tabNueva";
        this.tabNueva.TabIndex = 0;
        this.tabNueva.UseVisualStyleBackColor = false;
        // 
        // tabHistorial
        // 
        this.tabHistorial.Controls.Add(this.pnlFiltro);
        this.tabHistorial.Controls.Add(this.gridVentas);
        this.tabHistorial.Controls.Add(this.gridDetalle);
        this.tabHistorial.BackColor = System.Drawing.Color.FromArgb(251, 243, 230);
        this.tabHistorial.Location = new System.Drawing.Point(4, 30);
        this.tabHistorial.Padding = new System.Windows.Forms.Padding(3);
        this.tabHistorial.Size = new System.Drawing.Size(1004, 534);
        this.tabHistorial.Text = "Historial";
        this.tabHistorial.Name = "tabHistorial";
        this.tabHistorial.TabIndex = 1;
        this.tabHistorial.UseVisualStyleBackColor = false;
        // 
        // pnlSeleccion
        // 
        this.pnlSeleccion.Controls.Add(this.lblCliente);
        this.pnlSeleccion.Controls.Add(this.cmbCliente);
        this.pnlSeleccion.Controls.Add(this.lblProducto);
        this.pnlSeleccion.Controls.Add(this.cmbProducto);
        this.pnlSeleccion.Controls.Add(this.lblCantidad);
        this.pnlSeleccion.Controls.Add(this.nudCantidad);
        this.pnlSeleccion.Controls.Add(this.btnAgregar);
        this.pnlSeleccion.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.pnlSeleccion.Location = new System.Drawing.Point(10, 10);
        this.pnlSeleccion.Size = new System.Drawing.Size(984, 56);
        this.pnlSeleccion.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlSeleccion.Name = "pnlSeleccion";
        this.pnlSeleccion.TabIndex = 0;
        // 
        // lblCliente
        // 
        this.lblCliente.AutoSize = true;
        this.lblCliente.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblCliente.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblCliente.Location = new System.Drawing.Point(16, 19);
        this.lblCliente.Text = "Cliente:";
        this.lblCliente.Name = "lblCliente";
        this.lblCliente.TabIndex = 0;
        // 
        // cmbCliente
        // 
        this.cmbCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbCliente.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbCliente.FormattingEnabled = true;
        this.cmbCliente.Location = new System.Drawing.Point(76, 14);
        this.cmbCliente.Size = new System.Drawing.Size(220, 29);
        this.cmbCliente.DisplayMember = "Nombre";
        this.cmbCliente.ValueMember = "Id";
        this.cmbCliente.Name = "cmbCliente";
        this.cmbCliente.TabIndex = 1;
        // 
        // lblProducto
        // 
        this.lblProducto.AutoSize = true;
        this.lblProducto.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblProducto.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblProducto.Location = new System.Drawing.Point(316, 19);
        this.lblProducto.Text = "Producto:";
        this.lblProducto.Name = "lblProducto";
        this.lblProducto.TabIndex = 2;
        // 
        // cmbProducto
        // 
        this.cmbProducto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbProducto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbProducto.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbProducto.FormattingEnabled = true;
        this.cmbProducto.Location = new System.Drawing.Point(390, 14);
        this.cmbProducto.Size = new System.Drawing.Size(290, 29);
        this.cmbProducto.Name = "cmbProducto";
        this.cmbProducto.TabIndex = 3;
        this.cmbProducto.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.cmbProducto_Format);
        // 
        // lblCantidad
        // 
        this.lblCantidad.AutoSize = true;
        this.lblCantidad.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblCantidad.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblCantidad.Location = new System.Drawing.Point(700, 19);
        this.lblCantidad.Text = "Cantidad:";
        this.lblCantidad.Name = "lblCantidad";
        this.lblCantidad.TabIndex = 4;
        // 
        // nudCantidad
        // 
        this.nudCantidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.nudCantidad.DecimalPlaces = 0;
        this.nudCantidad.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudCantidad.Location = new System.Drawing.Point(774, 14);
        this.nudCantidad.Size = new System.Drawing.Size(70, 27);
        this.nudCantidad.Maximum = new decimal(new int[] {1000, 0, 0, 0});
        this.nudCantidad.Minimum = new decimal(new int[] {1, 0, 0, 0});
        this.nudCantidad.Value = new decimal(new int[] {1, 0, 0, 0});
        this.nudCantidad.Name = "nudCantidad";
        this.nudCantidad.TabIndex = 5;
        // 
        // btnAgregar
        // 
        this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.btnAgregar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAgregar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnAgregar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnAgregar.Location = new System.Drawing.Point(860, 12);
        this.btnAgregar.Size = new System.Drawing.Size(110, 32);
        this.btnAgregar.Text = "Agregar";
        this.btnAgregar.UseVisualStyleBackColor = false;
        this.btnAgregar.FlatAppearance.BorderSize = 0;
        this.btnAgregar.Name = "btnAgregar";
        this.btnAgregar.TabIndex = 6;
        this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
        // 
        // gridCarrito
        // 
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(251, 243, 230);
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(251, 243, 230);
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(250, 244, 234);
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F);
        dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(240, 200, 160);
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.gridCarrito.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
        this.gridCarrito.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        this.gridCarrito.DefaultCellStyle = dataGridViewCellStyle3;
        this.gridCarrito.AllowUserToAddRows = false;
        this.gridCarrito.AllowUserToDeleteRows = false;
        this.gridCarrito.AllowUserToResizeRows = false;
        this.gridCarrito.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.gridCarrito.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.gridCarrito.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.gridCarrito.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.gridCarrito.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridCarrito.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        this.gridCarrito.ColumnHeadersHeight = 36;
        this.gridCarrito.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.gridCarrito.EnableHeadersVisualStyles = false;
        this.gridCarrito.GridColor = System.Drawing.Color.FromArgb(231, 218, 198);
        this.gridCarrito.Location = new System.Drawing.Point(10, 78);
        this.gridCarrito.MultiSelect = false;
        this.gridCarrito.ReadOnly = true;
        this.gridCarrito.RowHeadersVisible = false;
        this.gridCarrito.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridCarrito.Size = new System.Drawing.Size(984, 376);
        this.gridCarrito.Name = "gridCarrito";
        this.gridCarrito.RowTemplate.Height = 30;
        this.gridCarrito.TabIndex = 1;
        // 
        // pnlPie
        // 
        this.pnlPie.Controls.Add(this.lblTotal);
        this.pnlPie.Controls.Add(this.btnQuitar);
        this.pnlPie.Controls.Add(this.btnVaciar);
        this.pnlPie.Controls.Add(this.btnRegistrar);
        this.pnlPie.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.pnlPie.Location = new System.Drawing.Point(10, 466);
        this.pnlPie.Size = new System.Drawing.Size(984, 56);
        this.pnlPie.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlPie.Name = "pnlPie";
        this.pnlPie.TabIndex = 2;
        // 
        // lblTotal
        // 
        this.lblTotal.AutoSize = true;
        this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblTotal.Location = new System.Drawing.Point(16, 12);
        this.lblTotal.Text = "Total: RD$ 0.00";
        this.lblTotal.Name = "lblTotal";
        this.lblTotal.TabIndex = 0;
        // 
        // btnQuitar
        // 
        this.btnQuitar.BackColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnQuitar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnQuitar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnQuitar.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnQuitar.Location = new System.Drawing.Point(500, 12);
        this.btnQuitar.Size = new System.Drawing.Size(170, 34);
        this.btnQuitar.Text = "Quitar seleccionado";
        this.btnQuitar.UseVisualStyleBackColor = false;
        this.btnQuitar.FlatAppearance.BorderSize = 0;
        this.btnQuitar.Name = "btnQuitar";
        this.btnQuitar.TabIndex = 1;
        this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
        // 
        // btnVaciar
        // 
        this.btnVaciar.BackColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnVaciar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnVaciar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnVaciar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnVaciar.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnVaciar.Location = new System.Drawing.Point(680, 12);
        this.btnVaciar.Size = new System.Drawing.Size(100, 34);
        this.btnVaciar.Text = "Vaciar";
        this.btnVaciar.UseVisualStyleBackColor = false;
        this.btnVaciar.FlatAppearance.BorderSize = 0;
        this.btnVaciar.Name = "btnVaciar";
        this.btnVaciar.TabIndex = 2;
        this.btnVaciar.Click += new System.EventHandler(this.btnVaciar_Click);
        // 
        // btnRegistrar
        // 
        this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.btnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRegistrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnRegistrar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnRegistrar.Location = new System.Drawing.Point(790, 12);
        this.btnRegistrar.Size = new System.Drawing.Size(180, 34);
        this.btnRegistrar.Text = "Registrar venta";
        this.btnRegistrar.UseVisualStyleBackColor = false;
        this.btnRegistrar.FlatAppearance.BorderSize = 0;
        this.btnRegistrar.Name = "btnRegistrar";
        this.btnRegistrar.TabIndex = 3;
        this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
        // 
        // pnlFiltro
        // 
        this.pnlFiltro.Controls.Add(this.lblDesde);
        this.pnlFiltro.Controls.Add(this.dtpDesde);
        this.pnlFiltro.Controls.Add(this.lblHasta);
        this.pnlFiltro.Controls.Add(this.dtpHasta);
        this.pnlFiltro.Controls.Add(this.btnFiltrar);
        this.pnlFiltro.Controls.Add(this.btnVerTodas);
        this.pnlFiltro.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.pnlFiltro.Location = new System.Drawing.Point(10, 10);
        this.pnlFiltro.Size = new System.Drawing.Size(984, 52);
        this.pnlFiltro.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlFiltro.Name = "pnlFiltro";
        this.pnlFiltro.TabIndex = 0;
        // 
        // lblDesde
        // 
        this.lblDesde.AutoSize = true;
        this.lblDesde.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblDesde.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblDesde.Location = new System.Drawing.Point(16, 17);
        this.lblDesde.Text = "Desde:";
        this.lblDesde.Name = "lblDesde";
        this.lblDesde.TabIndex = 0;
        // 
        // dtpDesde
        // 
        this.dtpDesde.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpDesde.Location = new System.Drawing.Point(72, 13);
        this.dtpDesde.Size = new System.Drawing.Size(130, 27);
        this.dtpDesde.Name = "dtpDesde";
        this.dtpDesde.TabIndex = 1;
        // 
        // lblHasta
        // 
        this.lblHasta.AutoSize = true;
        this.lblHasta.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblHasta.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblHasta.Location = new System.Drawing.Point(222, 17);
        this.lblHasta.Text = "Hasta:";
        this.lblHasta.Name = "lblHasta";
        this.lblHasta.TabIndex = 2;
        // 
        // dtpHasta
        // 
        this.dtpHasta.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpHasta.Location = new System.Drawing.Point(274, 13);
        this.dtpHasta.Size = new System.Drawing.Size(130, 27);
        this.dtpHasta.Name = "dtpHasta";
        this.dtpHasta.TabIndex = 3;
        // 
        // btnFiltrar
        // 
        this.btnFiltrar.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.btnFiltrar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnFiltrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnFiltrar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnFiltrar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnFiltrar.Location = new System.Drawing.Point(424, 10);
        this.btnFiltrar.Size = new System.Drawing.Size(100, 32);
        this.btnFiltrar.Text = "Filtrar";
        this.btnFiltrar.UseVisualStyleBackColor = false;
        this.btnFiltrar.FlatAppearance.BorderSize = 0;
        this.btnFiltrar.Name = "btnFiltrar";
        this.btnFiltrar.TabIndex = 4;
        this.btnFiltrar.Click += new System.EventHandler(this.btnFiltrar_Click);
        // 
        // btnVerTodas
        // 
        this.btnVerTodas.BackColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnVerTodas.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnVerTodas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnVerTodas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnVerTodas.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnVerTodas.Location = new System.Drawing.Point(534, 10);
        this.btnVerTodas.Size = new System.Drawing.Size(110, 32);
        this.btnVerTodas.Text = "Ver todas";
        this.btnVerTodas.UseVisualStyleBackColor = false;
        this.btnVerTodas.FlatAppearance.BorderSize = 0;
        this.btnVerTodas.Name = "btnVerTodas";
        this.btnVerTodas.TabIndex = 5;
        this.btnVerTodas.Click += new System.EventHandler(this.btnVerTodas_Click);
        // 
        // gridVentas
        // 
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(251, 243, 230);
        dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(251, 243, 230);
        dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(250, 244, 234);
        dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10F);
        dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(240, 200, 160);
        dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.gridVentas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
        this.gridVentas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        this.gridVentas.DefaultCellStyle = dataGridViewCellStyle6;
        this.gridVentas.AllowUserToAddRows = false;
        this.gridVentas.AllowUserToDeleteRows = false;
        this.gridVentas.AllowUserToResizeRows = false;
        this.gridVentas.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.gridVentas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.gridVentas.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.gridVentas.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.gridVentas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridVentas.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        this.gridVentas.ColumnHeadersHeight = 36;
        this.gridVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.gridVentas.EnableHeadersVisualStyles = false;
        this.gridVentas.GridColor = System.Drawing.Color.FromArgb(231, 218, 198);
        this.gridVentas.Location = new System.Drawing.Point(10, 74);
        this.gridVentas.MultiSelect = false;
        this.gridVentas.ReadOnly = true;
        this.gridVentas.RowHeadersVisible = false;
        this.gridVentas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridVentas.Size = new System.Drawing.Size(984, 200);
        this.gridVentas.Name = "gridVentas";
        this.gridVentas.RowTemplate.Height = 30;
        this.gridVentas.TabIndex = 1;
        this.gridVentas.SelectionChanged += new System.EventHandler(this.gridVentas_SelectionChanged);
        // 
        // gridDetalle
        // 
        dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(251, 243, 230);
        dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(251, 243, 230);
        dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(250, 244, 234);
        dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 10F);
        dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(240, 200, 160);
        dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.gridDetalle.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
        this.gridDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
        this.gridDetalle.DefaultCellStyle = dataGridViewCellStyle9;
        this.gridDetalle.AllowUserToAddRows = false;
        this.gridDetalle.AllowUserToDeleteRows = false;
        this.gridDetalle.AllowUserToResizeRows = false;
        this.gridDetalle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.gridDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.gridDetalle.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.gridDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.gridDetalle.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridDetalle.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        this.gridDetalle.ColumnHeadersHeight = 36;
        this.gridDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.gridDetalle.EnableHeadersVisualStyles = false;
        this.gridDetalle.GridColor = System.Drawing.Color.FromArgb(231, 218, 198);
        this.gridDetalle.Location = new System.Drawing.Point(10, 288);
        this.gridDetalle.MultiSelect = false;
        this.gridDetalle.ReadOnly = true;
        this.gridDetalle.RowHeadersVisible = false;
        this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridDetalle.Size = new System.Drawing.Size(984, 236);
        this.gridDetalle.Name = "gridDetalle";
        this.gridDetalle.RowTemplate.Height = 30;
        this.gridDetalle.TabIndex = 2;
        // 
        // FormVentas
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(251, 243, 230);
        this.ClientSize = new System.Drawing.Size(1060, 680);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Ventas";
        this.MinimumSize = new System.Drawing.Size(1000, 600);
        this.Controls.Add(this.pnlEncabezado);
        this.Controls.Add(this.pnlFranja);
        this.Controls.Add(this.tabVentas);
        this.Name = "FormVentas";
        this.Load += new System.EventHandler(this.FormVentas_Load);
        ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridCarrito)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridVentas)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
        this.pnlEncabezado.ResumeLayout(false);
        this.pnlFranja.ResumeLayout(false);
        this.tabVentas.ResumeLayout(false);
        this.tabNueva.ResumeLayout(false);
        this.tabHistorial.ResumeLayout(false);
        this.pnlSeleccion.ResumeLayout(false);
        this.pnlPie.ResumeLayout(false);
        this.pnlFiltro.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Panel pnlEncabezado;
    private System.Windows.Forms.Label lblTitulo;
    private System.Windows.Forms.Label lblSubtitulo;
    private System.Windows.Forms.Panel pnlFranja;
    private System.Windows.Forms.TabControl tabVentas;
    private System.Windows.Forms.TabPage tabNueva;
    private System.Windows.Forms.TabPage tabHistorial;
    private System.Windows.Forms.Panel pnlSeleccion;
    private System.Windows.Forms.Label lblCliente;
    private System.Windows.Forms.ComboBox cmbCliente;
    private System.Windows.Forms.Label lblProducto;
    private System.Windows.Forms.ComboBox cmbProducto;
    private System.Windows.Forms.Label lblCantidad;
    private System.Windows.Forms.NumericUpDown nudCantidad;
    private System.Windows.Forms.Button btnAgregar;
    private System.Windows.Forms.DataGridView gridCarrito;
    private System.Windows.Forms.Panel pnlPie;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.Button btnQuitar;
    private System.Windows.Forms.Button btnVaciar;
    private System.Windows.Forms.Button btnRegistrar;
    private System.Windows.Forms.Panel pnlFiltro;
    private System.Windows.Forms.Label lblDesde;
    private System.Windows.Forms.DateTimePicker dtpDesde;
    private System.Windows.Forms.Label lblHasta;
    private System.Windows.Forms.DateTimePicker dtpHasta;
    private System.Windows.Forms.Button btnFiltrar;
    private System.Windows.Forms.Button btnVerTodas;
    private System.Windows.Forms.DataGridView gridVentas;
    private System.Windows.Forms.DataGridView gridDetalle;
}

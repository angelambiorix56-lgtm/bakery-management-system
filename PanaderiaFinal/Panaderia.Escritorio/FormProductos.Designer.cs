#nullable disable
partial class FormProductos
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
        this.pnlEncabezado = new System.Windows.Forms.Panel();
        this.lblTitulo = new System.Windows.Forms.Label();
        this.lblSubtitulo = new System.Windows.Forms.Label();
        this.pnlFranja = new System.Windows.Forms.Panel();
        this.pnlBusqueda = new System.Windows.Forms.Panel();
        this.lblBuscarPor = new System.Windows.Forms.Label();
        this.cmbCriterio = new System.Windows.Forms.ComboBox();
        this.txtBuscarNombre = new System.Windows.Forms.TextBox();
        this.cmbBuscarCategoria = new System.Windows.Forms.ComboBox();
        this.cmbBuscarTipo = new System.Windows.Forms.ComboBox();
        this.lblMinimo = new System.Windows.Forms.Label();
        this.nudMinimo = new System.Windows.Forms.NumericUpDown();
        this.lblMaximo = new System.Windows.Forms.Label();
        this.nudMaximo = new System.Windows.Forms.NumericUpDown();
        this.btnBuscar = new System.Windows.Forms.Button();
        this.grid = new System.Windows.Forms.DataGridView();
        this.pnlEdicion = new System.Windows.Forms.Panel();
        this.lblTipo = new System.Windows.Forms.Label();
        this.cmbTipo = new System.Windows.Forms.ComboBox();
        this.lblNombre = new System.Windows.Forms.Label();
        this.txtNombre = new System.Windows.Forms.TextBox();
        this.lblCategoria = new System.Windows.Forms.Label();
        this.cmbCategoria = new System.Windows.Forms.ComboBox();
        this.lblPrecio = new System.Windows.Forms.Label();
        this.nudPrecio = new System.Windows.Forms.NumericUpDown();
        this.lblStock = new System.Windows.Forms.Label();
        this.nudStock = new System.Windows.Forms.NumericUpDown();
        this.lblMedida = new System.Windows.Forms.Label();
        this.nudMedida = new System.Windows.Forms.NumericUpDown();
        this.lblUnidad = new System.Windows.Forms.Label();
        this.btnGuardar = new System.Windows.Forms.Button();
        this.btnNuevo = new System.Windows.Forms.Button();
        this.btnEliminar = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMaximo)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudStock)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMedida)).BeginInit();
        this.pnlEncabezado.SuspendLayout();
        this.pnlFranja.SuspendLayout();
        this.pnlBusqueda.SuspendLayout();
        this.pnlEdicion.SuspendLayout();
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
        this.lblTitulo.Text = "Productos";
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        // 
        // lblSubtitulo
        // 
        this.lblSubtitulo.AutoSize = true;
        this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(232, 205, 168);
        this.lblSubtitulo.Location = new System.Drawing.Point(25, 46);
        this.lblSubtitulo.Text = "Pan, bizcochos y bebidas: precios, stock y medidas";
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
        // pnlBusqueda
        // 
        this.pnlBusqueda.Controls.Add(this.lblBuscarPor);
        this.pnlBusqueda.Controls.Add(this.cmbCriterio);
        this.pnlBusqueda.Controls.Add(this.txtBuscarNombre);
        this.pnlBusqueda.Controls.Add(this.cmbBuscarCategoria);
        this.pnlBusqueda.Controls.Add(this.cmbBuscarTipo);
        this.pnlBusqueda.Controls.Add(this.lblMinimo);
        this.pnlBusqueda.Controls.Add(this.nudMinimo);
        this.pnlBusqueda.Controls.Add(this.lblMaximo);
        this.pnlBusqueda.Controls.Add(this.nudMaximo);
        this.pnlBusqueda.Controls.Add(this.btnBuscar);
        this.pnlBusqueda.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.pnlBusqueda.Location = new System.Drawing.Point(24, 92);
        this.pnlBusqueda.Size = new System.Drawing.Size(1012, 56);
        this.pnlBusqueda.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlBusqueda.Name = "pnlBusqueda";
        this.pnlBusqueda.TabIndex = 2;
        // 
        // lblBuscarPor
        // 
        this.lblBuscarPor.AutoSize = true;
        this.lblBuscarPor.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblBuscarPor.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblBuscarPor.Location = new System.Drawing.Point(16, 18);
        this.lblBuscarPor.Text = "Buscar por:";
        this.lblBuscarPor.Name = "lblBuscarPor";
        this.lblBuscarPor.TabIndex = 0;
        // 
        // cmbCriterio
        // 
        this.cmbCriterio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCriterio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbCriterio.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbCriterio.FormattingEnabled = true;
        this.cmbCriterio.Location = new System.Drawing.Point(100, 14);
        this.cmbCriterio.Size = new System.Drawing.Size(150, 29);
        this.cmbCriterio.Items.AddRange(new object[] {
        "Todos",
        "Nombre",
        "Categoría",
        "Tipo",
        "Rango de precio"});
        this.cmbCriterio.Name = "cmbCriterio";
        this.cmbCriterio.TabIndex = 1;
        this.cmbCriterio.SelectedIndexChanged += new System.EventHandler(this.cmbCriterio_SelectedIndexChanged);
        // 
        // txtBuscarNombre
        // 
        this.txtBuscarNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtBuscarNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtBuscarNombre.Location = new System.Drawing.Point(266, 14);
        this.txtBuscarNombre.Size = new System.Drawing.Size(220, 27);
        this.txtBuscarNombre.Name = "txtBuscarNombre";
        this.txtBuscarNombre.TabIndex = 2;
        // 
        // cmbBuscarCategoria
        // 
        this.cmbBuscarCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbBuscarCategoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbBuscarCategoria.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbBuscarCategoria.FormattingEnabled = true;
        this.cmbBuscarCategoria.Location = new System.Drawing.Point(266, 14);
        this.cmbBuscarCategoria.Size = new System.Drawing.Size(220, 29);
        this.cmbBuscarCategoria.DisplayMember = "Nombre";
        this.cmbBuscarCategoria.ValueMember = "Id";
        this.cmbBuscarCategoria.Name = "cmbBuscarCategoria";
        this.cmbBuscarCategoria.TabIndex = 3;
        // 
        // cmbBuscarTipo
        // 
        this.cmbBuscarTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbBuscarTipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbBuscarTipo.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbBuscarTipo.FormattingEnabled = true;
        this.cmbBuscarTipo.Location = new System.Drawing.Point(266, 14);
        this.cmbBuscarTipo.Size = new System.Drawing.Size(160, 29);
        this.cmbBuscarTipo.DisplayMember = "Nombre";
        this.cmbBuscarTipo.ValueMember = "Nombre";
        this.cmbBuscarTipo.Name = "cmbBuscarTipo";
        this.cmbBuscarTipo.TabIndex = 4;
        // 
        // lblMinimo
        // 
        this.lblMinimo.AutoSize = true;
        this.lblMinimo.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblMinimo.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblMinimo.Location = new System.Drawing.Point(266, 18);
        this.lblMinimo.Text = "Mínimo:";
        this.lblMinimo.Name = "lblMinimo";
        this.lblMinimo.TabIndex = 5;
        // 
        // nudMinimo
        // 
        this.nudMinimo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.nudMinimo.DecimalPlaces = 2;
        this.nudMinimo.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudMinimo.Location = new System.Drawing.Point(330, 14);
        this.nudMinimo.Size = new System.Drawing.Size(110, 27);
        this.nudMinimo.Maximum = new decimal(new int[] {99999999, 0, 0, 0});
        this.nudMinimo.Name = "nudMinimo";
        this.nudMinimo.TabIndex = 6;
        // 
        // lblMaximo
        // 
        this.lblMaximo.AutoSize = true;
        this.lblMaximo.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblMaximo.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblMaximo.Location = new System.Drawing.Point(456, 18);
        this.lblMaximo.Text = "Máximo:";
        this.lblMaximo.Name = "lblMaximo";
        this.lblMaximo.TabIndex = 7;
        // 
        // nudMaximo
        // 
        this.nudMaximo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.nudMaximo.DecimalPlaces = 2;
        this.nudMaximo.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudMaximo.Location = new System.Drawing.Point(520, 14);
        this.nudMaximo.Size = new System.Drawing.Size(110, 27);
        this.nudMaximo.Maximum = new decimal(new int[] {99999999, 0, 0, 0});
        this.nudMaximo.Value = new decimal(new int[] {1000, 0, 0, 0});
        this.nudMaximo.Name = "nudMaximo";
        this.nudMaximo.TabIndex = 8;
        // 
        // btnBuscar
        // 
        this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnBuscar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnBuscar.Location = new System.Drawing.Point(654, 12);
        this.btnBuscar.Size = new System.Drawing.Size(110, 32);
        this.btnBuscar.Text = "Buscar";
        this.btnBuscar.UseVisualStyleBackColor = false;
        this.btnBuscar.FlatAppearance.BorderSize = 0;
        this.btnBuscar.Name = "btnBuscar";
        this.btnBuscar.TabIndex = 9;
        this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
        // 
        // grid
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
        this.grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
        this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        this.grid.DefaultCellStyle = dataGridViewCellStyle3;
        this.grid.AllowUserToAddRows = false;
        this.grid.AllowUserToDeleteRows = false;
        this.grid.AllowUserToResizeRows = false;
        this.grid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.grid.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        this.grid.ColumnHeadersHeight = 36;
        this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.grid.EnableHeadersVisualStyles = false;
        this.grid.GridColor = System.Drawing.Color.FromArgb(231, 218, 198);
        this.grid.Location = new System.Drawing.Point(24, 160);
        this.grid.MultiSelect = false;
        this.grid.ReadOnly = true;
        this.grid.RowHeadersVisible = false;
        this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.grid.Size = new System.Drawing.Size(1012, 296);
        this.grid.Name = "grid";
        this.grid.RowTemplate.Height = 30;
        this.grid.TabIndex = 3;
        this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
        // 
        // pnlEdicion
        // 
        this.pnlEdicion.Controls.Add(this.lblTipo);
        this.pnlEdicion.Controls.Add(this.cmbTipo);
        this.pnlEdicion.Controls.Add(this.lblNombre);
        this.pnlEdicion.Controls.Add(this.txtNombre);
        this.pnlEdicion.Controls.Add(this.lblCategoria);
        this.pnlEdicion.Controls.Add(this.cmbCategoria);
        this.pnlEdicion.Controls.Add(this.lblPrecio);
        this.pnlEdicion.Controls.Add(this.nudPrecio);
        this.pnlEdicion.Controls.Add(this.lblStock);
        this.pnlEdicion.Controls.Add(this.nudStock);
        this.pnlEdicion.Controls.Add(this.lblMedida);
        this.pnlEdicion.Controls.Add(this.nudMedida);
        this.pnlEdicion.Controls.Add(this.lblUnidad);
        this.pnlEdicion.Controls.Add(this.btnGuardar);
        this.pnlEdicion.Controls.Add(this.btnNuevo);
        this.pnlEdicion.Controls.Add(this.btnEliminar);
        this.pnlEdicion.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.pnlEdicion.Location = new System.Drawing.Point(24, 472);
        this.pnlEdicion.Size = new System.Drawing.Size(1012, 192);
        this.pnlEdicion.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlEdicion.Name = "pnlEdicion";
        this.pnlEdicion.TabIndex = 4;
        // 
        // lblTipo
        // 
        this.lblTipo.AutoSize = true;
        this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblTipo.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblTipo.Location = new System.Drawing.Point(16, 21);
        this.lblTipo.Text = "Tipo:";
        this.lblTipo.Name = "lblTipo";
        this.lblTipo.TabIndex = 0;
        // 
        // cmbTipo
        // 
        this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTipo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbTipo.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbTipo.FormattingEnabled = true;
        this.cmbTipo.Location = new System.Drawing.Point(62, 16);
        this.cmbTipo.Size = new System.Drawing.Size(130, 29);
        this.cmbTipo.DisplayMember = "Nombre";
        this.cmbTipo.ValueMember = "Nombre";
        this.cmbTipo.Name = "cmbTipo";
        this.cmbTipo.TabIndex = 1;
        this.cmbTipo.SelectedIndexChanged += new System.EventHandler(this.cmbTipo_SelectedIndexChanged);
        // 
        // lblNombre
        // 
        this.lblNombre.AutoSize = true;
        this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblNombre.Location = new System.Drawing.Point(212, 21);
        this.lblNombre.Text = "Nombre:";
        this.lblNombre.Name = "lblNombre";
        this.lblNombre.TabIndex = 2;
        // 
        // txtNombre
        // 
        this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtNombre.Location = new System.Drawing.Point(276, 16);
        this.txtNombre.Size = new System.Drawing.Size(240, 27);
        this.txtNombre.Name = "txtNombre";
        this.txtNombre.TabIndex = 3;
        // 
        // lblCategoria
        // 
        this.lblCategoria.AutoSize = true;
        this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblCategoria.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblCategoria.Location = new System.Drawing.Point(536, 21);
        this.lblCategoria.Text = "Categoría:";
        this.lblCategoria.Name = "lblCategoria";
        this.lblCategoria.TabIndex = 4;
        // 
        // cmbCategoria
        // 
        this.cmbCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCategoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbCategoria.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cmbCategoria.FormattingEnabled = true;
        this.cmbCategoria.Location = new System.Drawing.Point(612, 16);
        this.cmbCategoria.Size = new System.Drawing.Size(180, 29);
        this.cmbCategoria.DisplayMember = "Nombre";
        this.cmbCategoria.ValueMember = "Id";
        this.cmbCategoria.Name = "cmbCategoria";
        this.cmbCategoria.TabIndex = 5;
        // 
        // lblPrecio
        // 
        this.lblPrecio.AutoSize = true;
        this.lblPrecio.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblPrecio.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblPrecio.Location = new System.Drawing.Point(16, 69);
        this.lblPrecio.Text = "Precio (RD$):";
        this.lblPrecio.Name = "lblPrecio";
        this.lblPrecio.TabIndex = 6;
        // 
        // nudPrecio
        // 
        this.nudPrecio.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.nudPrecio.DecimalPlaces = 2;
        this.nudPrecio.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudPrecio.Location = new System.Drawing.Point(112, 64);
        this.nudPrecio.Size = new System.Drawing.Size(110, 27);
        this.nudPrecio.Maximum = new decimal(new int[] {99999999, 0, 0, 0});
        this.nudPrecio.Minimum = new decimal(new int[] {1, 0, 0, 131072});
        this.nudPrecio.Value = new decimal(new int[] {1, 0, 0, 131072});
        this.nudPrecio.Name = "nudPrecio";
        this.nudPrecio.TabIndex = 7;
        // 
        // lblStock
        // 
        this.lblStock.AutoSize = true;
        this.lblStock.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblStock.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblStock.Location = new System.Drawing.Point(242, 69);
        this.lblStock.Text = "Stock:";
        this.lblStock.Name = "lblStock";
        this.lblStock.TabIndex = 8;
        // 
        // nudStock
        // 
        this.nudStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.nudStock.DecimalPlaces = 0;
        this.nudStock.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudStock.Location = new System.Drawing.Point(292, 64);
        this.nudStock.Size = new System.Drawing.Size(90, 27);
        this.nudStock.Maximum = new decimal(new int[] {1000000, 0, 0, 0});
        this.nudStock.Name = "nudStock";
        this.nudStock.TabIndex = 9;
        // 
        // lblMedida
        // 
        this.lblMedida.AutoSize = true;
        this.lblMedida.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblMedida.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblMedida.Location = new System.Drawing.Point(402, 69);
        this.lblMedida.Text = "Medida:";
        this.lblMedida.Name = "lblMedida";
        this.lblMedida.TabIndex = 10;
        // 
        // nudMedida
        // 
        this.nudMedida.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.nudMedida.DecimalPlaces = 2;
        this.nudMedida.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudMedida.Location = new System.Drawing.Point(462, 64);
        this.nudMedida.Size = new System.Drawing.Size(100, 27);
        this.nudMedida.Maximum = new decimal(new int[] {99999999, 0, 0, 0});
        this.nudMedida.Minimum = new decimal(new int[] {1, 0, 0, 131072});
        this.nudMedida.Value = new decimal(new int[] {1, 0, 0, 131072});
        this.nudMedida.Name = "nudMedida";
        this.nudMedida.TabIndex = 11;
        // 
        // lblUnidad
        // 
        this.lblUnidad.AutoSize = true;
        this.lblUnidad.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblUnidad.ForeColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.lblUnidad.Location = new System.Drawing.Point(574, 69);
        this.lblUnidad.Text = "";
        this.lblUnidad.Name = "lblUnidad";
        this.lblUnidad.TabIndex = 12;
        // 
        // btnGuardar
        // 
        this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnGuardar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnGuardar.Location = new System.Drawing.Point(16, 126);
        this.btnGuardar.Size = new System.Drawing.Size(120, 34);
        this.btnGuardar.Text = "Guardar";
        this.btnGuardar.UseVisualStyleBackColor = false;
        this.btnGuardar.FlatAppearance.BorderSize = 0;
        this.btnGuardar.Name = "btnGuardar";
        this.btnGuardar.TabIndex = 13;
        this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
        // 
        // btnNuevo
        // 
        this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnNuevo.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnNuevo.Location = new System.Drawing.Point(146, 126);
        this.btnNuevo.Size = new System.Drawing.Size(120, 34);
        this.btnNuevo.Text = "Nuevo";
        this.btnNuevo.UseVisualStyleBackColor = false;
        this.btnNuevo.FlatAppearance.BorderSize = 0;
        this.btnNuevo.Name = "btnNuevo";
        this.btnNuevo.TabIndex = 14;
        this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
        // 
        // btnEliminar
        // 
        this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(166, 61, 47);
        this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnEliminar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnEliminar.Location = new System.Drawing.Point(276, 126);
        this.btnEliminar.Size = new System.Drawing.Size(120, 34);
        this.btnEliminar.Text = "Eliminar";
        this.btnEliminar.UseVisualStyleBackColor = false;
        this.btnEliminar.FlatAppearance.BorderSize = 0;
        this.btnEliminar.Name = "btnEliminar";
        this.btnEliminar.TabIndex = 15;
        this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
        // 
        // FormProductos
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(251, 243, 230);
        this.ClientSize = new System.Drawing.Size(1060, 680);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Productos";
        this.MinimumSize = new System.Drawing.Size(1000, 640);
        this.Controls.Add(this.pnlEncabezado);
        this.Controls.Add(this.pnlFranja);
        this.Controls.Add(this.pnlBusqueda);
        this.Controls.Add(this.grid);
        this.Controls.Add(this.pnlEdicion);
        this.Name = "FormProductos";
        this.Load += new System.EventHandler(this.FormProductos_Load);
        ((System.ComponentModel.ISupportInitialize)(this.nudMinimo)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMaximo)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudPrecio)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudStock)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudMedida)).EndInit();
        this.pnlEncabezado.ResumeLayout(false);
        this.pnlFranja.ResumeLayout(false);
        this.pnlBusqueda.ResumeLayout(false);
        this.pnlEdicion.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Panel pnlEncabezado;
    private System.Windows.Forms.Label lblTitulo;
    private System.Windows.Forms.Label lblSubtitulo;
    private System.Windows.Forms.Panel pnlFranja;
    private System.Windows.Forms.Panel pnlBusqueda;
    private System.Windows.Forms.Label lblBuscarPor;
    private System.Windows.Forms.ComboBox cmbCriterio;
    private System.Windows.Forms.TextBox txtBuscarNombre;
    private System.Windows.Forms.ComboBox cmbBuscarCategoria;
    private System.Windows.Forms.ComboBox cmbBuscarTipo;
    private System.Windows.Forms.Label lblMinimo;
    private System.Windows.Forms.NumericUpDown nudMinimo;
    private System.Windows.Forms.Label lblMaximo;
    private System.Windows.Forms.NumericUpDown nudMaximo;
    private System.Windows.Forms.Button btnBuscar;
    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.Panel pnlEdicion;
    private System.Windows.Forms.Label lblTipo;
    private System.Windows.Forms.ComboBox cmbTipo;
    private System.Windows.Forms.Label lblNombre;
    private System.Windows.Forms.TextBox txtNombre;
    private System.Windows.Forms.Label lblCategoria;
    private System.Windows.Forms.ComboBox cmbCategoria;
    private System.Windows.Forms.Label lblPrecio;
    private System.Windows.Forms.NumericUpDown nudPrecio;
    private System.Windows.Forms.Label lblStock;
    private System.Windows.Forms.NumericUpDown nudStock;
    private System.Windows.Forms.Label lblMedida;
    private System.Windows.Forms.NumericUpDown nudMedida;
    private System.Windows.Forms.Label lblUnidad;
    private System.Windows.Forms.Button btnGuardar;
    private System.Windows.Forms.Button btnNuevo;
    private System.Windows.Forms.Button btnEliminar;
}

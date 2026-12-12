#nullable disable
partial class FormClientes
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
        this.lblBuscar = new System.Windows.Forms.Label();
        this.txtBuscar = new System.Windows.Forms.TextBox();
        this.btnBuscar = new System.Windows.Forms.Button();
        this.btnVerTodos = new System.Windows.Forms.Button();
        this.grid = new System.Windows.Forms.DataGridView();
        this.pnlEdicion = new System.Windows.Forms.Panel();
        this.lblNombre = new System.Windows.Forms.Label();
        this.txtNombre = new System.Windows.Forms.TextBox();
        this.lblTelefono = new System.Windows.Forms.Label();
        this.txtTelefono = new System.Windows.Forms.TextBox();
        this.lblCorreo = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.btnGuardar = new System.Windows.Forms.Button();
        this.btnNuevo = new System.Windows.Forms.Button();
        this.btnEliminar = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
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
        this.pnlEncabezado.Size = new System.Drawing.Size(860, 72);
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
        this.lblTitulo.Text = "Clientes";
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        // 
        // lblSubtitulo
        // 
        this.lblSubtitulo.AutoSize = true;
        this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(232, 205, 168);
        this.lblSubtitulo.Location = new System.Drawing.Point(25, 46);
        this.lblSubtitulo.Text = "Busque, agregue y modifique los datos de sus clientes";
        this.lblSubtitulo.Name = "lblSubtitulo";
        this.lblSubtitulo.TabIndex = 1;
        // 
        // pnlFranja
        // 
        this.pnlFranja.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.pnlFranja.Location = new System.Drawing.Point(0, 72);
        this.pnlFranja.Size = new System.Drawing.Size(860, 4);
        this.pnlFranja.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlFranja.Name = "pnlFranja";
        this.pnlFranja.TabIndex = 1;
        // 
        // pnlBusqueda
        // 
        this.pnlBusqueda.Controls.Add(this.lblBuscar);
        this.pnlBusqueda.Controls.Add(this.txtBuscar);
        this.pnlBusqueda.Controls.Add(this.btnBuscar);
        this.pnlBusqueda.Controls.Add(this.btnVerTodos);
        this.pnlBusqueda.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.pnlBusqueda.Location = new System.Drawing.Point(24, 92);
        this.pnlBusqueda.Size = new System.Drawing.Size(812, 52);
        this.pnlBusqueda.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlBusqueda.Name = "pnlBusqueda";
        this.pnlBusqueda.TabIndex = 2;
        // 
        // lblBuscar
        // 
        this.lblBuscar.AutoSize = true;
        this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblBuscar.Location = new System.Drawing.Point(16, 17);
        this.lblBuscar.Text = "Buscar (nombre o teléfono):";
        this.lblBuscar.Name = "lblBuscar";
        this.lblBuscar.TabIndex = 0;
        // 
        // txtBuscar
        // 
        this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtBuscar.Location = new System.Drawing.Point(208, 13);
        this.txtBuscar.Size = new System.Drawing.Size(250, 27);
        this.txtBuscar.Name = "txtBuscar";
        this.txtBuscar.TabIndex = 1;
        // 
        // btnBuscar
        // 
        this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnBuscar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnBuscar.Location = new System.Drawing.Point(474, 10);
        this.btnBuscar.Size = new System.Drawing.Size(110, 32);
        this.btnBuscar.Text = "Buscar";
        this.btnBuscar.UseVisualStyleBackColor = false;
        this.btnBuscar.FlatAppearance.BorderSize = 0;
        this.btnBuscar.Name = "btnBuscar";
        this.btnBuscar.TabIndex = 2;
        this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
        // 
        // btnVerTodos
        // 
        this.btnVerTodos.BackColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnVerTodos.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnVerTodos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnVerTodos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnVerTodos.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnVerTodos.Location = new System.Drawing.Point(594, 10);
        this.btnVerTodos.Size = new System.Drawing.Size(110, 32);
        this.btnVerTodos.Text = "Ver todos";
        this.btnVerTodos.UseVisualStyleBackColor = false;
        this.btnVerTodos.FlatAppearance.BorderSize = 0;
        this.btnVerTodos.Name = "btnVerTodos";
        this.btnVerTodos.TabIndex = 3;
        this.btnVerTodos.Click += new System.EventHandler(this.btnVerTodos_Click);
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
        this.grid.Location = new System.Drawing.Point(24, 156);
        this.grid.MultiSelect = false;
        this.grid.ReadOnly = true;
        this.grid.RowHeadersVisible = false;
        this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.grid.Size = new System.Drawing.Size(812, 280);
        this.grid.Name = "grid";
        this.grid.RowTemplate.Height = 30;
        this.grid.TabIndex = 3;
        this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
        // 
        // pnlEdicion
        // 
        this.pnlEdicion.Controls.Add(this.lblNombre);
        this.pnlEdicion.Controls.Add(this.txtNombre);
        this.pnlEdicion.Controls.Add(this.lblTelefono);
        this.pnlEdicion.Controls.Add(this.txtTelefono);
        this.pnlEdicion.Controls.Add(this.lblCorreo);
        this.pnlEdicion.Controls.Add(this.txtEmail);
        this.pnlEdicion.Controls.Add(this.btnGuardar);
        this.pnlEdicion.Controls.Add(this.btnNuevo);
        this.pnlEdicion.Controls.Add(this.btnEliminar);
        this.pnlEdicion.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.pnlEdicion.Location = new System.Drawing.Point(24, 452);
        this.pnlEdicion.Size = new System.Drawing.Size(812, 132);
        this.pnlEdicion.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlEdicion.Name = "pnlEdicion";
        this.pnlEdicion.TabIndex = 4;
        // 
        // lblNombre
        // 
        this.lblNombre.AutoSize = true;
        this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblNombre.Location = new System.Drawing.Point(16, 19);
        this.lblNombre.Text = "Nombre:";
        this.lblNombre.Name = "lblNombre";
        this.lblNombre.TabIndex = 0;
        // 
        // txtNombre
        // 
        this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtNombre.Location = new System.Drawing.Point(80, 14);
        this.txtNombre.Size = new System.Drawing.Size(200, 27);
        this.txtNombre.Name = "txtNombre";
        this.txtNombre.TabIndex = 1;
        // 
        // lblTelefono
        // 
        this.lblTelefono.AutoSize = true;
        this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblTelefono.Location = new System.Drawing.Point(300, 19);
        this.lblTelefono.Text = "Teléfono:";
        this.lblTelefono.Name = "lblTelefono";
        this.lblTelefono.TabIndex = 2;
        // 
        // txtTelefono
        // 
        this.txtTelefono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtTelefono.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtTelefono.Location = new System.Drawing.Point(372, 14);
        this.txtTelefono.Size = new System.Drawing.Size(130, 27);
        this.txtTelefono.Name = "txtTelefono";
        this.txtTelefono.TabIndex = 3;
        // 
        // lblCorreo
        // 
        this.lblCorreo.AutoSize = true;
        this.lblCorreo.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblCorreo.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblCorreo.Location = new System.Drawing.Point(522, 19);
        this.lblCorreo.Text = "Correo:";
        this.lblCorreo.Name = "lblCorreo";
        this.lblCorreo.TabIndex = 4;
        // 
        // txtEmail
        // 
        this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtEmail.Location = new System.Drawing.Point(580, 14);
        this.txtEmail.Size = new System.Drawing.Size(216, 27);
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.TabIndex = 5;
        // 
        // btnGuardar
        // 
        this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnGuardar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnGuardar.Location = new System.Drawing.Point(16, 76);
        this.btnGuardar.Size = new System.Drawing.Size(120, 34);
        this.btnGuardar.Text = "Guardar";
        this.btnGuardar.UseVisualStyleBackColor = false;
        this.btnGuardar.FlatAppearance.BorderSize = 0;
        this.btnGuardar.Name = "btnGuardar";
        this.btnGuardar.TabIndex = 6;
        this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
        // 
        // btnNuevo
        // 
        this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnNuevo.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnNuevo.Location = new System.Drawing.Point(146, 76);
        this.btnNuevo.Size = new System.Drawing.Size(120, 34);
        this.btnNuevo.Text = "Nuevo";
        this.btnNuevo.UseVisualStyleBackColor = false;
        this.btnNuevo.FlatAppearance.BorderSize = 0;
        this.btnNuevo.Name = "btnNuevo";
        this.btnNuevo.TabIndex = 7;
        this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
        // 
        // btnEliminar
        // 
        this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(166, 61, 47);
        this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnEliminar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnEliminar.Location = new System.Drawing.Point(276, 76);
        this.btnEliminar.Size = new System.Drawing.Size(120, 34);
        this.btnEliminar.Text = "Eliminar";
        this.btnEliminar.UseVisualStyleBackColor = false;
        this.btnEliminar.FlatAppearance.BorderSize = 0;
        this.btnEliminar.Name = "btnEliminar";
        this.btnEliminar.TabIndex = 8;
        this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
        // 
        // FormClientes
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(251, 243, 230);
        this.ClientSize = new System.Drawing.Size(860, 600);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Clientes";
        this.MinimumSize = new System.Drawing.Size(780, 520);
        this.Controls.Add(this.pnlEncabezado);
        this.Controls.Add(this.pnlFranja);
        this.Controls.Add(this.pnlBusqueda);
        this.Controls.Add(this.grid);
        this.Controls.Add(this.pnlEdicion);
        this.Name = "FormClientes";
        this.Load += new System.EventHandler(this.FormClientes_Load);
        ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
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
    private System.Windows.Forms.Label lblBuscar;
    private System.Windows.Forms.TextBox txtBuscar;
    private System.Windows.Forms.Button btnBuscar;
    private System.Windows.Forms.Button btnVerTodos;
    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.Panel pnlEdicion;
    private System.Windows.Forms.Label lblNombre;
    private System.Windows.Forms.TextBox txtNombre;
    private System.Windows.Forms.Label lblTelefono;
    private System.Windows.Forms.TextBox txtTelefono;
    private System.Windows.Forms.Label lblCorreo;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Button btnGuardar;
    private System.Windows.Forms.Button btnNuevo;
    private System.Windows.Forms.Button btnEliminar;
}

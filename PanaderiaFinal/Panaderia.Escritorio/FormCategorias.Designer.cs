#nullable disable
partial class FormCategorias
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
        this.grid = new System.Windows.Forms.DataGridView();
        this.pnlEdicion = new System.Windows.Forms.Panel();
        this.lblNombre = new System.Windows.Forms.Label();
        this.txtNombre = new System.Windows.Forms.TextBox();
        this.btnGuardar = new System.Windows.Forms.Button();
        this.btnNuevo = new System.Windows.Forms.Button();
        this.btnEliminar = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
        this.pnlEncabezado.SuspendLayout();
        this.pnlFranja.SuspendLayout();
        this.pnlEdicion.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlEncabezado
        // 
        this.pnlEncabezado.Controls.Add(this.lblTitulo);
        this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
        this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
        this.pnlEncabezado.Size = new System.Drawing.Size(640, 72);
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
        this.lblTitulo.Text = "Categorías";
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        // 
        // lblSubtitulo
        // 
        this.lblSubtitulo.AutoSize = true;
        this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(232, 205, 168);
        this.lblSubtitulo.Location = new System.Drawing.Point(25, 46);
        this.lblSubtitulo.Text = "Organice los productos por grupos";
        this.lblSubtitulo.Name = "lblSubtitulo";
        this.lblSubtitulo.TabIndex = 1;
        // 
        // pnlFranja
        // 
        this.pnlFranja.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.pnlFranja.Location = new System.Drawing.Point(0, 72);
        this.pnlFranja.Size = new System.Drawing.Size(640, 4);
        this.pnlFranja.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlFranja.Name = "pnlFranja";
        this.pnlFranja.TabIndex = 1;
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
        this.grid.Location = new System.Drawing.Point(24, 96);
        this.grid.MultiSelect = false;
        this.grid.ReadOnly = true;
        this.grid.RowHeadersVisible = false;
        this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.grid.Size = new System.Drawing.Size(592, 300);
        this.grid.Name = "grid";
        this.grid.RowTemplate.Height = 30;
        this.grid.TabIndex = 2;
        this.grid.SelectionChanged += new System.EventHandler(this.grid_SelectionChanged);
        // 
        // pnlEdicion
        // 
        this.pnlEdicion.Controls.Add(this.lblNombre);
        this.pnlEdicion.Controls.Add(this.txtNombre);
        this.pnlEdicion.Controls.Add(this.btnGuardar);
        this.pnlEdicion.Controls.Add(this.btnNuevo);
        this.pnlEdicion.Controls.Add(this.btnEliminar);
        this.pnlEdicion.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.pnlEdicion.Location = new System.Drawing.Point(24, 412);
        this.pnlEdicion.Size = new System.Drawing.Size(592, 92);
        this.pnlEdicion.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlEdicion.Name = "pnlEdicion";
        this.pnlEdicion.TabIndex = 3;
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
        this.txtNombre.Location = new System.Drawing.Point(86, 14);
        this.txtNombre.Size = new System.Drawing.Size(300, 27);
        this.txtNombre.Name = "txtNombre";
        this.txtNombre.TabIndex = 1;
        // 
        // btnGuardar
        // 
        this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnGuardar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnGuardar.Location = new System.Drawing.Point(16, 50);
        this.btnGuardar.Size = new System.Drawing.Size(120, 32);
        this.btnGuardar.Text = "Guardar";
        this.btnGuardar.UseVisualStyleBackColor = false;
        this.btnGuardar.FlatAppearance.BorderSize = 0;
        this.btnGuardar.Name = "btnGuardar";
        this.btnGuardar.TabIndex = 2;
        this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
        // 
        // btnNuevo
        // 
        this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnNuevo.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnNuevo.Location = new System.Drawing.Point(146, 50);
        this.btnNuevo.Size = new System.Drawing.Size(120, 32);
        this.btnNuevo.Text = "Nuevo";
        this.btnNuevo.UseVisualStyleBackColor = false;
        this.btnNuevo.FlatAppearance.BorderSize = 0;
        this.btnNuevo.Name = "btnNuevo";
        this.btnNuevo.TabIndex = 3;
        this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
        // 
        // btnEliminar
        // 
        this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(166, 61, 47);
        this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnEliminar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnEliminar.Location = new System.Drawing.Point(276, 50);
        this.btnEliminar.Size = new System.Drawing.Size(120, 32);
        this.btnEliminar.Text = "Eliminar";
        this.btnEliminar.UseVisualStyleBackColor = false;
        this.btnEliminar.FlatAppearance.BorderSize = 0;
        this.btnEliminar.Name = "btnEliminar";
        this.btnEliminar.TabIndex = 4;
        this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
        // 
        // FormCategorias
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(251, 243, 230);
        this.ClientSize = new System.Drawing.Size(640, 520);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Categorías";
        this.MinimumSize = new System.Drawing.Size(560, 460);
        this.Controls.Add(this.pnlEncabezado);
        this.Controls.Add(this.pnlFranja);
        this.Controls.Add(this.grid);
        this.Controls.Add(this.pnlEdicion);
        this.Name = "FormCategorias";
        this.Load += new System.EventHandler(this.FormCategorias_Load);
        ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
        this.pnlEncabezado.ResumeLayout(false);
        this.pnlFranja.ResumeLayout(false);
        this.pnlEdicion.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Panel pnlEncabezado;
    private System.Windows.Forms.Label lblTitulo;
    private System.Windows.Forms.Label lblSubtitulo;
    private System.Windows.Forms.Panel pnlFranja;
    private System.Windows.Forms.DataGridView grid;
    private System.Windows.Forms.Panel pnlEdicion;
    private System.Windows.Forms.Label lblNombre;
    private System.Windows.Forms.TextBox txtNombre;
    private System.Windows.Forms.Button btnGuardar;
    private System.Windows.Forms.Button btnNuevo;
    private System.Windows.Forms.Button btnEliminar;
}

#nullable disable
partial class FormPrincipal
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
        this.pnlEncabezado = new System.Windows.Forms.Panel();
        this.lblTitulo = new System.Windows.Forms.Label();
        this.lblSubtitulo = new System.Windows.Forms.Label();
        this.pnlFranja = new System.Windows.Forms.Panel();
        this.btnProductos = new System.Windows.Forms.Button();
        this.btnCategorias = new System.Windows.Forms.Button();
        this.btnClientes = new System.Windows.Forms.Button();
        this.btnVentas = new System.Windows.Forms.Button();
        this.btnSalir = new System.Windows.Forms.Button();
        this.ssEstado = new System.Windows.Forms.StatusStrip();
        this.tsEstado = new System.Windows.Forms.ToolStripStatusLabel();
        this.pnlEncabezado.SuspendLayout();
        this.pnlFranja.SuspendLayout();
        this.ssEstado.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlEncabezado
        // 
        this.pnlEncabezado.Controls.Add(this.lblTitulo);
        this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
        this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
        this.pnlEncabezado.Size = new System.Drawing.Size(720, 72);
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
        this.lblTitulo.Text = "Sistema de gestión para panadería";
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        // 
        // lblSubtitulo
        // 
        this.lblSubtitulo.AutoSize = true;
        this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(232, 205, 168);
        this.lblSubtitulo.Location = new System.Drawing.Point(25, 46);
        this.lblSubtitulo.Text = "Productos, clientes y ventas en un solo lugar";
        this.lblSubtitulo.Name = "lblSubtitulo";
        this.lblSubtitulo.TabIndex = 1;
        // 
        // pnlFranja
        // 
        this.pnlFranja.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.pnlFranja.Location = new System.Drawing.Point(0, 72);
        this.pnlFranja.Size = new System.Drawing.Size(720, 4);
        this.pnlFranja.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlFranja.Name = "pnlFranja";
        this.pnlFranja.TabIndex = 1;
        // 
        // btnProductos
        // 
        this.btnProductos.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnProductos.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnProductos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnProductos.FlatAppearance.BorderSize = 2;
        this.btnProductos.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.btnProductos.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnProductos.Location = new System.Drawing.Point(40, 112);
        this.btnProductos.Size = new System.Drawing.Size(300, 110);
        this.btnProductos.Text = "Productos\r\nCatálogo, precios y stock";
        this.btnProductos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnProductos.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
        this.btnProductos.UseVisualStyleBackColor = false;
        this.btnProductos.Name = "btnProductos";
        this.btnProductos.TabIndex = 2;
        this.btnProductos.Click += new System.EventHandler(this.btnProductos_Click);
        // 
        // btnCategorias
        // 
        this.btnCategorias.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnCategorias.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCategorias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCategorias.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnCategorias.FlatAppearance.BorderSize = 2;
        this.btnCategorias.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.btnCategorias.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnCategorias.Location = new System.Drawing.Point(380, 112);
        this.btnCategorias.Size = new System.Drawing.Size(300, 110);
        this.btnCategorias.Text = "Categorías\r\nOrganización del catálogo";
        this.btnCategorias.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnCategorias.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
        this.btnCategorias.UseVisualStyleBackColor = false;
        this.btnCategorias.Name = "btnCategorias";
        this.btnCategorias.TabIndex = 3;
        this.btnCategorias.Click += new System.EventHandler(this.btnCategorias_Click);
        // 
        // btnClientes
        // 
        this.btnClientes.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnClientes.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClientes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnClientes.FlatAppearance.BorderSize = 2;
        this.btnClientes.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.btnClientes.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnClientes.Location = new System.Drawing.Point(40, 242);
        this.btnClientes.Size = new System.Drawing.Size(300, 110);
        this.btnClientes.Text = "Clientes\r\nDatos de contacto";
        this.btnClientes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnClientes.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
        this.btnClientes.UseVisualStyleBackColor = false;
        this.btnClientes.Name = "btnClientes";
        this.btnClientes.TabIndex = 4;
        this.btnClientes.Click += new System.EventHandler(this.btnClientes_Click);
        // 
        // btnVentas
        // 
        this.btnVentas.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnVentas.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnVentas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnVentas.FlatAppearance.BorderSize = 2;
        this.btnVentas.Font = new System.Drawing.Font("Segoe UI", 12F);
        this.btnVentas.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnVentas.Location = new System.Drawing.Point(380, 242);
        this.btnVentas.Size = new System.Drawing.Size(300, 110);
        this.btnVentas.Text = "Ventas\r\nNueva venta e historial";
        this.btnVentas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnVentas.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
        this.btnVentas.UseVisualStyleBackColor = false;
        this.btnVentas.Name = "btnVentas";
        this.btnVentas.TabIndex = 5;
        this.btnVentas.Click += new System.EventHandler(this.btnVentas_Click);
        // 
        // btnSalir
        // 
        this.btnSalir.BackColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.btnSalir.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnSalir.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.btnSalir.Location = new System.Drawing.Point(540, 384);
        this.btnSalir.Size = new System.Drawing.Size(140, 40);
        this.btnSalir.Text = "Salir";
        this.btnSalir.UseVisualStyleBackColor = false;
        this.btnSalir.FlatAppearance.BorderSize = 0;
        this.btnSalir.Name = "btnSalir";
        this.btnSalir.TabIndex = 6;
        this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
        // 
        // ssEstado
        // 
        this.ssEstado.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
        this.tsEstado});
        this.ssEstado.BackColor = System.Drawing.Color.FromArgb(235, 221, 200);
        this.ssEstado.Location = new System.Drawing.Point(0, 458);
        this.ssEstado.Size = new System.Drawing.Size(720, 22);
        this.ssEstado.Text = "ssEstado";
        this.ssEstado.Name = "ssEstado";
        this.ssEstado.TabIndex = 7;
        // 
        // tsEstado
        // 
        this.tsEstado.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.tsEstado.Size = new System.Drawing.Size(120, 17);
        this.tsEstado.Text = "Conectado a la API";
        this.tsEstado.Name = "tsEstado";
        // 
        // FormPrincipal
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(251, 243, 230);
        this.ClientSize = new System.Drawing.Size(720, 480);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Panadería - Sistema de gestión";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Controls.Add(this.pnlEncabezado);
        this.Controls.Add(this.pnlFranja);
        this.Controls.Add(this.btnProductos);
        this.Controls.Add(this.btnCategorias);
        this.Controls.Add(this.btnClientes);
        this.Controls.Add(this.btnVentas);
        this.Controls.Add(this.btnSalir);
        this.Controls.Add(this.ssEstado);
        this.Name = "FormPrincipal";
        this.pnlEncabezado.ResumeLayout(false);
        this.pnlFranja.ResumeLayout(false);
        this.ssEstado.ResumeLayout(false);
        this.ssEstado.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Panel pnlEncabezado;
    private System.Windows.Forms.Label lblTitulo;
    private System.Windows.Forms.Label lblSubtitulo;
    private System.Windows.Forms.Panel pnlFranja;
    private System.Windows.Forms.Button btnProductos;
    private System.Windows.Forms.Button btnCategorias;
    private System.Windows.Forms.Button btnClientes;
    private System.Windows.Forms.Button btnVentas;
    private System.Windows.Forms.Button btnSalir;
    private System.Windows.Forms.StatusStrip ssEstado;
    private System.Windows.Forms.ToolStripStatusLabel tsEstado;
}

#nullable disable
partial class FormConexion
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
        this.lblDireccion = new System.Windows.Forms.Label();
        this.txtDireccion = new System.Windows.Forms.TextBox();
        this.btnConectar = new System.Windows.Forms.Button();
        this.lblEstado = new System.Windows.Forms.Label();
        this.pnlEncabezado.SuspendLayout();
        this.pnlFranja.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlEncabezado
        // 
        this.pnlEncabezado.Controls.Add(this.lblTitulo);
        this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
        this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.pnlEncabezado.Location = new System.Drawing.Point(0, 0);
        this.pnlEncabezado.Size = new System.Drawing.Size(520, 72);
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
        this.lblTitulo.Text = "Conexión con el servidor";
        this.lblTitulo.Name = "lblTitulo";
        this.lblTitulo.TabIndex = 0;
        // 
        // lblSubtitulo
        // 
        this.lblSubtitulo.AutoSize = true;
        this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(232, 205, 168);
        this.lblSubtitulo.Location = new System.Drawing.Point(25, 46);
        this.lblSubtitulo.Text = "Escriba la dirección donde corre la API de la panadería";
        this.lblSubtitulo.Name = "lblSubtitulo";
        this.lblSubtitulo.TabIndex = 1;
        // 
        // pnlFranja
        // 
        this.pnlFranja.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.pnlFranja.Location = new System.Drawing.Point(0, 72);
        this.pnlFranja.Size = new System.Drawing.Size(520, 4);
        this.pnlFranja.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.pnlFranja.Name = "pnlFranja";
        this.pnlFranja.TabIndex = 1;
        // 
        // lblDireccion
        // 
        this.lblDireccion.AutoSize = true;
        this.lblDireccion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(74, 47, 27);
        this.lblDireccion.Location = new System.Drawing.Point(32, 104);
        this.lblDireccion.Text = "Dirección de la API";
        this.lblDireccion.Name = "lblDireccion";
        this.lblDireccion.TabIndex = 2;
        // 
        // txtDireccion
        // 
        this.txtDireccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtDireccion.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.txtDireccion.Location = new System.Drawing.Point(32, 130);
        this.txtDireccion.Size = new System.Drawing.Size(456, 29);
        this.txtDireccion.Text = "http://localhost:5080";
        this.txtDireccion.Name = "txtDireccion";
        this.txtDireccion.TabIndex = 3;
        // 
        // btnConectar
        // 
        this.btnConectar.BackColor = System.Drawing.Color.FromArgb(184, 92, 26);
        this.btnConectar.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnConectar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnConectar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnConectar.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
        this.btnConectar.Location = new System.Drawing.Point(32, 178);
        this.btnConectar.Size = new System.Drawing.Size(150, 40);
        this.btnConectar.Text = "Conectar";
        this.btnConectar.UseVisualStyleBackColor = false;
        this.btnConectar.FlatAppearance.BorderSize = 0;
        this.btnConectar.Name = "btnConectar";
        this.btnConectar.TabIndex = 4;
        this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
        // 
        // lblEstado
        // 
        this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(120, 90, 65);
        this.lblEstado.Location = new System.Drawing.Point(32, 236);
        this.lblEstado.Size = new System.Drawing.Size(456, 72);
        this.lblEstado.Text = "Si la API corre en otra computadora, escriba su dirección IP, por ejemplo http://192.168.1.20:5080";
        this.lblEstado.Name = "lblEstado";
        this.lblEstado.TabIndex = 5;
        // 
        // FormConexion
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(251, 243, 230);
        this.ClientSize = new System.Drawing.Size(520, 330);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Panadería - Conexión con el servidor";
        this.AcceptButton = this.btnConectar;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Controls.Add(this.pnlEncabezado);
        this.Controls.Add(this.pnlFranja);
        this.Controls.Add(this.lblDireccion);
        this.Controls.Add(this.txtDireccion);
        this.Controls.Add(this.btnConectar);
        this.Controls.Add(this.lblEstado);
        this.Name = "FormConexion";
        this.pnlEncabezado.ResumeLayout(false);
        this.pnlFranja.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Panel pnlEncabezado;
    private System.Windows.Forms.Label lblTitulo;
    private System.Windows.Forms.Label lblSubtitulo;
    private System.Windows.Forms.Panel pnlFranja;
    private System.Windows.Forms.Label lblDireccion;
    private System.Windows.Forms.TextBox txtDireccion;
    private System.Windows.Forms.Button btnConectar;
    private System.Windows.Forms.Label lblEstado;
}

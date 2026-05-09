namespace Clasificador_Notas
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblResultado = new Label();
            txtNombre = new TextBox();
            txtNota = new TextBox();
            txtDetalle = new TextBox();
            btnClasificar = new Button();
            btnLimpiar = new Button();
            lblNombre = new Label();
            lblNota = new Label();
            lblDetalle = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(28, 36);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(262, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Sistema de Clasificación UCE";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(28, 284);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(62, 15);
            lblResultado.TabIndex = 3;
            lblResultado.Text = "Resultado:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(28, 121);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(354, 23);
            txtNombre.TabIndex = 4;
            // 
            // txtNota
            // 
            txtNota.Location = new Point(28, 191);
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(100, 23);
            txtNota.TabIndex = 5;
            // 
            // txtDetalle
            // 
            txtDetalle.Location = new Point(28, 347);
            txtDetalle.Multiline = true;
            txtDetalle.Name = "txtDetalle";
            txtDetalle.ReadOnly = true;
            txtDetalle.Size = new Size(354, 91);
            txtDetalle.TabIndex = 6;
            // 
            // btnClasificar
            // 
            btnClasificar.Location = new Point(29, 237);
            btnClasificar.Name = "btnClasificar";
            btnClasificar.Size = new Size(75, 23);
            btnClasificar.TabIndex = 7;
            btnClasificar.Text = "Clasificar";
            btnClasificar.UseVisualStyleBackColor = true;
            btnClasificar.Click += btnClasificar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(137, 237);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(28, 91);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(131, 15);
            lblNombre.TabIndex = 9;
            lblNombre.Text = "Nombre del Estudiante:";
            // 
            // lblNota
            // 
            lblNota.AutoSize = true;
            lblNota.Location = new Point(28, 173);
            lblNota.Name = "lblNota";
            lblNota.Size = new Size(73, 15);
            lblNota.TabIndex = 10;
            lblNota.Text = "Nota (0-100)";
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Location = new Point(29, 329);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(46, 15);
            lblDetalle.TabIndex = 11;
            lblDetalle.Text = "Detalle:";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(414, 91);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(374, 150);
            dataGridView1.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(lblDetalle);
            Controls.Add(lblNota);
            Controls.Add(lblNombre);
            Controls.Add(btnLimpiar);
            Controls.Add(btnClasificar);
            Controls.Add(txtDetalle);
            Controls.Add(txtNota);
            Controls.Add(txtNombre);
            Controls.Add(lblResultado);
            Controls.Add(lblTitulo);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label label2;
        private Label label3;
        private Label lblResultado;
        private TextBox txtNombre;
        private TextBox txtNota;
        private TextBox txtDetalle;
        private Button btnClasificar;
        private Button btnLimpiar;
        private Label lblNombre;
        private Label lblNota;
        private Label lblDetalle;
        private DataGridView dataGridView1;
    }
}

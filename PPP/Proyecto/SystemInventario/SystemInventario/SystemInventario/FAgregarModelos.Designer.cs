namespace SystemInventario
{
    partial class FAgregarModelos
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
            this.cbmMarcas = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.rbnGuardar = new System.Windows.Forms.RadioButton();
            this.rbnEliminar = new System.Windows.Forms.RadioButton();
            this.cbmModelos = new System.Windows.Forms.ComboBox();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cbmMarcas
            // 
            this.cbmMarcas.FormattingEnabled = true;
            this.cbmMarcas.Location = new System.Drawing.Point(124, 50);
            this.cbmMarcas.Name = "cbmMarcas";
            this.cbmMarcas.Size = new System.Drawing.Size(121, 21);
            this.cbmMarcas.TabIndex = 0;
            this.cbmMarcas.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(37, 53);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Marca";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nuevo modelo";
            // 
            // txtModelo
            // 
            this.txtModelo.Location = new System.Drawing.Point(124, 96);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(121, 20);
            this.txtModelo.TabIndex = 3;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(251, 96);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 4;
            this.btnGuardar.Text = "Agregar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // rbnGuardar
            // 
            this.rbnGuardar.AutoSize = true;
            this.rbnGuardar.Location = new System.Drawing.Point(38, 21);
            this.rbnGuardar.Name = "rbnGuardar";
            this.rbnGuardar.Size = new System.Drawing.Size(63, 17);
            this.rbnGuardar.TabIndex = 5;
            this.rbnGuardar.TabStop = true;
            this.rbnGuardar.Text = "Guardar";
            this.rbnGuardar.UseVisualStyleBackColor = true;
            this.rbnGuardar.CheckedChanged += new System.EventHandler(this.rbnGuardar_CheckedChanged);
            // 
            // rbnEliminar
            // 
            this.rbnEliminar.AutoSize = true;
            this.rbnEliminar.Location = new System.Drawing.Point(40, 146);
            this.rbnEliminar.Name = "rbnEliminar";
            this.rbnEliminar.Size = new System.Drawing.Size(61, 17);
            this.rbnEliminar.TabIndex = 6;
            this.rbnEliminar.TabStop = true;
            this.rbnEliminar.Text = "Eliminar";
            this.rbnEliminar.UseVisualStyleBackColor = true;
            this.rbnEliminar.CheckedChanged += new System.EventHandler(this.rbnEliminar_CheckedChanged);
            // 
            // cbmModelos
            // 
            this.cbmModelos.FormattingEnabled = true;
            this.cbmModelos.Location = new System.Drawing.Point(124, 191);
            this.cbmModelos.Name = "cbmModelos";
            this.cbmModelos.Size = new System.Drawing.Size(121, 21);
            this.cbmModelos.TabIndex = 7;
            this.cbmModelos.SelectedIndexChanged += new System.EventHandler(this.cbmModelos_SelectedIndexChanged);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(251, 189);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnEliminar.TabIndex = 8;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // FAgregarModelos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(414, 261);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.cbmModelos);
            this.Controls.Add(this.rbnEliminar);
            this.Controls.Add(this.rbnGuardar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtModelo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbmMarcas);
            this.Name = "FAgregarModelos";
            this.Text = "FAgregarModelos";
            this.Load += new System.EventHandler(this.FAgregarModelos_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbmMarcas;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.RadioButton rbnGuardar;
        private System.Windows.Forms.RadioButton rbnEliminar;
        private System.Windows.Forms.ComboBox cbmModelos;
        private System.Windows.Forms.Button btnEliminar;
    }
}
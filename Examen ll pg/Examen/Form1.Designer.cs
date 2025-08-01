namespace Examen
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbTipoTour = new System.Windows.Forms.ComboBox();
            this.pbImagenTour = new System.Windows.Forms.PictureBox();
            this.lstVisitas = new System.Windows.Forms.ListBox();
            this.btnRegistrarVisita = new System.Windows.Forms.Button();
            this.dtpFechaVisita = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTipoSeleccionado = new System.Windows.Forms.Label();
            this.lbx = new System.Windows.Forms.ListBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagenTour)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(152, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(511, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "Registro de Visitas Túrísticas";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(50, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tipo de tour;";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(50, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Fecha de visita;";
            // 
            // cmbTipoTour
            // 
            this.cmbTipoTour.FormattingEnabled = true;
            this.cmbTipoTour.Location = new System.Drawing.Point(352, 60);
            this.cmbTipoTour.Name = "cmbTipoTour";
            this.cmbTipoTour.Size = new System.Drawing.Size(121, 28);
            this.cmbTipoTour.TabIndex = 3;
            this.cmbTipoTour.SelectedIndexChanged += new System.EventHandler(this.cmbTipoTour_SelectedIndexChanged);
            // 
            // pbImagenTour
            // 
            this.pbImagenTour.Image = global::Examen.Properties.Resources.Guiado;
            this.pbImagenTour.Location = new System.Drawing.Point(352, 116);
            this.pbImagenTour.Name = "pbImagenTour";
            this.pbImagenTour.Size = new System.Drawing.Size(311, 129);
            this.pbImagenTour.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbImagenTour.TabIndex = 6;
            this.pbImagenTour.TabStop = false;
            // 
            // lstVisitas
            // 
            this.lstVisitas.FormattingEnabled = true;
            this.lstVisitas.ItemHeight = 20;
            this.lstVisitas.Location = new System.Drawing.Point(422, 296);
            this.lstVisitas.Name = "lstVisitas";
            this.lstVisitas.Size = new System.Drawing.Size(209, 84);
            this.lstVisitas.TabIndex = 7;
            this.lstVisitas.SelectedIndexChanged += new System.EventHandler(this.lstVisitas_SelectedIndexChanged);
            // 
            // btnRegistrarVisita
            // 
            this.btnRegistrarVisita.Location = new System.Drawing.Point(267, 415);
            this.btnRegistrarVisita.Name = "btnRegistrarVisita";
            this.btnRegistrarVisita.Size = new System.Drawing.Size(279, 68);
            this.btnRegistrarVisita.TabIndex = 8;
            this.btnRegistrarVisita.Text = "Registrar visita";
            this.btnRegistrarVisita.UseVisualStyleBackColor = true;
            this.btnRegistrarVisita.Click += new System.EventHandler(this.btnRegistrarVisita_Click);
            // 
            // dtpFechaVisita
            // 
            this.dtpFechaVisita.Location = new System.Drawing.Point(67, 167);
            this.dtpFechaVisita.Name = "dtpFechaVisita";
            this.dtpFechaVisita.Size = new System.Drawing.Size(200, 26);
            this.dtpFechaVisita.TabIndex = 9;
            this.dtpFechaVisita.ValueChanged += new System.EventHandler(this.dtpFechaVisita_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(80, 271);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "Visitas";
            // 
            // lblTipoSeleccionado
            // 
            this.lblTipoSeleccionado.AutoSize = true;
            this.lblTipoSeleccionado.Location = new System.Drawing.Point(443, 260);
            this.lblTipoSeleccionado.Name = "lblTipoSeleccionado";
            this.lblTipoSeleccionado.Size = new System.Drawing.Size(51, 20);
            this.lblTipoSeleccionado.TabIndex = 11;
            this.lblTipoSeleccionado.Text = "label5";
            // 
            // lbx
            // 
            this.lbx.FormattingEnabled = true;
            this.lbx.ItemHeight = 20;
            this.lbx.Location = new System.Drawing.Point(84, 325);
            this.lbx.Name = "lbx";
            this.lbx.Size = new System.Drawing.Size(209, 84);
            this.lbx.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(913, 615);
            this.Controls.Add(this.lbx);
            this.Controls.Add(this.lblTipoSeleccionado);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpFechaVisita);
            this.Controls.Add(this.btnRegistrarVisita);
            this.Controls.Add(this.lstVisitas);
            this.Controls.Add(this.pbImagenTour);
            this.Controls.Add(this.cmbTipoTour);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbImagenTour)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbTipoTour;
        private System.Windows.Forms.PictureBox pbImagenTour;
        private System.Windows.Forms.ListBox lstVisitas;
        private System.Windows.Forms.Button btnRegistrarVisita;
        private System.Windows.Forms.DateTimePicker dtpFechaVisita;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblTipoSeleccionado;
        private System.Windows.Forms.ListBox lbx;
    }
}


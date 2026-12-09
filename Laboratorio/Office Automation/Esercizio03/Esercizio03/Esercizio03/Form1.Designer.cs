namespace Esercizio03
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chartStudenti = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chk3D = new System.Windows.Forms.CheckBox();
            this.btnDoppio = new System.Windows.Forms.Button();
            this.btnTorta = new System.Windows.Forms.Button();
            this.btnBarre = new System.Windows.Forms.Button();
            this.cmbTorta = new System.Windows.Forms.ComboBox();
            this.cmbBarre = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStudenti)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chartStudenti);
            this.groupBox1.Location = new System.Drawing.Point(18, 18);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox1.Size = new System.Drawing.Size(1089, 566);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // chartStudenti
            // 
            chartArea1.Name = "ChartArea1";
            this.chartStudenti.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartStudenti.Legends.Add(legend1);
            this.chartStudenti.Location = new System.Drawing.Point(26, 29);
            this.chartStudenti.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chartStudenti.Name = "chartStudenti";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartStudenti.Series.Add(series1);
            this.chartStudenti.Size = new System.Drawing.Size(1041, 526);
            this.chartStudenti.TabIndex = 0;
            this.chartStudenti.Text = "chart1";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chk3D);
            this.groupBox2.Controls.Add(this.btnDoppio);
            this.groupBox2.Controls.Add(this.btnTorta);
            this.groupBox2.Controls.Add(this.btnBarre);
            this.groupBox2.Controls.Add(this.cmbTorta);
            this.groupBox2.Controls.Add(this.cmbBarre);
            this.groupBox2.Location = new System.Drawing.Point(18, 583);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBox2.Size = new System.Drawing.Size(1089, 95);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Opzioni Grafico";
            // 
            // chk3D
            // 
            this.chk3D.AutoSize = true;
            this.chk3D.Location = new System.Drawing.Point(823, 36);
            this.chk3D.Name = "chk3D";
            this.chk3D.Size = new System.Drawing.Size(56, 24);
            this.chk3D.TabIndex = 5;
            this.chk3D.Text = "3D";
            this.chk3D.UseVisualStyleBackColor = true;
            // 
            // btnDoppio
            // 
            this.btnDoppio.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoppio.Location = new System.Drawing.Point(895, 29);
            this.btnDoppio.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDoppio.Name = "btnDoppio";
            this.btnDoppio.Size = new System.Drawing.Size(172, 36);
            this.btnDoppio.TabIndex = 4;
            this.btnDoppio.Text = "Grafico DOPPIO";
            this.btnDoppio.UseVisualStyleBackColor = true;
            this.btnDoppio.Click += new System.EventHandler(this.btnDoppio_Click);
            // 
            // btnTorta
            // 
            this.btnTorta.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTorta.Location = new System.Drawing.Point(629, 30);
            this.btnTorta.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTorta.Name = "btnTorta";
            this.btnTorta.Size = new System.Drawing.Size(178, 35);
            this.btnTorta.TabIndex = 3;
            this.btnTorta.Text = "Grafico a TORTA";
            this.btnTorta.UseVisualStyleBackColor = true;
            this.btnTorta.Click += new System.EventHandler(this.btnTorta_Click);
            // 
            // btnBarre
            // 
            this.btnBarre.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBarre.Location = new System.Drawing.Point(248, 32);
            this.btnBarre.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnBarre.Name = "btnBarre";
            this.btnBarre.Size = new System.Drawing.Size(172, 35);
            this.btnBarre.TabIndex = 2;
            this.btnBarre.Text = "Grafico a BARRE";
            this.btnBarre.UseVisualStyleBackColor = true;
            this.btnBarre.Click += new System.EventHandler(this.btnBarre_Click);
            // 
            // cmbTorta
            // 
            this.cmbTorta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTorta.FormattingEnabled = true;
            this.cmbTorta.Location = new System.Drawing.Point(428, 34);
            this.cmbTorta.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbTorta.Name = "cmbTorta";
            this.cmbTorta.Size = new System.Drawing.Size(193, 28);
            this.cmbTorta.TabIndex = 1;
            // 
            // cmbBarre
            // 
            this.cmbBarre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBarre.FormattingEnabled = true;
            this.cmbBarre.Location = new System.Drawing.Point(26, 34);
            this.cmbBarre.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbBarre.Name = "cmbBarre";
            this.cmbBarre.Size = new System.Drawing.Size(211, 28);
            this.cmbBarre.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 692);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Esercizio 3 - CHART";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartStudenti)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStudenti;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnDoppio;
        private System.Windows.Forms.Button btnTorta;
        private System.Windows.Forms.Button btnBarre;
        private System.Windows.Forms.ComboBox cmbTorta;
        private System.Windows.Forms.ComboBox cmbBarre;
        private System.Windows.Forms.CheckBox chk3D;
    }
}


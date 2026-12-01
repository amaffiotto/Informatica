namespace Esercizio01
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnCreaDocx = new System.Windows.Forms.Button();
            this.btnLeggiDocX = new System.Windows.Forms.Button();
            this.lstDatiDocx = new System.Windows.Forms.ListBox();
            this.btnCreaImg = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCreaDocx
            // 
            this.btnCreaDocx.Location = new System.Drawing.Point(20, 20);
            this.btnCreaDocx.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCreaDocx.Name = "btnCreaDocx";
            this.btnCreaDocx.Size = new System.Drawing.Size(212, 69);
            this.btnCreaDocx.TabIndex = 0;
            this.btnCreaDocx.Text = "Crea DOCX";
            this.btnCreaDocx.UseVisualStyleBackColor = true;
            this.btnCreaDocx.Click += new System.EventHandler(this.btnCreaDocx_Click);
            // 
            // btnLeggiDocX
            // 
            this.btnLeggiDocX.Location = new System.Drawing.Point(20, 98);
            this.btnLeggiDocX.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnLeggiDocX.Name = "btnLeggiDocX";
            this.btnLeggiDocX.Size = new System.Drawing.Size(212, 69);
            this.btnLeggiDocX.TabIndex = 1;
            this.btnLeggiDocX.Text = "Leggi DOCX";
            this.btnLeggiDocX.UseVisualStyleBackColor = true;
            this.btnLeggiDocX.Click += new System.EventHandler(this.btnLeggiDocX_Click);
            // 
            // lstDatiDocx
            // 
            this.lstDatiDocx.FormattingEnabled = true;
            this.lstDatiDocx.ItemHeight = 20;
            this.lstDatiDocx.Location = new System.Drawing.Point(20, 177);
            this.lstDatiDocx.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lstDatiDocx.Name = "lstDatiDocx";
            this.lstDatiDocx.Size = new System.Drawing.Size(1160, 344);
            this.lstDatiDocx.TabIndex = 2;
            // 
            // btnCreaImg
            // 
            this.btnCreaImg.Location = new System.Drawing.Point(240, 20);
            this.btnCreaImg.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCreaImg.Name = "btnCreaImg";
            this.btnCreaImg.Size = new System.Drawing.Size(212, 69);
            this.btnCreaImg.TabIndex = 3;
            this.btnCreaImg.Text = "Crea Img";
            this.btnCreaImg.UseVisualStyleBackColor = true;
            this.btnCreaImg.Click += new System.EventHandler(this.btnCreaImg_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.btnCreaImg);
            this.Controls.Add(this.lstDatiDocx);
            this.Controls.Add(this.btnLeggiDocX);
            this.Controls.Add(this.btnCreaDocx);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Esercizio 1 - Crea DOCX";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCreaDocx;
        private System.Windows.Forms.Button btnLeggiDocX;
        private System.Windows.Forms.ListBox lstDatiDocx;
        private System.Windows.Forms.Button btnCreaImg;
    }
}


namespace EkranAlinti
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
            btnAlinti = new Button();
            btnKopyala = new Button();
            btnKaydet = new Button();
            btnOcr = new Button();
            pbResim = new PictureBox();
            txtOcr = new TextBox();
            ((System.ComponentModel.ISupportInitialize)pbResim).BeginInit();
            SuspendLayout();
            // 
            // btnAlinti
            // 
            btnAlinti.Location = new Point(176, 71);
            btnAlinti.Name = "btnAlinti";
            btnAlinti.Size = new Size(94, 54);
            btnAlinti.TabIndex = 0;
            btnAlinti.Text = " Alıntı Al";
            btnAlinti.UseVisualStyleBackColor = true;
            btnAlinti.Click += btnAlinti_Click;
            // 
            // btnKopyala
            // 
            btnKopyala.Location = new Point(276, 71);
            btnKopyala.Name = "btnKopyala";
            btnKopyala.Size = new Size(94, 54);
            btnKopyala.TabIndex = 1;
            btnKopyala.Text = "Kopyala";
            btnKopyala.UseVisualStyleBackColor = true;
            btnKopyala.Click += btnKopyala_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(376, 71);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(94, 54);
            btnKaydet.TabIndex = 2;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnOcr
            // 
            btnOcr.Location = new Point(476, 71);
            btnOcr.Name = "btnOcr";
            btnOcr.Size = new Size(94, 54);
            btnOcr.TabIndex = 3;
            btnOcr.Text = "Metni Oku";
            btnOcr.UseVisualStyleBackColor = true;
            btnOcr.Click += btnOcr_Click;
            // 
            // pbResim
            // 
            pbResim.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pbResim.BorderStyle = BorderStyle.FixedSingle;
            pbResim.Location = new Point(23, 141);
            pbResim.Name = "pbResim";
            pbResim.Size = new Size(721, 298);
            pbResim.SizeMode = PictureBoxSizeMode.Zoom;
            pbResim.TabIndex = 4;
            pbResim.TabStop = false;
            // 
            // txtOcr
            // 
            txtOcr.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtOcr.Location = new Point(72, 462);
            txtOcr.Multiline = true;
            txtOcr.Name = "txtOcr";
            txtOcr.ScrollBars = ScrollBars.Vertical;
            txtOcr.Size = new Size(582, 79);
            txtOcr.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 553);
            Controls.Add(txtOcr);
            Controls.Add(pbResim);
            Controls.Add(btnOcr);
            Controls.Add(btnKaydet);
            Controls.Add(btnKopyala);
            Controls.Add(btnAlinti);
            Name = "Form1";
            Text = "Ekran Alıntı Aracı";
            ((System.ComponentModel.ISupportInitialize)pbResim).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAlinti;
        private Button btnKopyala;
        private Button btnKaydet;
        private Button btnOcr;
        private PictureBox pbResim;
        private TextBox txtOcr;
    }
}

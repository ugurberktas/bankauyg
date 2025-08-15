namespace BANKA1._0
{
    partial class personel_musteri_para_yatır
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(personel_musteri_para_yatır));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.maskedTUTAR = new System.Windows.Forms.MaskedTextBox();
            this.maskedHESAPNO = new System.Windows.Forms.MaskedTextBox();
            this.yatır = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.maskedTUTAR);
            this.groupBox1.Controls.Add(this.maskedHESAPNO);
            this.groupBox1.Controls.Add(this.yatır);
            this.groupBox1.Controls.Add(this.labelControl4);
            this.groupBox1.Controls.Add(this.labelControl3);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.8F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(319, 13);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(361, 264);
            this.groupBox1.TabIndex = 40;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "PARA YATIR";
            // 
            // maskedTUTAR
            // 
            this.maskedTUTAR.Location = new System.Drawing.Point(122, 103);
            this.maskedTUTAR.Name = "maskedTUTAR";
            this.maskedTUTAR.Size = new System.Drawing.Size(199, 26);
            this.maskedTUTAR.TabIndex = 40;
            this.maskedTUTAR.ValidatingType = typeof(int);
            // 
            // maskedHESAPNO
            // 
            this.maskedHESAPNO.Location = new System.Drawing.Point(122, 68);
            this.maskedHESAPNO.Mask = "000000";
            this.maskedHESAPNO.Name = "maskedHESAPNO";
            this.maskedHESAPNO.Size = new System.Drawing.Size(199, 26);
            this.maskedHESAPNO.TabIndex = 39;
            this.maskedHESAPNO.ValidatingType = typeof(int);
            // 
            // yatır
            // 
            this.yatır.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.yatır.Appearance.Options.UseFont = true;
            this.yatır.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("yatır.ImageOptions.Image")));
            this.yatır.Location = new System.Drawing.Point(122, 156);
            this.yatır.Margin = new System.Windows.Forms.Padding(4);
            this.yatır.Name = "yatır";
            this.yatır.Size = new System.Drawing.Size(199, 41);
            this.yatır.TabIndex = 36;
            this.yatır.Text = "PARA YATIR";
            this.yatır.Click += new System.EventHandler(this.yatır_Click);
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.AppearanceHovered.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(51, 107);
            this.labelControl4.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(55, 18);
            this.labelControl4.TabIndex = 34;
            this.labelControl4.Text = "TUTAR:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.AppearanceHovered.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(19, 72);
            this.labelControl3.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(83, 18);
            this.labelControl3.TabIndex = 37;
            this.labelControl3.Text = "HESAP NO:";
            // 
            // personel_musteri_para_yatır
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "personel_musteri_para_yatır";
            this.Text = "PARA YATIR";
            this.Load += new System.EventHandler(this.personel_musteri_para_yatır_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.MaskedTextBox maskedTUTAR;
        private System.Windows.Forms.MaskedTextBox maskedHESAPNO;
        private DevExpress.XtraEditors.SimpleButton yatır;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
    }
}
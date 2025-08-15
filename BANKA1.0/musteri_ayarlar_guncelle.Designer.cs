namespace BANKA1._0
{
    partial class musteri_ayarlar_guncelle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(musteri_ayarlar_guncelle));
            this.BTNBİLGİGETİR = new DevExpress.XtraEditors.SimpleButton();
            this.textSIFRE = new DevExpress.XtraEditors.TextEdit();
            this.maskedHESAPNO = new System.Windows.Forms.MaskedTextBox();
            this.maskedTELEFON = new System.Windows.Forms.MaskedTextBox();
            this.maskedTC = new System.Windows.Forms.MaskedTextBox();
            this.textSAYAD = new DevExpress.XtraEditors.TextEdit();
            this.textAD = new DevExpress.XtraEditors.TextEdit();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.GÜNCELLE = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.textSIFRE.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSAYAD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // BTNBİLGİGETİR
            // 
            this.BTNBİLGİGETİR.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BTNBİLGİGETİR.Appearance.Options.UseFont = true;
            this.BTNBİLGİGETİR.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.BTNBİLGİGETİR.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BTNBİLGİGETİR.ImageOptions.Image")));
            this.BTNBİLGİGETİR.Location = new System.Drawing.Point(451, 210);
            this.BTNBİLGİGETİR.Name = "BTNBİLGİGETİR";
            this.BTNBİLGİGETİR.Size = new System.Drawing.Size(267, 31);
            this.BTNBİLGİGETİR.TabIndex = 42;
            this.BTNBİLGİGETİR.Text = "BİLGİLERİ GETİR";
            this.BTNBİLGİGETİR.Click += new System.EventHandler(this.BTNKAYDET_Click);
            // 
            // textSIFRE
            // 
            this.textSIFRE.Location = new System.Drawing.Point(451, 182);
            this.textSIFRE.Name = "textSIFRE";
            this.textSIFRE.Size = new System.Drawing.Size(267, 22);
            this.textSIFRE.TabIndex = 41;
            // 
            // maskedHESAPNO
            // 
            this.maskedHESAPNO.Enabled = false;
            this.maskedHESAPNO.Location = new System.Drawing.Point(451, 154);
            this.maskedHESAPNO.Mask = "000000";
            this.maskedHESAPNO.Name = "maskedHESAPNO";
            this.maskedHESAPNO.Size = new System.Drawing.Size(267, 22);
            this.maskedHESAPNO.TabIndex = 40;
            this.maskedHESAPNO.ValidatingType = typeof(int);
            // 
            // maskedTELEFON
            // 
            this.maskedTELEFON.Location = new System.Drawing.Point(451, 126);
            this.maskedTELEFON.Mask = "(999) 000-0000";
            this.maskedTELEFON.Name = "maskedTELEFON";
            this.maskedTELEFON.Size = new System.Drawing.Size(267, 22);
            this.maskedTELEFON.TabIndex = 39;
            // 
            // maskedTC
            // 
            this.maskedTC.Location = new System.Drawing.Point(451, 98);
            this.maskedTC.Mask = "00000000000";
            this.maskedTC.Name = "maskedTC";
            this.maskedTC.Size = new System.Drawing.Size(267, 22);
            this.maskedTC.TabIndex = 38;
            this.maskedTC.ValidatingType = typeof(int);
            // 
            // textSAYAD
            // 
            this.textSAYAD.Location = new System.Drawing.Point(451, 70);
            this.textSAYAD.Name = "textSAYAD";
            this.textSAYAD.Size = new System.Drawing.Size(267, 22);
            this.textSAYAD.TabIndex = 37;
            // 
            // textAD
            // 
            this.textAD.Location = new System.Drawing.Point(451, 42);
            this.textAD.Name = "textAD";
            this.textAD.Size = new System.Drawing.Size(267, 22);
            this.textAD.TabIndex = 36;
            this.textAD.EditValueChanged += new System.EventHandler(this.textAD_EditValueChanged);
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(382, 182);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(61, 22);
            this.labelControl6.TabIndex = 35;
            this.labelControl6.Text = "ŞİFRE:";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(343, 152);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(100, 22);
            this.labelControl5.TabIndex = 34;
            this.labelControl5.Text = "HESAP NO:";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(355, 124);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(88, 22);
            this.labelControl4.TabIndex = 33;
            this.labelControl4.Text = "TELEFON:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(340, 98);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(105, 22);
            this.labelControl3.TabIndex = 32;
            this.labelControl3.Text = "TC KİMLİK:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(375, 70);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(70, 22);
            this.labelControl2.TabIndex = 31;
            this.labelControl2.Text = "SOYAD:";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(412, 42);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(33, 22);
            this.labelControl1.TabIndex = 30;
            this.labelControl1.Text = "AD:";
            // 
            // GÜNCELLE
            // 
            this.GÜNCELLE.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.GÜNCELLE.Appearance.Options.UseFont = true;
            this.GÜNCELLE.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.GÜNCELLE.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("GÜNCELLE.ImageOptions.Image")));
            this.GÜNCELLE.Location = new System.Drawing.Point(451, 247);
            this.GÜNCELLE.Name = "GÜNCELLE";
            this.GÜNCELLE.Size = new System.Drawing.Size(267, 31);
            this.GÜNCELLE.TabIndex = 44;
            this.GÜNCELLE.Text = "GÜNCELLE";
            this.GÜNCELLE.Click += new System.EventHandler(this.GÜNCELLE_Click);
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(263, 12);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(525, 18);
            this.labelControl7.TabIndex = 45;
            this.labelControl7.Text = "TC KİMLİK BİLGİLERİNİZİ GİREREK BİLGİLERİNİZİ GÖREBİLİRSİNİZ";
            // 
            // musteri_ayarlar_guncelle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelControl7);
            this.Controls.Add(this.GÜNCELLE);
            this.Controls.Add(this.BTNBİLGİGETİR);
            this.Controls.Add(this.textSIFRE);
            this.Controls.Add(this.maskedHESAPNO);
            this.Controls.Add(this.maskedTELEFON);
            this.Controls.Add(this.maskedTC);
            this.Controls.Add(this.textSAYAD);
            this.Controls.Add(this.textAD);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Name = "musteri_ayarlar_guncelle";
            this.Text = "BİLGİLERİ GÜNCELLE";
            this.Load += new System.EventHandler(this.musteri_ayarlar_guncelle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.textSIFRE.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSAYAD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton BTNBİLGİGETİR;
        private DevExpress.XtraEditors.TextEdit textSIFRE;
        private System.Windows.Forms.MaskedTextBox maskedHESAPNO;
        private System.Windows.Forms.MaskedTextBox maskedTELEFON;
        private System.Windows.Forms.MaskedTextBox maskedTC;
        private DevExpress.XtraEditors.TextEdit textSAYAD;
        private DevExpress.XtraEditors.TextEdit textAD;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.SimpleButton GÜNCELLE;
        private DevExpress.XtraEditors.LabelControl labelControl7;
    }
}
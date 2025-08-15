namespace BANKA1._0
{
    partial class yonetici_personel_ekle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(yonetici_personel_ekle));
            this.BTNKAYDET = new DevExpress.XtraEditors.SimpleButton();
            this.textSIFRE = new DevExpress.XtraEditors.TextEdit();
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
            this.textADRES = new DevExpress.XtraEditors.TextEdit();
            this.textMAİL = new DevExpress.XtraEditors.TextEdit();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl8 = new DevExpress.XtraEditors.LabelControl();
            this.textKULLANICIADI = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.textSIFRE.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSAYAD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textADRES.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textMAİL.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textKULLANICIADI.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // BTNKAYDET
            // 
            this.BTNKAYDET.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BTNKAYDET.Appearance.Options.UseFont = true;
            this.BTNKAYDET.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.BTNKAYDET.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BTNKAYDET.ImageOptions.Image")));
            this.BTNKAYDET.Location = new System.Drawing.Point(420, 243);
            this.BTNKAYDET.Name = "BTNKAYDET";
            this.BTNKAYDET.Size = new System.Drawing.Size(174, 39);
            this.BTNKAYDET.TabIndex = 30;
            this.BTNKAYDET.Text = "KAYDET";
            this.BTNKAYDET.Click += new System.EventHandler(this.BTNKAYDET_Click);
            // 
            // textSIFRE
            // 
            this.textSIFRE.Location = new System.Drawing.Point(420, 159);
            this.textSIFRE.Name = "textSIFRE";
            this.textSIFRE.Size = new System.Drawing.Size(174, 22);
            this.textSIFRE.TabIndex = 26;
            // 
            // maskedTELEFON
            // 
            this.maskedTELEFON.Location = new System.Drawing.Point(420, 103);
            this.maskedTELEFON.Mask = "(999) 000-0000";
            this.maskedTELEFON.Name = "maskedTELEFON";
            this.maskedTELEFON.Size = new System.Drawing.Size(174, 22);
            this.maskedTELEFON.TabIndex = 25;
            this.maskedTELEFON.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.maskedTELEFON_MaskInputRejected);
            // 
            // maskedTC
            // 
            this.maskedTC.Location = new System.Drawing.Point(420, 75);
            this.maskedTC.Mask = "00000000000";
            this.maskedTC.Name = "maskedTC";
            this.maskedTC.Size = new System.Drawing.Size(174, 22);
            this.maskedTC.TabIndex = 24;
            this.maskedTC.ValidatingType = typeof(int);
            // 
            // textSAYAD
            // 
            this.textSAYAD.Location = new System.Drawing.Point(420, 47);
            this.textSAYAD.Name = "textSAYAD";
            this.textSAYAD.Size = new System.Drawing.Size(174, 22);
            this.textSAYAD.TabIndex = 23;
            // 
            // textAD
            // 
            this.textAD.Location = new System.Drawing.Point(420, 19);
            this.textAD.Name = "textAD";
            this.textAD.Size = new System.Drawing.Size(174, 22);
            this.textAD.TabIndex = 22;
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(349, 157);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(61, 22);
            this.labelControl6.TabIndex = 21;
            this.labelControl6.Text = "ŞİFRE:";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(261, 129);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(149, 22);
            this.labelControl5.TabIndex = 20;
            this.labelControl5.Text = "KULLANICI ADI:";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(324, 101);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(88, 22);
            this.labelControl4.TabIndex = 19;
            this.labelControl4.Text = "TELEFON:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(309, 75);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(105, 22);
            this.labelControl3.TabIndex = 18;
            this.labelControl3.Text = "TC KİMLİK:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(344, 47);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(70, 22);
            this.labelControl2.TabIndex = 17;
            this.labelControl2.Text = "SOYAD:";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(381, 19);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(33, 22);
            this.labelControl1.TabIndex = 16;
            this.labelControl1.Text = "AD:";
            // 
            // textADRES
            // 
            this.textADRES.Location = new System.Drawing.Point(420, 215);
            this.textADRES.Name = "textADRES";
            this.textADRES.Size = new System.Drawing.Size(174, 22);
            this.textADRES.TabIndex = 28;
            // 
            // textMAİL
            // 
            this.textMAİL.Location = new System.Drawing.Point(420, 187);
            this.textMAİL.Name = "textMAİL";
            this.textMAİL.Size = new System.Drawing.Size(174, 22);
            this.textMAİL.TabIndex = 27;
            // 
            // labelControl7
            // 
            this.labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl7.Appearance.Options.UseFont = true;
            this.labelControl7.Location = new System.Drawing.Point(344, 215);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(68, 22);
            this.labelControl7.TabIndex = 30;
            this.labelControl7.Text = "ADRES:";
            // 
            // labelControl8
            // 
            this.labelControl8.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl8.Appearance.Options.UseFont = true;
            this.labelControl8.Location = new System.Drawing.Point(356, 187);
            this.labelControl8.Name = "labelControl8";
            this.labelControl8.Size = new System.Drawing.Size(54, 22);
            this.labelControl8.TabIndex = 29;
            this.labelControl8.Text = "MAİL:";
            // 
            // textKULLANICIADI
            // 
            this.textKULLANICIADI.Location = new System.Drawing.Point(420, 131);
            this.textKULLANICIADI.Name = "textKULLANICIADI";
            this.textKULLANICIADI.Size = new System.Drawing.Size(174, 22);
            this.textKULLANICIADI.TabIndex = 25;
            // 
            // yonetici_personel_ekle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textKULLANICIADI);
            this.Controls.Add(this.textADRES);
            this.Controls.Add(this.textMAİL);
            this.Controls.Add(this.labelControl7);
            this.Controls.Add(this.labelControl8);
            this.Controls.Add(this.BTNKAYDET);
            this.Controls.Add(this.textSIFRE);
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
            this.Name = "yonetici_personel_ekle";
            this.Text = "PERSONEL EKLE";
            this.Load += new System.EventHandler(this.yonetici_personel_ekle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.textSIFRE.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSAYAD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textADRES.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textMAİL.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textKULLANICIADI.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton BTNKAYDET;
        private DevExpress.XtraEditors.TextEdit textSIFRE;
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
        private DevExpress.XtraEditors.TextEdit textADRES;
        private DevExpress.XtraEditors.TextEdit textMAİL;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.LabelControl labelControl8;
        private DevExpress.XtraEditors.TextEdit textKULLANICIADI;
    }
}
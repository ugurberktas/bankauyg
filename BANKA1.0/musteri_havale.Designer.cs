namespace BANKA1._0
{
    partial class musteri_havale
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(musteri_havale));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.labelBAKIYE = new System.Windows.Forms.Label();
            this.maskedHESAP = new System.Windows.Forms.MaskedTextBox();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.GÖNDER = new DevExpress.XtraEditors.SimpleButton();
            this.textTUTAR = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.textAD = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.textIBAN = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textTUTAR.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textIBAN.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.labelBAKIYE);
            this.groupBox1.Controls.Add(this.maskedHESAP);
            this.groupBox1.Controls.Add(this.labelControl4);
            this.groupBox1.Controls.Add(this.GÖNDER);
            this.groupBox1.Controls.Add(this.textTUTAR);
            this.groupBox1.Controls.Add(this.labelControl3);
            this.groupBox1.Controls.Add(this.textAD);
            this.groupBox1.Controls.Add(this.labelControl2);
            this.groupBox1.Controls.Add(this.textIBAN);
            this.groupBox1.Controls.Add(this.labelControl1);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(145, 30);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(442, 262);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "HAVALE";
            // 
            // labelBAKIYE
            // 
            this.labelBAKIYE.AutoSize = true;
            this.labelBAKIYE.Location = new System.Drawing.Point(93, 218);
            this.labelBAKIYE.Name = "labelBAKIYE";
            this.labelBAKIYE.Size = new System.Drawing.Size(59, 20);
            this.labelBAKIYE.TabIndex = 1;
            this.labelBAKIYE.Text = "label1";
            // 
            // maskedHESAP
            // 
            this.maskedHESAP.Location = new System.Drawing.Point(97, 36);
            this.maskedHESAP.Mask = "000000";
            this.maskedHESAP.Name = "maskedHESAP";
            this.maskedHESAP.Size = new System.Drawing.Size(296, 27);
            this.maskedHESAP.TabIndex = 8;
            this.maskedHESAP.ValidatingType = typeof(int);
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.LineVisible = true;
            this.labelControl4.Location = new System.Drawing.Point(8, 40);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(83, 18);
            this.labelControl4.TabIndex = 7;
            this.labelControl4.Text = "HESAP NO:";
            // 
            // GÖNDER
            // 
            this.GÖNDER.Appearance.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.GÖNDER.Appearance.Options.UseFont = true;
            this.GÖNDER.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("GÖNDER.ImageOptions.Image")));
            this.GÖNDER.Location = new System.Drawing.Point(97, 169);
            this.GÖNDER.Name = "GÖNDER";
            this.GÖNDER.Size = new System.Drawing.Size(125, 29);
            this.GÖNDER.TabIndex = 6;
            this.GÖNDER.Text = "GÖNDER";
            this.GÖNDER.Click += new System.EventHandler(this.GÖNDER_Click);
            // 
            // textTUTAR
            // 
            this.textTUTAR.Location = new System.Drawing.Point(97, 130);
            this.textTUTAR.Name = "textTUTAR";
            this.textTUTAR.Size = new System.Drawing.Size(125, 22);
            this.textTUTAR.TabIndex = 5;
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.LineVisible = true;
            this.labelControl3.Location = new System.Drawing.Point(36, 131);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(55, 18);
            this.labelControl3.TabIndex = 4;
            this.labelControl3.Text = "TUTAR:";
            // 
            // textAD
            // 
            this.textAD.Location = new System.Drawing.Point(97, 102);
            this.textAD.Name = "textAD";
            this.textAD.Size = new System.Drawing.Size(125, 22);
            this.textAD.TabIndex = 3;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.LineVisible = true;
            this.labelControl2.Location = new System.Drawing.Point(17, 102);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(73, 18);
            this.labelControl2.TabIndex = 2;
            this.labelControl2.Text = "ALICI AD:";
            // 
            // textIBAN
            // 
            this.textIBAN.Location = new System.Drawing.Point(97, 74);
            this.textIBAN.Name = "textIBAN";
            this.textIBAN.Size = new System.Drawing.Size(296, 22);
            this.textIBAN.TabIndex = 1;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.LineVisible = true;
            this.labelControl1.Location = new System.Drawing.Point(0, 75);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(91, 18);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "ALICI IBAN:";
            // 
            // musteri_havale
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "musteri_havale";
            this.Text = "HAVALE";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textTUTAR.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textIBAN.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.MaskedTextBox maskedHESAP;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.SimpleButton GÖNDER;
        private DevExpress.XtraEditors.TextEdit textTUTAR;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit textAD;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit textIBAN;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private System.Windows.Forms.Label labelBAKIYE;
    }
}
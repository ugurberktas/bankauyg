namespace BANKA1._0
{
    partial class musteri_ayarlar_hesapsil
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(musteri_ayarlar_hesapsil));
            this.textKULLANICI = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.textSIFRE = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.textKULLANICI.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSIFRE.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // textKULLANICI
            // 
            this.textKULLANICI.Location = new System.Drawing.Point(433, 79);
            this.textKULLANICI.Name = "textKULLANICI";
            this.textKULLANICI.Size = new System.Drawing.Size(181, 22);
            this.textKULLANICI.TabIndex = 33;
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.AppearanceHovered.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(344, 80);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(83, 18);
            this.labelControl3.TabIndex = 32;
            this.labelControl3.Text = "HESAP NO:";
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(433, 146);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(181, 33);
            this.simpleButton1.TabIndex = 31;
            this.simpleButton1.Text = "HESABINI SİL";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // textSIFRE
            // 
            this.textSIFRE.Location = new System.Drawing.Point(433, 107);
            this.textSIFRE.Name = "textSIFRE";
            this.textSIFRE.Size = new System.Drawing.Size(181, 22);
            this.textSIFRE.TabIndex = 30;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.AppearanceHovered.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.AppearanceHovered.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(376, 108);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(51, 18);
            this.labelControl4.TabIndex = 29;
            this.labelControl4.Text = "ŞİFRE:";
            // 
            // musteri_ayarlar_hesapsil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textKULLANICI);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.textSIFRE);
            this.Controls.Add(this.labelControl4);
            this.Name = "musteri_ayarlar_hesapsil";
            this.Text = "HESAP SİL";
            this.Load += new System.EventHandler(this.musteri_ayarlar_hesapsil_Load);
            ((System.ComponentModel.ISupportInitialize)(this.textKULLANICI.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSIFRE.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit textKULLANICI;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.TextEdit textSIFRE;
        private DevExpress.XtraEditors.LabelControl labelControl4;
    }
}
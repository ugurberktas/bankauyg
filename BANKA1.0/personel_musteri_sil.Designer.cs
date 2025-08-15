namespace BANKA1._0
{
    partial class personel_musteri_sil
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(personel_musteri_sil));
            this.BTNKAYDET = new DevExpress.XtraEditors.SimpleButton();
            this.maskedHESAPNO = new System.Windows.Forms.MaskedTextBox();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.SuspendLayout();
            // 
            // BTNKAYDET
            // 
            this.BTNKAYDET.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BTNKAYDET.Appearance.Options.UseFont = true;
            this.BTNKAYDET.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.BTNKAYDET.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BTNKAYDET.ImageOptions.Image")));
            this.BTNKAYDET.Location = new System.Drawing.Point(362, 176);
            this.BTNKAYDET.Name = "BTNKAYDET";
            this.BTNKAYDET.Size = new System.Drawing.Size(159, 39);
            this.BTNKAYDET.TabIndex = 28;
            this.BTNKAYDET.Text = "SİL";
            this.BTNKAYDET.Click += new System.EventHandler(this.BTNKAYDET_Click);
            // 
            // maskedHESAPNO
            // 
            this.maskedHESAPNO.Location = new System.Drawing.Point(362, 136);
            this.maskedHESAPNO.Mask = "000000";
            this.maskedHESAPNO.Name = "maskedHESAPNO";
            this.maskedHESAPNO.Size = new System.Drawing.Size(159, 22);
            this.maskedHESAPNO.TabIndex = 26;
            this.maskedHESAPNO.ValidatingType = typeof(int);
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(254, 134);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(100, 22);
            this.labelControl5.TabIndex = 20;
            this.labelControl5.Text = "HESAP NO:";
            // 
            // personel_musteri_sil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BTNKAYDET);
            this.Controls.Add(this.maskedHESAPNO);
            this.Controls.Add(this.labelControl5);
            this.Name = "personel_musteri_sil";
            this.Text = "MÜŞTERİ SİL";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton BTNKAYDET;
        private System.Windows.Forms.MaskedTextBox maskedHESAPNO;
        private DevExpress.XtraEditors.LabelControl labelControl5;
    }
}
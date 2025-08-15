namespace BANKA1._0
{
    partial class yonetici_ayarlar_sifre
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(yonetici_ayarlar_sifre));
            this.güncelle = new DevExpress.XtraEditors.SimpleButton();
            this.bilgilerigetir = new DevExpress.XtraEditors.SimpleButton();
            this.textsıfre = new DevExpress.XtraEditors.TextEdit();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.textkullanıcı = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.textsıfre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textkullanıcı.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // güncelle
            // 
            this.güncelle.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.güncelle.Appearance.Options.UseFont = true;
            this.güncelle.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.güncelle.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("güncelle.ImageOptions.Image")));
            this.güncelle.Location = new System.Drawing.Point(353, 186);
            this.güncelle.Name = "güncelle";
            this.güncelle.Size = new System.Drawing.Size(218, 39);
            this.güncelle.TabIndex = 58;
            this.güncelle.Text = "GÜNCELLE";
            this.güncelle.Click += new System.EventHandler(this.güncelle_Click);
            // 
            // bilgilerigetir
            // 
            this.bilgilerigetir.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.bilgilerigetir.Appearance.Options.UseFont = true;
            this.bilgilerigetir.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.bilgilerigetir.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("bilgilerigetir.ImageOptions.Image")));
            this.bilgilerigetir.Location = new System.Drawing.Point(353, 141);
            this.bilgilerigetir.Name = "bilgilerigetir";
            this.bilgilerigetir.Size = new System.Drawing.Size(218, 39);
            this.bilgilerigetir.TabIndex = 57;
            this.bilgilerigetir.Text = "BİLGİLERİ GETİR";
            this.bilgilerigetir.Click += new System.EventHandler(this.bilgilerigetir_Click);
            // 
            // textsıfre
            // 
            this.textsıfre.Location = new System.Drawing.Point(353, 104);
            this.textsıfre.Name = "textsıfre";
            this.textsıfre.Size = new System.Drawing.Size(218, 22);
            this.textsıfre.TabIndex = 56;
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(284, 104);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(61, 22);
            this.labelControl6.TabIndex = 50;
            this.labelControl6.Text = "ŞİFRE:";
            // 
            // textkullanıcı
            // 
            this.textkullanıcı.Location = new System.Drawing.Point(353, 76);
            this.textkullanıcı.Name = "textkullanıcı";
            this.textkullanıcı.Size = new System.Drawing.Size(218, 22);
            this.textkullanıcı.TabIndex = 61;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(196, 74);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(149, 22);
            this.labelControl1.TabIndex = 60;
            this.labelControl1.Text = "KULLANICI ADI:";
            // 
            // yonetici_ayarlar_sifre
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textkullanıcı);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.güncelle);
            this.Controls.Add(this.bilgilerigetir);
            this.Controls.Add(this.textsıfre);
            this.Controls.Add(this.labelControl6);
            this.Name = "yonetici_ayarlar_sifre";
            this.Text = "yonetici_ayarlar_sifre";
            this.Load += new System.EventHandler(this.yonetici_ayarlar_sifre_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.textsıfre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textkullanıcı.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton güncelle;
        private DevExpress.XtraEditors.SimpleButton bilgilerigetir;
        private DevExpress.XtraEditors.TextEdit textsıfre;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.TextEdit textkullanıcı;
        private DevExpress.XtraEditors.LabelControl labelControl1;
    }
}
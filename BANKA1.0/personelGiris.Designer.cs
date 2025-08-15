namespace BANKA1._0
{
    partial class personelGiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(personelGiris));
            this.girisYap_personel = new DevExpress.XtraEditors.SimpleButton();
            this.sıfre_personel = new DevExpress.XtraEditors.TextEdit();
            this.kullanıcıAdı_personel = new DevExpress.XtraEditors.TextEdit();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.pictureEdit1 = new DevExpress.XtraEditors.PictureEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.sıfre_personel.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kullanıcıAdı_personel.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEdit1.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // girisYap_personel
            // 
            this.girisYap_personel.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.girisYap_personel.Appearance.Options.UseFont = true;
            this.girisYap_personel.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("girisYap_personel.ImageOptions.Image")));
            this.girisYap_personel.Location = new System.Drawing.Point(469, 253);
            this.girisYap_personel.Name = "girisYap_personel";
            this.girisYap_personel.Size = new System.Drawing.Size(169, 48);
            this.girisYap_personel.TabIndex = 35;
            this.girisYap_personel.Text = "GİRİŞ YAP";
            this.girisYap_personel.Click += new System.EventHandler(this.girisYap_personel_Click);
            // 
            // sıfre_personel
            // 
            this.sıfre_personel.Location = new System.Drawing.Point(469, 212);
            this.sıfre_personel.Name = "sıfre_personel";
            this.sıfre_personel.Properties.UseSystemPasswordChar = true;
            this.sıfre_personel.Size = new System.Drawing.Size(169, 22);
            this.sıfre_personel.TabIndex = 34;
            // 
            // kullanıcıAdı_personel
            // 
            this.kullanıcıAdı_personel.Location = new System.Drawing.Point(469, 156);
            this.kullanıcıAdı_personel.Name = "kullanıcıAdı_personel";
            this.kullanıcıAdı_personel.Size = new System.Drawing.Size(169, 22);
            this.kullanıcıAdı_personel.TabIndex = 33;
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(322, 155);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(141, 21);
            this.labelControl3.TabIndex = 32;
            this.labelControl3.Text = "KULLANICI ADI:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(406, 211);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(57, 21);
            this.labelControl2.TabIndex = 31;
            this.labelControl2.Text = "ŞİFRE:";
            // 
            // pictureEdit1
            // 
            this.pictureEdit1.EditValue = ((object)(resources.GetObject("pictureEdit1.EditValue")));
            this.pictureEdit1.Location = new System.Drawing.Point(1, 12);
            this.pictureEdit1.Name = "pictureEdit1";
            this.pictureEdit1.Properties.Appearance.BackColor = System.Drawing.Color.SeaGreen;
            this.pictureEdit1.Properties.Appearance.Options.UseBackColor = true;
            this.pictureEdit1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pictureEdit1.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.Auto;
            this.pictureEdit1.Properties.ZoomAcceleration = 70D;
            this.pictureEdit1.Properties.ZoomPercent = 55D;
            this.pictureEdit1.Size = new System.Drawing.Size(218, 207);
            this.pictureEdit1.TabIndex = 30;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(273, 84);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(445, 24);
            this.labelControl1.TabIndex = 29;
            this.labelControl1.Text = "PERSONEL GİRİŞ EKRANINA HOŞ GELDİNİZ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(733, 388);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(55, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 36;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // personelGiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.girisYap_personel);
            this.Controls.Add(this.sıfre_personel);
            this.Controls.Add(this.kullanıcıAdı_personel);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.pictureEdit1);
            this.Controls.Add(this.labelControl1);
            this.Name = "personelGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PERSONEL GİRİŞ";
            this.Load += new System.EventHandler(this.personelGiris_Load);
            ((System.ComponentModel.ISupportInitialize)(this.sıfre_personel.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kullanıcıAdı_personel.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureEdit1.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton girisYap_personel;
        private DevExpress.XtraEditors.TextEdit sıfre_personel;
        private DevExpress.XtraEditors.TextEdit kullanıcıAdı_personel;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.PictureEdit pictureEdit1;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
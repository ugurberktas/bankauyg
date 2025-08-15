namespace BANKA1._0
{
    partial class Musteri_kayıt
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Musteri_kayıt));
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.textAD = new DevExpress.XtraEditors.TextEdit();
            this.textSAYAD = new DevExpress.XtraEditors.TextEdit();
            this.maskedTC = new System.Windows.Forms.MaskedTextBox();
            this.maskedTELEFON = new System.Windows.Forms.MaskedTextBox();
            this.maskedHESAPNO = new System.Windows.Forms.MaskedTextBox();
            this.textSIFRE = new DevExpress.XtraEditors.TextEdit();
            this.BTNKAYDET = new DevExpress.XtraEditors.SimpleButton();
            this.BTNHESAP = new DevExpress.XtraEditors.SimpleButton();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSAYAD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSIFRE.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(159, 39);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(33, 22);
            this.labelControl1.TabIndex = 0;
            this.labelControl1.Text = "AD:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(122, 67);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(70, 22);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "SOYAD:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(87, 95);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(105, 22);
            this.labelControl3.TabIndex = 2;
            this.labelControl3.Text = "TC KİMLİK:";
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(102, 121);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(88, 22);
            this.labelControl4.TabIndex = 3;
            this.labelControl4.Text = "TELEFON:";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(90, 149);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(100, 22);
            this.labelControl5.TabIndex = 4;
            this.labelControl5.Text = "HESAP NO:";
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(129, 177);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(61, 22);
            this.labelControl6.TabIndex = 5;
            this.labelControl6.Text = "ŞİFRE:";
            // 
            // textAD
            // 
            this.textAD.Location = new System.Drawing.Point(198, 39);
            this.textAD.Name = "textAD";
            this.textAD.Size = new System.Drawing.Size(159, 22);
            this.textAD.TabIndex = 6;
            // 
            // textSAYAD
            // 
            this.textSAYAD.Location = new System.Drawing.Point(198, 67);
            this.textSAYAD.Name = "textSAYAD";
            this.textSAYAD.Size = new System.Drawing.Size(159, 22);
            this.textSAYAD.TabIndex = 7;
            // 
            // maskedTC
            // 
            this.maskedTC.Location = new System.Drawing.Point(198, 95);
            this.maskedTC.Mask = "00000000000";
            this.maskedTC.Name = "maskedTC";
            this.maskedTC.Size = new System.Drawing.Size(159, 22);
            this.maskedTC.TabIndex = 8;
            this.maskedTC.ValidatingType = typeof(int);
            // 
            // maskedTELEFON
            // 
            this.maskedTELEFON.Location = new System.Drawing.Point(198, 123);
            this.maskedTELEFON.Mask = "(999) 000-0000";
            this.maskedTELEFON.Name = "maskedTELEFON";
            this.maskedTELEFON.Size = new System.Drawing.Size(159, 22);
            this.maskedTELEFON.TabIndex = 9;
            // 
            // maskedHESAPNO
            // 
            this.maskedHESAPNO.Enabled = false;
            this.maskedHESAPNO.Location = new System.Drawing.Point(198, 151);
            this.maskedHESAPNO.Mask = "000000";
            this.maskedHESAPNO.Name = "maskedHESAPNO";
            this.maskedHESAPNO.Size = new System.Drawing.Size(159, 22);
            this.maskedHESAPNO.TabIndex = 10;
            this.maskedHESAPNO.ValidatingType = typeof(int);
            // 
            // textSIFRE
            // 
            this.textSIFRE.Location = new System.Drawing.Point(198, 179);
            this.textSIFRE.Name = "textSIFRE";
            this.textSIFRE.Size = new System.Drawing.Size(159, 22);
            this.textSIFRE.TabIndex = 11;
            // 
            // BTNKAYDET
            // 
            this.BTNKAYDET.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BTNKAYDET.Appearance.Options.UseFont = true;
            this.BTNKAYDET.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.BTNKAYDET.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("BTNKAYDET.ImageOptions.Image")));
            this.BTNKAYDET.Location = new System.Drawing.Point(198, 207);
            this.BTNKAYDET.Name = "BTNKAYDET";
            this.BTNKAYDET.Size = new System.Drawing.Size(159, 39);
            this.BTNKAYDET.TabIndex = 12;
            this.BTNKAYDET.Text = "KAYIT OL";
            this.BTNKAYDET.Click += new System.EventHandler(this.BTNKAYDET_Click);
            // 
            // BTNHESAP
            // 
            this.BTNHESAP.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BTNHESAP.Appearance.Options.UseFont = true;
            this.BTNHESAP.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.BTNHESAP.Location = new System.Drawing.Point(363, 151);
            this.BTNHESAP.Name = "BTNHESAP";
            this.BTNHESAP.Size = new System.Drawing.Size(22, 24);
            this.BTNHESAP.TabIndex = 13;
            this.BTNHESAP.Text = "...";
            this.BTNHESAP.Click += new System.EventHandler(this.BTNHESAP_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.2F, System.Drawing.FontStyle.Bold);
            this.linkLabel1.Location = new System.Drawing.Point(257, 249);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(110, 17);
            this.linkLabel1.TabIndex = 15;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "GİRİŞ EKRANI";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // Musteri_kayıt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.BTNHESAP);
            this.Controls.Add(this.BTNKAYDET);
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
            this.Name = "Musteri_kayıt";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Musteri_kayıt";
            this.Load += new System.EventHandler(this.Musteri_kayıt_Load);
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSAYAD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSIFRE.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.TextEdit textAD;
        private DevExpress.XtraEditors.TextEdit textSAYAD;
        private System.Windows.Forms.MaskedTextBox maskedTC;
        private System.Windows.Forms.MaskedTextBox maskedTELEFON;
        private System.Windows.Forms.MaskedTextBox maskedHESAPNO;
        private DevExpress.XtraEditors.TextEdit textSIFRE;
        private DevExpress.XtraEditors.SimpleButton BTNKAYDET;
        private DevExpress.XtraEditors.SimpleButton BTNHESAP;
        private System.Windows.Forms.LinkLabel linkLabel1;
    }
}
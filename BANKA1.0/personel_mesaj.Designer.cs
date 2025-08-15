namespace BANKA1._0
{
    partial class personel_mesaj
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(personel_mesaj));
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.GONDER = new DevExpress.XtraEditors.SimpleButton();
            this.comboALICI = new DevExpress.XtraEditors.ComboBoxEdit();
            this.richMESAJ = new System.Windows.Forms.RichTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.comboALICI.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(258, 39);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(55, 21);
            this.labelControl3.TabIndex = 11;
            this.labelControl3.Text = "ALICI:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(250, 66);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(63, 21);
            this.labelControl2.TabIndex = 10;
            this.labelControl2.Text = "MESAJ:";
            // 
            // GONDER
            // 
            this.GONDER.Appearance.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.GONDER.Appearance.Options.UseFont = true;
            this.GONDER.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("GONDER.ImageOptions.Image")));
            this.GONDER.Location = new System.Drawing.Point(360, 170);
            this.GONDER.Name = "GONDER";
            this.GONDER.Size = new System.Drawing.Size(187, 38);
            this.GONDER.TabIndex = 9;
            this.GONDER.Text = "GÖNDER";
            this.GONDER.Click += new System.EventHandler(this.GONDER_Click);
            // 
            // comboALICI
            // 
            this.comboALICI.EditValue = "";
            this.comboALICI.Location = new System.Drawing.Point(319, 38);
            this.comboALICI.Name = "comboALICI";
            this.comboALICI.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboALICI.Properties.Items.AddRange(new object[] {
            "MÜŞTERİLER"});
            this.comboALICI.Size = new System.Drawing.Size(246, 22);
            this.comboALICI.TabIndex = 8;
            // 
            // richMESAJ
            // 
            this.richMESAJ.Location = new System.Drawing.Point(319, 66);
            this.richMESAJ.Name = "richMESAJ";
            this.richMESAJ.Size = new System.Drawing.Size(246, 96);
            this.richMESAJ.TabIndex = 7;
            this.richMESAJ.Text = "";
            // 
            // personel_mesaj
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.GONDER);
            this.Controls.Add(this.comboALICI);
            this.Controls.Add(this.richMESAJ);
            this.Name = "personel_mesaj";
            this.Text = "İLETİŞİM";
            this.Load += new System.EventHandler(this.personel_mesaj_Load);
            ((System.ComponentModel.ISupportInitialize)(this.comboALICI.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.SimpleButton GONDER;
        private DevExpress.XtraEditors.ComboBoxEdit comboALICI;
        private System.Windows.Forms.RichTextBox richMESAJ;
    }
}
namespace BANKA1._0
{
    partial class musteri_fatura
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(musteri_fatura));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ÖDEME = new DevExpress.XtraEditors.SimpleButton();
            this.maskedABONE = new System.Windows.Forms.MaskedTextBox();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.comboFATURA = new DevExpress.XtraEditors.ComboBoxEdit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comboFATURA.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ÖDEME);
            this.groupBox1.Controls.Add(this.maskedABONE);
            this.groupBox1.Controls.Add(this.labelControl2);
            this.groupBox1.Controls.Add(this.labelControl1);
            this.groupBox1.Controls.Add(this.comboFATURA);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(323, 31);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(356, 210);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "FATURA ÖDEME";
            // 
            // ÖDEME
            // 
            this.ÖDEME.Appearance.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.ÖDEME.Appearance.Options.UseFont = true;
            this.ÖDEME.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("ÖDEME.ImageOptions.Image")));
            this.ÖDEME.Location = new System.Drawing.Point(174, 143);
            this.ÖDEME.Name = "ÖDEME";
            this.ÖDEME.Size = new System.Drawing.Size(139, 34);
            this.ÖDEME.TabIndex = 5;
            this.ÖDEME.Text = "ÖDEME YAP";
            this.ÖDEME.Click += new System.EventHandler(this.ÖDEME_Click);
            // 
            // maskedABONE
            // 
            this.maskedABONE.Location = new System.Drawing.Point(174, 97);
            this.maskedABONE.Mask = "000000";
            this.maskedABONE.Name = "maskedABONE";
            this.maskedABONE.Size = new System.Drawing.Size(139, 27);
            this.maskedABONE.TabIndex = 4;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(32, 45);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(128, 21);
            this.labelControl2.TabIndex = 3;
            this.labelControl2.Text = "FATURA TÜRÜ:";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(63, 99);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(97, 21);
            this.labelControl1.TabIndex = 2;
            this.labelControl1.Text = "ABONE NO:";
            // 
            // comboFATURA
            // 
            this.comboFATURA.Location = new System.Drawing.Point(174, 46);
            this.comboFATURA.Name = "comboFATURA";
            this.comboFATURA.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboFATURA.Properties.Items.AddRange(new object[] {
            "ELEKTRİK ",
            "DOĞALGAZ ",
            "SU"});
            this.comboFATURA.Size = new System.Drawing.Size(139, 22);
            this.comboFATURA.TabIndex = 0;
            // 
            // musteri_fatura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "musteri_fatura";
            this.Text = "FATURA ÖDEME";
            this.Load += new System.EventHandler(this.musteri_fatura_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.comboFATURA.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private DevExpress.XtraEditors.SimpleButton ÖDEME;
        private System.Windows.Forms.MaskedTextBox maskedABONE;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.ComboBoxEdit comboFATURA;
    }
}
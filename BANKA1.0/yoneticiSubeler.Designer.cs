namespace BANKA1._0
{
    partial class yoneticiSubeler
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(yoneticiSubeler));
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.textMUDUR = new DevExpress.XtraEditors.TextEdit();
            this.textIL = new DevExpress.XtraEditors.TextEdit();
            this.textSUBEAD = new DevExpress.XtraEditors.TextEdit();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.maskedKOD = new System.Windows.Forms.MaskedTextBox();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.maskedTELEFON = new System.Windows.Forms.MaskedTextBox();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.BTNHESAP = new DevExpress.XtraEditors.SimpleButton();
            this.maskedTARİH = new DevExpress.XtraEditors.DateEdit();
            ((System.ComponentModel.ISupportInitialize)(this.textMUDUR.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textIL.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSUBEAD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedTARİH.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedTARİH.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(559, 187);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(166, 29);
            this.simpleButton1.TabIndex = 25;
            this.simpleButton1.Text = "ŞUBE EKLE";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // textMUDUR
            // 
            this.textMUDUR.Location = new System.Drawing.Point(559, 131);
            this.textMUDUR.Name = "textMUDUR";
            this.textMUDUR.Size = new System.Drawing.Size(166, 22);
            this.textMUDUR.TabIndex = 23;
            // 
            // textIL
            // 
            this.textIL.Location = new System.Drawing.Point(559, 74);
            this.textIL.Name = "textIL";
            this.textIL.Size = new System.Drawing.Size(166, 22);
            this.textIL.TabIndex = 22;
            // 
            // textSUBEAD
            // 
            this.textSUBEAD.Location = new System.Drawing.Point(559, 18);
            this.textSUBEAD.Name = "textSUBEAD";
            this.textSUBEAD.Size = new System.Drawing.Size(166, 22);
            this.textSUBEAD.TabIndex = 20;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl4.Appearance.Options.UseFont = true;
            this.labelControl4.Location = new System.Drawing.Point(478, 130);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(72, 21);
            this.labelControl4.TabIndex = 18;
            this.labelControl4.Text = "MÜDÜR:";
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(527, 70);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(24, 21);
            this.labelControl3.TabIndex = 17;
            this.labelControl3.Text = "İL:";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(416, 159);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(134, 21);
            this.labelControl2.TabIndex = 16;
            this.labelControl2.Text = "AÇILIŞ TARİHİ:";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(462, 19);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(90, 21);
            this.labelControl1.TabIndex = 15;
            this.labelControl1.Text = "ŞUBE ADI:";
            // 
            // maskedKOD
            // 
            this.maskedKOD.Enabled = false;
            this.maskedKOD.Location = new System.Drawing.Point(559, 46);
            this.maskedKOD.Mask = "000000";
            this.maskedKOD.Name = "maskedKOD";
            this.maskedKOD.Size = new System.Drawing.Size(166, 22);
            this.maskedKOD.TabIndex = 32;
            this.maskedKOD.ValidatingType = typeof(int);
            this.maskedKOD.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.maskedTC_MaskInputRejected);
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(439, 46);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(113, 22);
            this.labelControl5.TabIndex = 31;
            this.labelControl5.Text = "ŞUBE KODU:";
            this.labelControl5.Click += new System.EventHandler(this.labelControl5_Click);
            // 
            // maskedTELEFON
            // 
            this.maskedTELEFON.Location = new System.Drawing.Point(559, 102);
            this.maskedTELEFON.Mask = "(999) 000-0000";
            this.maskedTELEFON.Name = "maskedTELEFON";
            this.maskedTELEFON.Size = new System.Drawing.Size(166, 22);
            this.maskedTELEFON.TabIndex = 34;
            // 
            // labelControl6
            // 
            this.labelControl6.Appearance.Font = new System.Drawing.Font("Tahoma", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl6.Appearance.Options.UseFont = true;
            this.labelControl6.Location = new System.Drawing.Point(462, 97);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(88, 22);
            this.labelControl6.TabIndex = 33;
            this.labelControl6.Text = "TELEFON:";
            // 
            // BTNHESAP
            // 
            this.BTNHESAP.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.BTNHESAP.Appearance.Options.UseFont = true;
            this.BTNHESAP.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.Style3D;
            this.BTNHESAP.Location = new System.Drawing.Point(731, 46);
            this.BTNHESAP.Name = "BTNHESAP";
            this.BTNHESAP.Size = new System.Drawing.Size(22, 24);
            this.BTNHESAP.TabIndex = 35;
            this.BTNHESAP.Text = "...";
            this.BTNHESAP.Click += new System.EventHandler(this.BTNHESAP_Click);
            // 
            // maskedTARİH
            // 
            this.maskedTARİH.EditValue = null;
            this.maskedTARİH.Location = new System.Drawing.Point(559, 160);
            this.maskedTARİH.Name = "maskedTARİH";
            this.maskedTARİH.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.maskedTARİH.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.maskedTARİH.Size = new System.Drawing.Size(166, 22);
            this.maskedTARİH.TabIndex = 36;
            // 
            // yoneticiSubeler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(1072, 594);
            this.Controls.Add(this.maskedTARİH);
            this.Controls.Add(this.BTNHESAP);
            this.Controls.Add(this.maskedTELEFON);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.maskedKOD);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.textMUDUR);
            this.Controls.Add(this.textIL);
            this.Controls.Add(this.textSUBEAD);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Name = "yoneticiSubeler";
            this.Text = "ŞUBE EKLE";
            this.Load += new System.EventHandler(this.yoneticiSubeler_Load);
            ((System.ComponentModel.ISupportInitialize)(this.textMUDUR.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textIL.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textSUBEAD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedTARİH.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedTARİH.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.TextEdit textMUDUR;
        private DevExpress.XtraEditors.TextEdit textIL;
        private DevExpress.XtraEditors.TextEdit textSUBEAD;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private System.Windows.Forms.MaskedTextBox maskedKOD;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private System.Windows.Forms.MaskedTextBox maskedTELEFON;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.SimpleButton BTNHESAP;
        private DevExpress.XtraEditors.DateEdit maskedTARİH;
    }
}
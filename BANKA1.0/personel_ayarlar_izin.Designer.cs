namespace BANKA1._0
{
    partial class personel_ayarlar_izin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(personel_ayarlar_izin));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.maskedBITIS = new DevExpress.XtraEditors.DateEdit();
            this.maskedBASLANGIC = new DevExpress.XtraEditors.DateEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.KAYDET = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.textAD = new DevExpress.XtraEditors.TextEdit();
            this.tBLPERSONELİZİNBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bANKADataSet3 = new BANKA1._0.BANKADataSet3();
            this.tBLPERSONELİZİNTableAdapter = new BANKA1._0.BANKADataSet3TableAdapters.TBLPERSONELİZİNTableAdapter();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maskedBITIS.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedBITIS.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedBASLANGIC.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedBASLANGIC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLPERSONELİZİNBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet3)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.maskedBITIS);
            this.groupBox1.Controls.Add(this.maskedBASLANGIC);
            this.groupBox1.Controls.Add(this.labelControl2);
            this.groupBox1.Controls.Add(this.KAYDET);
            this.groupBox1.Controls.Add(this.labelControl3);
            this.groupBox1.Controls.Add(this.labelControl5);
            this.groupBox1.Controls.Add(this.textAD);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.groupBox1.Location = new System.Drawing.Point(337, 24);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(418, 237);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "PERSONEL İZİN";
            // 
            // maskedBITIS
            // 
            this.maskedBITIS.EditValue = null;
            this.maskedBITIS.Location = new System.Drawing.Point(190, 116);
            this.maskedBITIS.Name = "maskedBITIS";
            this.maskedBITIS.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.maskedBITIS.Properties.Appearance.Options.UseFont = true;
            this.maskedBITIS.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.maskedBITIS.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.maskedBITIS.Size = new System.Drawing.Size(183, 22);
            this.maskedBITIS.TabIndex = 35;
            // 
            // maskedBASLANGIC
            // 
            this.maskedBASLANGIC.EditValue = null;
            this.maskedBASLANGIC.Location = new System.Drawing.Point(190, 74);
            this.maskedBASLANGIC.Name = "maskedBASLANGIC";
            this.maskedBASLANGIC.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.maskedBASLANGIC.Properties.Appearance.Options.UseFont = true;
            this.maskedBASLANGIC.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.maskedBASLANGIC.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.maskedBASLANGIC.Size = new System.Drawing.Size(183, 22);
            this.maskedBASLANGIC.TabIndex = 34;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(81, 116);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(100, 21);
            this.labelControl2.TabIndex = 33;
            this.labelControl2.Text = "İZİN BİTİŞ:";
            // 
            // KAYDET
            // 
            this.KAYDET.Appearance.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.KAYDET.Appearance.Options.UseFont = true;
            this.KAYDET.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("KAYDET.ImageOptions.Image")));
            this.KAYDET.Location = new System.Drawing.Point(190, 147);
            this.KAYDET.Name = "KAYDET";
            this.KAYDET.Size = new System.Drawing.Size(183, 31);
            this.KAYDET.TabIndex = 30;
            this.KAYDET.Text = "KAYDET";
            this.KAYDET.Click += new System.EventHandler(this.GÖNDER_Click);
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(83, 43);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(98, 21);
            this.labelControl3.TabIndex = 17;
            this.labelControl3.Text = "AD-SOYAD:";
            // 
            // labelControl5
            // 
            this.labelControl5.Appearance.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.labelControl5.Appearance.Options.UseFont = true;
            this.labelControl5.Location = new System.Drawing.Point(28, 74);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(153, 21);
            this.labelControl5.TabIndex = 19;
            this.labelControl5.Text = "İZİN BAŞLANGIC:";
            // 
            // textAD
            // 
            this.textAD.Location = new System.Drawing.Point(190, 40);
            this.textAD.Name = "textAD";
            this.textAD.Size = new System.Drawing.Size(183, 22);
            this.textAD.TabIndex = 22;
            this.textAD.EditValueChanged += new System.EventHandler(this.textAD_EditValueChanged);
            // 
            // tBLPERSONELİZİNBindingSource
            // 
            this.tBLPERSONELİZİNBindingSource.DataMember = "TBLPERSONELİZİN";
            this.tBLPERSONELİZİNBindingSource.DataSource = this.bANKADataSet3;
            // 
            // bANKADataSet3
            // 
            this.bANKADataSet3.DataSetName = "BANKADataSet3";
            this.bANKADataSet3.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tBLPERSONELİZİNTableAdapter
            // 
            this.tBLPERSONELİZİNTableAdapter.ClearBeforeFill = true;
            // 
            // personel_ayarlar_izin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(1100, 450);
            this.Controls.Add(this.groupBox1);
            this.Name = "personel_ayarlar_izin";
            this.Text = "İZİN";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maskedBITIS.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedBITIS.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedBASLANGIC.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskedBASLANGIC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textAD.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLPERSONELİZİNBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.TextEdit textAD;
        private DevExpress.XtraEditors.SimpleButton KAYDET;
        private BANKADataSet3 bANKADataSet3;
        private System.Windows.Forms.BindingSource tBLPERSONELİZİNBindingSource;
        private BANKADataSet3TableAdapters.TBLPERSONELİZİNTableAdapter tBLPERSONELİZİNTableAdapter;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.DateEdit maskedBITIS;
        private DevExpress.XtraEditors.DateEdit maskedBASLANGIC;
    }
}
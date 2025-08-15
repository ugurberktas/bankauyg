namespace BANKA1._0
{
    partial class yonetici_rapor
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
            this.gridControl1 = new DevExpress.XtraGrid.GridControl();
            this.tBLZRAPORUBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bANKADataSet6 = new BANKA1._0.BANKADataSet6();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAD_SOYAD = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colKULLANICI_ADI = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTARİH = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colZ_RAPOR = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tBLZRAPORUTableAdapter = new BANKA1._0.BANKADataSet6TableAdapters.TBLZRAPORUTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLZRAPORUBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.tBLZRAPORUBindingSource;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(800, 450);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            this.gridControl1.Click += new System.EventHandler(this.gridControl1_Click);
            // 
            // tBLZRAPORUBindingSource
            // 
            this.tBLZRAPORUBindingSource.DataMember = "TBLZRAPORU";
            this.tBLZRAPORUBindingSource.DataSource = this.bANKADataSet6;
            // 
            // bANKADataSet6
            // 
            this.bANKADataSet6.DataSetName = "BANKADataSet6";
            this.bANKADataSet6.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridView1
            // 
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colID,
            this.colAD_SOYAD,
            this.colKULLANICI_ADI,
            this.colTARİH,
            this.colZ_RAPOR});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            // 
            // colID
            // 
            this.colID.FieldName = "ID";
            this.colID.Name = "colID";
            this.colID.Visible = true;
            this.colID.VisibleIndex = 0;
            // 
            // colAD_SOYAD
            // 
            this.colAD_SOYAD.FieldName = "AD_SOYAD";
            this.colAD_SOYAD.Name = "colAD_SOYAD";
            this.colAD_SOYAD.Visible = true;
            this.colAD_SOYAD.VisibleIndex = 1;
            // 
            // colKULLANICI_ADI
            // 
            this.colKULLANICI_ADI.FieldName = "KULLANICI_ADI";
            this.colKULLANICI_ADI.Name = "colKULLANICI_ADI";
            this.colKULLANICI_ADI.Visible = true;
            this.colKULLANICI_ADI.VisibleIndex = 2;
            // 
            // colTARİH
            // 
            this.colTARİH.FieldName = "TARİH";
            this.colTARİH.Name = "colTARİH";
            this.colTARİH.Visible = true;
            this.colTARİH.VisibleIndex = 3;
            // 
            // colZ_RAPOR
            // 
            this.colZ_RAPOR.FieldName = "Z_RAPOR";
            this.colZ_RAPOR.Name = "colZ_RAPOR";
            this.colZ_RAPOR.Visible = true;
            this.colZ_RAPOR.VisibleIndex = 4;
            // 
            // tBLZRAPORUTableAdapter
            // 
            this.tBLZRAPORUTableAdapter.ClearBeforeFill = true;
            // 
            // yonetici_rapor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gridControl1);
            this.Name = "yonetici_rapor";
            this.Text = "RAPORLAR";
            this.Load += new System.EventHandler(this.yonetici_rapor_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLZRAPORUBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private BANKADataSet6 bANKADataSet6;
        private System.Windows.Forms.BindingSource tBLZRAPORUBindingSource;
        private BANKADataSet6TableAdapters.TBLZRAPORUTableAdapter tBLZRAPORUTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colID;
        private DevExpress.XtraGrid.Columns.GridColumn colAD_SOYAD;
        private DevExpress.XtraGrid.Columns.GridColumn colKULLANICI_ADI;
        private DevExpress.XtraGrid.Columns.GridColumn colTARİH;
        private DevExpress.XtraGrid.Columns.GridColumn colZ_RAPOR;
    }
}
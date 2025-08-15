namespace BANKA1._0
{
    partial class yonetici_sube_listele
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
            this.tBLSUBELERBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bANKADataSet2 = new BANKA1._0.BANKADataSet2();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colID = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSUBE_KODU = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colSUBE_ADI = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colİL = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTELEFON = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colYONETİCİ = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colACILIS_TARİHİ = new DevExpress.XtraGrid.Columns.GridColumn();
            this.tBLSUBELERTableAdapter = new BANKA1._0.BANKADataSet2TableAdapters.TBLSUBELERTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLSUBELERBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.tBLSUBELERBindingSource;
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
            // tBLSUBELERBindingSource
            // 
            this.tBLSUBELERBindingSource.DataMember = "TBLSUBELER";
            this.tBLSUBELERBindingSource.DataSource = this.bANKADataSet2;
            // 
            // bANKADataSet2
            // 
            this.bANKADataSet2.DataSetName = "BANKADataSet2";
            this.bANKADataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gridView1
            // 
            this.gridView1.Appearance.FooterPanel.BackColor = System.Drawing.Color.SeaGreen;
            this.gridView1.Appearance.FooterPanel.BackColor2 = System.Drawing.Color.SeaGreen;
            this.gridView1.Appearance.FooterPanel.BorderColor = System.Drawing.Color.SeaGreen;
            this.gridView1.Appearance.FooterPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.gridView1.Appearance.Row.BackColor = System.Drawing.Color.SeaGreen;
            this.gridView1.Appearance.Row.BackColor2 = System.Drawing.Color.SeaGreen;
            this.gridView1.Appearance.Row.BorderColor = System.Drawing.Color.SeaGreen;
            this.gridView1.Appearance.Row.Options.UseBackColor = true;
            this.gridView1.Appearance.Row.Options.UseBorderColor = true;
            this.gridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colID,
            this.colSUBE_KODU,
            this.colSUBE_ADI,
            this.colİL,
            this.colTELEFON,
            this.colYONETİCİ,
            this.colACILIS_TARİHİ});
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsView.ShowGroupPanel = false;
            // 
            // colID
            // 
            this.colID.FieldName = "ID";
            this.colID.Name = "colID";
            this.colID.Visible = true;
            this.colID.VisibleIndex = 0;
            // 
            // colSUBE_KODU
            // 
            this.colSUBE_KODU.FieldName = "SUBE_KODU";
            this.colSUBE_KODU.Name = "colSUBE_KODU";
            this.colSUBE_KODU.Visible = true;
            this.colSUBE_KODU.VisibleIndex = 1;
            // 
            // colSUBE_ADI
            // 
            this.colSUBE_ADI.FieldName = "SUBE_ADI";
            this.colSUBE_ADI.Name = "colSUBE_ADI";
            this.colSUBE_ADI.Visible = true;
            this.colSUBE_ADI.VisibleIndex = 2;
            // 
            // colİL
            // 
            this.colİL.FieldName = "İL";
            this.colİL.Name = "colİL";
            this.colİL.Visible = true;
            this.colİL.VisibleIndex = 3;
            // 
            // colTELEFON
            // 
            this.colTELEFON.FieldName = "TELEFON";
            this.colTELEFON.Name = "colTELEFON";
            this.colTELEFON.Visible = true;
            this.colTELEFON.VisibleIndex = 4;
            // 
            // colYONETİCİ
            // 
            this.colYONETİCİ.FieldName = "YONETİCİ";
            this.colYONETİCİ.Name = "colYONETİCİ";
            this.colYONETİCİ.Visible = true;
            this.colYONETİCİ.VisibleIndex = 5;
            // 
            // colACILIS_TARİHİ
            // 
            this.colACILIS_TARİHİ.FieldName = "ACILIS_TARİHİ";
            this.colACILIS_TARİHİ.Name = "colACILIS_TARİHİ";
            this.colACILIS_TARİHİ.Visible = true;
            this.colACILIS_TARİHİ.VisibleIndex = 6;
            // 
            // tBLSUBELERTableAdapter
            // 
            this.tBLSUBELERTableAdapter.ClearBeforeFill = true;
            // 
            // yonetici_sube_listele
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gridControl1);
            this.Name = "yonetici_sube_listele";
            this.Text = "ŞUBE LİSTELER";
            this.Load += new System.EventHandler(this.yonetici_sube_listele_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLSUBELERBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private BANKADataSet2 bANKADataSet2;
        private System.Windows.Forms.BindingSource tBLSUBELERBindingSource;
        private BANKADataSet2TableAdapters.TBLSUBELERTableAdapter tBLSUBELERTableAdapter;
        private DevExpress.XtraGrid.Columns.GridColumn colID;
        private DevExpress.XtraGrid.Columns.GridColumn colSUBE_KODU;
        private DevExpress.XtraGrid.Columns.GridColumn colSUBE_ADI;
        private DevExpress.XtraGrid.Columns.GridColumn colİL;
        private DevExpress.XtraGrid.Columns.GridColumn colTELEFON;
        private DevExpress.XtraGrid.Columns.GridColumn colYONETİCİ;
        private DevExpress.XtraGrid.Columns.GridColumn colACILIS_TARİHİ;
    }
}
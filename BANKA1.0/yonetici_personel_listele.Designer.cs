namespace BANKA1._0
{
    partial class yonetici_personel_listele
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.aDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sOYADDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tCDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tELEFONDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kULLANICIADDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sIFREDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ePOSTADataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.aDRESDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tBLPERSONELLERBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bANKADataSet1 = new BANKA1._0.BANKADataSet1();
            this.bANKADataSet = new BANKA1._0.BANKADataSet();
            this.bANKADataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tBLPERSONELLERTableAdapter = new BANKA1._0.BANKADataSet1TableAdapters.TBLPERSONELLERTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLPERSONELLERBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.aDDataGridViewTextBoxColumn,
            this.sOYADDataGridViewTextBoxColumn,
            this.tCDataGridViewTextBoxColumn,
            this.tELEFONDataGridViewTextBoxColumn,
            this.kULLANICIADDataGridViewTextBoxColumn,
            this.sIFREDataGridViewTextBoxColumn,
            this.ePOSTADataGridViewTextBoxColumn,
            this.aDRESDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tBLPERSONELLERBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(800, 450);
            this.dataGridView1.TabIndex = 0;
            // 
            // aDDataGridViewTextBoxColumn
            // 
            this.aDDataGridViewTextBoxColumn.DataPropertyName = "AD";
            this.aDDataGridViewTextBoxColumn.HeaderText = "AD";
            this.aDDataGridViewTextBoxColumn.Name = "aDDataGridViewTextBoxColumn";
            // 
            // sOYADDataGridViewTextBoxColumn
            // 
            this.sOYADDataGridViewTextBoxColumn.DataPropertyName = "SOYAD";
            this.sOYADDataGridViewTextBoxColumn.HeaderText = "SOYAD";
            this.sOYADDataGridViewTextBoxColumn.Name = "sOYADDataGridViewTextBoxColumn";
            // 
            // tCDataGridViewTextBoxColumn
            // 
            this.tCDataGridViewTextBoxColumn.DataPropertyName = "TC";
            this.tCDataGridViewTextBoxColumn.HeaderText = "TC";
            this.tCDataGridViewTextBoxColumn.Name = "tCDataGridViewTextBoxColumn";
            // 
            // tELEFONDataGridViewTextBoxColumn
            // 
            this.tELEFONDataGridViewTextBoxColumn.DataPropertyName = "TELEFON";
            this.tELEFONDataGridViewTextBoxColumn.HeaderText = "TELEFON";
            this.tELEFONDataGridViewTextBoxColumn.Name = "tELEFONDataGridViewTextBoxColumn";
            // 
            // kULLANICIADDataGridViewTextBoxColumn
            // 
            this.kULLANICIADDataGridViewTextBoxColumn.DataPropertyName = "KULLANICIAD";
            this.kULLANICIADDataGridViewTextBoxColumn.HeaderText = "KULLANICIAD";
            this.kULLANICIADDataGridViewTextBoxColumn.Name = "kULLANICIADDataGridViewTextBoxColumn";
            // 
            // sIFREDataGridViewTextBoxColumn
            // 
            this.sIFREDataGridViewTextBoxColumn.DataPropertyName = "SIFRE";
            this.sIFREDataGridViewTextBoxColumn.HeaderText = "SIFRE";
            this.sIFREDataGridViewTextBoxColumn.Name = "sIFREDataGridViewTextBoxColumn";
            // 
            // ePOSTADataGridViewTextBoxColumn
            // 
            this.ePOSTADataGridViewTextBoxColumn.DataPropertyName = "EPOSTA";
            this.ePOSTADataGridViewTextBoxColumn.HeaderText = "EPOSTA";
            this.ePOSTADataGridViewTextBoxColumn.Name = "ePOSTADataGridViewTextBoxColumn";
            // 
            // aDRESDataGridViewTextBoxColumn
            // 
            this.aDRESDataGridViewTextBoxColumn.DataPropertyName = "ADRES";
            this.aDRESDataGridViewTextBoxColumn.HeaderText = "ADRES";
            this.aDRESDataGridViewTextBoxColumn.Name = "aDRESDataGridViewTextBoxColumn";
            // 
            // tBLPERSONELLERBindingSource
            // 
            this.tBLPERSONELLERBindingSource.DataMember = "TBLPERSONELLER";
            this.tBLPERSONELLERBindingSource.DataSource = this.bANKADataSet1;
            // 
            // bANKADataSet1
            // 
            this.bANKADataSet1.DataSetName = "BANKADataSet1";
            this.bANKADataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bANKADataSet
            // 
            this.bANKADataSet.DataSetName = "BANKADataSet";
            this.bANKADataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bANKADataSetBindingSource
            // 
            this.bANKADataSetBindingSource.DataSource = this.bANKADataSet;
            this.bANKADataSetBindingSource.Position = 0;
            // 
            // tBLPERSONELLERTableAdapter
            // 
            this.tBLPERSONELLERTableAdapter.ClearBeforeFill = true;
            // 
            // yonetici_personel_listele
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridView1);
            this.Name = "yonetici_personel_listele";
            this.Text = "PERSONEL LİSTELE";
            this.Load += new System.EventHandler(this.yonetici_personel_listele_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLPERSONELLERBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.BindingSource bANKADataSetBindingSource;
        private BANKADataSet bANKADataSet;
        private BANKADataSet1 bANKADataSet1;
        private System.Windows.Forms.BindingSource tBLPERSONELLERBindingSource;
        private BANKADataSet1TableAdapters.TBLPERSONELLERTableAdapter tBLPERSONELLERTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn aDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sOYADDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tCDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tELEFONDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn kULLANICIADDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sIFREDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ePOSTADataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn aDRESDataGridViewTextBoxColumn;
    }
}
namespace BANKA1._0
{
    partial class personel_musteri_listele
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
            this.hESAPNODataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sIFREDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tBLMUSTERİLERBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bANKADataSet = new BANKA1._0.BANKADataSet();
            this.tBLMUSTERİLERTableAdapter = new BANKA1._0.BANKADataSetTableAdapters.TBLMUSTERİLERTableAdapter();
            this.bANKADataSet7 = new BANKA1._0.BANKADataSet7();
            this.tBLMUSTERİLERBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.tBLMUSTERİLERTableAdapter1 = new BANKA1._0.BANKADataSet7TableAdapters.TBLMUSTERİLERTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLMUSTERİLERBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLMUSTERİLERBindingSource1)).BeginInit();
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
            this.hESAPNODataGridViewTextBoxColumn,
            this.sIFREDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tBLMUSTERİLERBindingSource1;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(965, 450);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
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
            // hESAPNODataGridViewTextBoxColumn
            // 
            this.hESAPNODataGridViewTextBoxColumn.DataPropertyName = "HESAPNO";
            this.hESAPNODataGridViewTextBoxColumn.HeaderText = "HESAPNO";
            this.hESAPNODataGridViewTextBoxColumn.Name = "hESAPNODataGridViewTextBoxColumn";
            // 
            // sIFREDataGridViewTextBoxColumn
            // 
            this.sIFREDataGridViewTextBoxColumn.DataPropertyName = "SIFRE";
            this.sIFREDataGridViewTextBoxColumn.HeaderText = "SIFRE";
            this.sIFREDataGridViewTextBoxColumn.Name = "sIFREDataGridViewTextBoxColumn";
            // 
            // tBLMUSTERİLERBindingSource
            // 
            this.tBLMUSTERİLERBindingSource.DataMember = "TBLMUSTERİLER";
            this.tBLMUSTERİLERBindingSource.DataSource = this.bANKADataSet;
            // 
            // bANKADataSet
            // 
            this.bANKADataSet.DataSetName = "BANKADataSet";
            this.bANKADataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tBLMUSTERİLERTableAdapter
            // 
            this.tBLMUSTERİLERTableAdapter.ClearBeforeFill = true;
            // 
            // bANKADataSet7
            // 
            this.bANKADataSet7.DataSetName = "BANKADataSet7";
            this.bANKADataSet7.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tBLMUSTERİLERBindingSource1
            // 
            this.tBLMUSTERİLERBindingSource1.DataMember = "TBLMUSTERİLER";
            this.tBLMUSTERİLERBindingSource1.DataSource = this.bANKADataSet7;
            // 
            // tBLMUSTERİLERTableAdapter1
            // 
            this.tBLMUSTERİLERTableAdapter1.ClearBeforeFill = true;
            // 
            // personel_musteri_listele
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(965, 450);
            this.Controls.Add(this.dataGridView1);
            this.Name = "personel_musteri_listele";
            this.Text = "MÜŞTERİ LİSTELE";
            this.Load += new System.EventHandler(this.personel_musteri_listele_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLMUSTERİLERBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bANKADataSet7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tBLMUSTERİLERBindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private BANKADataSet bANKADataSet;
        private System.Windows.Forms.BindingSource tBLMUSTERİLERBindingSource;
        private BANKADataSetTableAdapters.TBLMUSTERİLERTableAdapter tBLMUSTERİLERTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn aDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sOYADDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tCDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tELEFONDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn hESAPNODataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sIFREDataGridViewTextBoxColumn;
        private BANKADataSet7 bANKADataSet7;
        private System.Windows.Forms.BindingSource tBLMUSTERİLERBindingSource1;
        private BANKADataSet7TableAdapters.TBLMUSTERİLERTableAdapter tBLMUSTERİLERTableAdapter1;
    }
}
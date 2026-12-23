namespace CurrencyConverterApp
{
    partial class RatesForm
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
            this.cmbDates = new System.Windows.Forms.ComboBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.LbLCount = new System.Windows.Forms.Label();
            this.dgvCurrencyRates = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrencyRates)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbDates
            // 
            this.cmbDates.FormattingEnabled = true;
            this.cmbDates.Location = new System.Drawing.Point(323, 89);
            this.cmbDates.Name = "cmbDates";
            this.cmbDates.Size = new System.Drawing.Size(178, 24);
            this.cmbDates.TabIndex = 0;
            this.cmbDates.Text = "التاريخ";
            // 
            // btnImport
            // 
            this.btnImport.Location = new System.Drawing.Point(139, 76);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(169, 47);
            this.btnImport.TabIndex = 1;
            this.btnImport.Text = "استيرادJSON";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // LbLCount
            // 
            this.LbLCount.AutoSize = true;
            this.LbLCount.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbLCount.Location = new System.Drawing.Point(22, 102);
            this.LbLCount.Name = "LbLCount";
            this.LbLCount.Size = new System.Drawing.Size(111, 21);
            this.LbLCount.TabIndex = 2;
            this.LbLCount.Text = "عدد العملات ";
            // 
            // dgvCurrencyRates
            // 
            this.dgvCurrencyRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCurrencyRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colName,
            this.colRate});
            this.dgvCurrencyRates.Location = new System.Drawing.Point(74, 129);
            this.dgvCurrencyRates.Name = "dgvCurrencyRates";
            this.dgvCurrencyRates.RowHeadersWidth = 51;
            this.dgvCurrencyRates.RowTemplate.Height = 26;
            this.dgvCurrencyRates.Size = new System.Drawing.Size(427, 255);
            this.dgvCurrencyRates.TabIndex = 3;
            this.dgvCurrencyRates.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCurrencyRates_CellContentClick);
            // 
            // colCode
            // 
            this.colCode.DataPropertyName = "الرمز ";
            this.colCode.HeaderText = "الرمز ";
            this.colCode.MinimumWidth = 6;
            this.colCode.Name = "colCode";
            this.colCode.Width = 125;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "العملة ";
            this.colName.HeaderText = "العملة ";
            this.colName.MinimumWidth = 6;
            this.colName.Name = "colName";
            this.colName.Width = 125;
            // 
            // colRate
            // 
            this.colRate.DataPropertyName = "لكل _دولار ";
            this.colRate.HeaderText = "لكل دولار ";
            this.colRate.MinimumWidth = 6;
            this.colRate.Name = "colRate";
            this.colRate.Width = 125;
            // 
            // RatesForm
            // 
            this.ClientSize = new System.Drawing.Size(768, 473);
            this.Controls.Add(this.dgvCurrencyRates);
            this.Controls.Add(this.LbLCount);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.cmbDates);
            this.Name = "RatesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Text = "اسعار العملات اليومية ";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurrencyRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

      
        private System.Windows.Forms.ComboBox cmbDates;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Label LbLCount;
        private System.Windows.Forms.DataGridView dgvCurrencyRates;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
    }
}
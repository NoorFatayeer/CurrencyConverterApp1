namespace CurrencyConverterApp1
{
    partial class ConverterForm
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
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.LbLFrom = new System.Windows.Forms.Label();
            this.LbLTo = new System.Windows.Forms.Label();
            this.txtAmonut = new System.Windows.Forms.TextBox();
            this.LbLAmount = new System.Windows.Forms.Label();
            this.btnConvert = new System.Windows.Forms.Button();
            this.LbLResult = new System.Windows.Forms.Label();
            this.btnSwap = new System.Windows.Forms.Button();
            this.LbLLatest = new System.Windows.Forms.Label();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cmbFrom
            // 
            this.cmbFrom.FormattingEnabled = true;
            this.cmbFrom.Location = new System.Drawing.Point(719, 44);
            this.cmbFrom.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new System.Drawing.Size(204, 29);
            this.cmbFrom.TabIndex = 1;
            this.cmbFrom.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // cmbTo
            // 
            this.cmbTo.FormattingEnabled = true;
            this.cmbTo.Location = new System.Drawing.Point(719, 143);
            this.cmbTo.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new System.Drawing.Size(204, 29);
            this.cmbTo.TabIndex = 2;
            // 
            // LbLFrom
            // 
            this.LbLFrom.AutoSize = true;
            this.LbLFrom.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.LbLFrom.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbLFrom.Location = new System.Drawing.Point(529, 44);
            this.LbLFrom.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.LbLFrom.Name = "LbLFrom";
            this.LbLFrom.Size = new System.Drawing.Size(85, 21);
            this.LbLFrom.TabIndex = 4;
            this.LbLFrom.Text = "من عملة ";
            // 
            // LbLTo
            // 
            this.LbLTo.AutoSize = true;
            this.LbLTo.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.LbLTo.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbLTo.Location = new System.Drawing.Point(529, 151);
            this.LbLTo.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.LbLTo.Name = "LbLTo";
            this.LbLTo.Size = new System.Drawing.Size(91, 21);
            this.LbLTo.TabIndex = 5;
            this.LbLTo.Text = "الى عملة ";
            // 
            // txtAmonut
            // 
            this.txtAmonut.Location = new System.Drawing.Point(719, 216);
            this.txtAmonut.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txtAmonut.Name = "txtAmonut";
            this.txtAmonut.Size = new System.Drawing.Size(204, 28);
            this.txtAmonut.TabIndex = 6;
            // 
            // LbLAmount
            // 
            this.LbLAmount.AutoSize = true;
            this.LbLAmount.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.LbLAmount.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbLAmount.Location = new System.Drawing.Point(542, 220);
            this.LbLAmount.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.LbLAmount.Name = "LbLAmount";
            this.LbLAmount.Size = new System.Drawing.Size(72, 24);
            this.LbLAmount.TabIndex = 7;
            this.LbLAmount.Text = "المبلغ ";
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnConvert.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvert.Location = new System.Drawing.Point(513, 270);
            this.btnConvert.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(410, 81);
            this.btnConvert.TabIndex = 8;
            this.btnConvert.Text = "زر التحويل ";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // LbLResult
            // 
            this.LbLResult.AutoSize = true;
            this.LbLResult.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.LbLResult.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbLResult.Location = new System.Drawing.Point(894, 368);
            this.LbLResult.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.LbLResult.Name = "LbLResult";
            this.LbLResult.Size = new System.Drawing.Size(93, 28);
            this.LbLResult.TabIndex = 9;
            this.LbLResult.Text = "النتيجة ";
            // 
            // btnSwap
            // 
            this.btnSwap.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnSwap.Location = new System.Drawing.Point(586, 92);
            this.btnSwap.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(180, 30);
            this.btnSwap.TabIndex = 10;
            this.btnSwap.Text = "تبديل العمولة ";
            this.btnSwap.UseVisualStyleBackColor = false;
            // 
            // LbLLatest
            // 
            this.LbLLatest.AutoSize = true;
            this.LbLLatest.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.LbLLatest.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbLLatest.Location = new System.Drawing.Point(855, 9);
            this.LbLLatest.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.LbLLatest.Name = "LbLLatest";
            this.LbLLatest.Size = new System.Drawing.Size(119, 21);
            this.LbLLatest.TabIndex = 11;
            this.LbLLatest.Text = "احدث الاسعار";
            // 
            // btnAddFavorite
            // 
            this.btnAddFavorite.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnAddFavorite.Location = new System.Drawing.Point(452, 364);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(168, 32);
            this.btnAddFavorite.TabIndex = 12;
            this.btnAddFavorite.Text = "اضافة للمفضلة ";
            this.btnAddFavorite.UseVisualStyleBackColor = false;
            this.btnAddFavorite.Click += new System.EventHandler(this.btnAddFavorite_Click);
            // 
            // ConverterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1235, 591);
            this.Controls.Add(this.btnAddFavorite);
            this.Controls.Add(this.LbLLatest);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.LbLResult);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.LbLAmount);
            this.Controls.Add(this.txtAmonut);
            this.Controls.Add(this.LbLTo);
            this.Controls.Add(this.LbLFrom);
            this.Controls.Add(this.cmbTo);
            this.Controls.Add(this.cmbFrom);
            this.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "ConverterForm";
            this.Text = "ConverterForm";
            this.Load += new System.EventHandler(this.ConverterForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Label LbLFrom;
        private System.Windows.Forms.Label LbLTo;
        private System.Windows.Forms.TextBox txtAmonut;
        private System.Windows.Forms.Label LbLAmount;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Label LbLResult;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label LbLLatest;
        private System.Windows.Forms.Button btnAddFavorite;
    }
}
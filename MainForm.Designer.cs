namespace CurrencyConverterApp1
{
    partial class MainForm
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
            this.panel_menu = new System.Windows.Forms.Panel();
            this.btn_logout = new System.Windows.Forms.Button();
            this.btn_history = new System.Windows.Forms.Button();
            this.btn_favorites = new System.Windows.Forms.Button();
            this.btn_convert = new System.Windows.Forms.Button();
            this.btn_rates = new System.Windows.Forms.Button();
            this.btn_Home = new System.Windows.Forms.Button();
            this.btn_toggle = new System.Windows.Forms.Button();
            this.lab_MainTitle = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel_home = new System.Windows.Forms.Panel();
            this.panel_menu.SuspendLayout();
            this.panel_home.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_menu
            // 
            this.panel_menu.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel_menu.Controls.Add(this.btn_logout);
            this.panel_menu.Controls.Add(this.btn_history);
            this.panel_menu.Controls.Add(this.btn_favorites);
            this.panel_menu.Controls.Add(this.btn_convert);
            this.panel_menu.Controls.Add(this.btn_rates);
            this.panel_menu.Controls.Add(this.btn_Home);
            this.panel_menu.Controls.Add(this.btn_toggle);
            this.panel_menu.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel_menu.Location = new System.Drawing.Point(595, 0);
            this.panel_menu.Name = "panel_menu";
            this.panel_menu.Size = new System.Drawing.Size(205, 450);
            this.panel_menu.TabIndex = 0;
            // 
            // btn_logout
            // 
            this.btn_logout.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btn_logout.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_logout.Location = new System.Drawing.Point(3, 384);
            this.btn_logout.Name = "btn_logout";
            this.btn_logout.Size = new System.Drawing.Size(152, 34);
            this.btn_logout.TabIndex = 6;
            this.btn_logout.Text = "تسجيل الخروج";
            this.btn_logout.UseVisualStyleBackColor = false;
            this.btn_logout.Click += new System.EventHandler(this.btn_logout_Click);
            // 
            // btn_history
            // 
            this.btn_history.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btn_history.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_history.Location = new System.Drawing.Point(0, 306);
            this.btn_history.Name = "btn_history";
            this.btn_history.Size = new System.Drawing.Size(164, 53);
            this.btn_history.TabIndex = 5;
            this.btn_history.Text = "التحليل التاريخي";
            this.btn_history.UseVisualStyleBackColor = false;
            this.btn_history.Click += new System.EventHandler(this.btn_history_Click);
            // 
            // btn_favorites
            // 
            this.btn_favorites.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btn_favorites.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_favorites.Location = new System.Drawing.Point(0, 249);
            this.btn_favorites.Name = "btn_favorites";
            this.btn_favorites.Size = new System.Drawing.Size(102, 51);
            this.btn_favorites.TabIndex = 4;
            this.btn_favorites.Text = "المفضلة ";
            this.btn_favorites.UseVisualStyleBackColor = false;
            this.btn_favorites.Click += new System.EventHandler(this.btn_favorites_Click);
            // 
            // btn_convert
            // 
            this.btn_convert.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btn_convert.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_convert.Location = new System.Drawing.Point(0, 186);
            this.btn_convert.Name = "btn_convert";
            this.btn_convert.Size = new System.Drawing.Size(147, 46);
            this.btn_convert.TabIndex = 3;
            this.btn_convert.Text = "تحويل العملات ";
            this.btn_convert.UseVisualStyleBackColor = false;
            this.btn_convert.Click += new System.EventHandler(this.btn_convert_Click);
            // 
            // btn_rates
            // 
            this.btn_rates.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btn_rates.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rates.Location = new System.Drawing.Point(0, 126);
            this.btn_rates.Name = "btn_rates";
            this.btn_rates.Size = new System.Drawing.Size(147, 38);
            this.btn_rates.TabIndex = 2;
            this.btn_rates.Text = "اسعار العملات ";
            this.btn_rates.UseVisualStyleBackColor = false;
            this.btn_rates.Click += new System.EventHandler(this.btn_rates_Click);
            // 
            // btn_Home
            // 
            this.btn_Home.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btn_Home.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Home.Location = new System.Drawing.Point(-4, 64);
            this.btn_Home.Name = "btn_Home";
            this.btn_Home.Size = new System.Drawing.Size(106, 33);
            this.btn_Home.TabIndex = 1;
            this.btn_Home.Text = "الرئيسية ";
            this.btn_Home.UseVisualStyleBackColor = false;
            this.btn_Home.Click += new System.EventHandler(this.btn_home_Click);
            // 
            // btn_toggle
            // 
            this.btn_toggle.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btn_toggle.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_toggle.Location = new System.Drawing.Point(12, 12);
            this.btn_toggle.Name = "btn_toggle";
            this.btn_toggle.Size = new System.Drawing.Size(92, 36);
            this.btn_toggle.TabIndex = 0;
            this.btn_toggle.Text = "القائمة  ";
            this.btn_toggle.UseVisualStyleBackColor = false;
            // 
            // lab_MainTitle
            // 
            this.lab_MainTitle.AutoSize = true;
            this.lab_MainTitle.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.lab_MainTitle.Font = new System.Drawing.Font("Times New Roman", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_MainTitle.Location = new System.Drawing.Point(64, 29);
            this.lab_MainTitle.Name = "lab_MainTitle";
            this.lab_MainTitle.Size = new System.Drawing.Size(273, 42);
            this.lab_MainTitle.TabIndex = 1;
            this.lab_MainTitle.Text = "نظام  تحويل العملات ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(29, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(332, 28);
            this.label1.TabIndex = 2;
            this.label1.Text = "مرحبا بك في نظام تحويل العملات ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(366, 24);
            this.label2.TabIndex = 3;
            this.label2.Text = "ادارة اسعار الصرف وتحويل العملات وتحليلها ";
            // 
            // panel_home
            // 
            this.panel_home.Controls.Add(this.lab_MainTitle);
            this.panel_home.Controls.Add(this.label1);
            this.panel_home.Controls.Add(this.label2);
            this.panel_home.Location = new System.Drawing.Point(168, 25);
            this.panel_home.Name = "panel_home";
            this.panel_home.Size = new System.Drawing.Size(421, 275);
            this.panel_home.TabIndex = 4;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel_home);
            this.Controls.Add(this.panel_menu);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "MainForm";
            this.panel_menu.ResumeLayout(false);
            this.panel_home.ResumeLayout(false);
            this.panel_home.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_menu;
        private System.Windows.Forms.Button btn_logout;
        private System.Windows.Forms.Button btn_history;
        private System.Windows.Forms.Button btn_favorites;
        private System.Windows.Forms.Button btn_convert;
        private System.Windows.Forms.Button btn_rates;
        private System.Windows.Forms.Button btn_Home;
        private System.Windows.Forms.Button btn_toggle;
        private System.Windows.Forms.Label lab_MainTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel_home;
    }
}
namespace CurrencyConverterApp1
{
    partial class Form1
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
            this.lab_CurrencyConverter = new System.Windows.Forms.Label();
            this.lab_username = new System.Windows.Forms.Label();
            this.lab_password = new System.Windows.Forms.Label();
            this.TB_username = new System.Windows.Forms.TextBox();
            this.lab_login = new System.Windows.Forms.Button();
            this.TB_password = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lab_CurrencyConverter
            // 
            this.lab_CurrencyConverter.AutoSize = true;
            this.lab_CurrencyConverter.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lab_CurrencyConverter.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_CurrencyConverter.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lab_CurrencyConverter.Location = new System.Drawing.Point(286, 17);
            this.lab_CurrencyConverter.Name = "lab_CurrencyConverter";
            this.lab_CurrencyConverter.Size = new System.Drawing.Size(159, 19);
            this.lab_CurrencyConverter.TabIndex = 0;
            this.lab_CurrencyConverter.Text = "نظام تحويل العملات ";
            // 
            // lab_username
            // 
            this.lab_username.AutoSize = true;
            this.lab_username.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lab_username.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_username.Location = new System.Drawing.Point(200, 65);
            this.lab_username.Name = "lab_username";
            this.lab_username.Size = new System.Drawing.Size(105, 17);
            this.lab_username.TabIndex = 1;
            this.lab_username.Text = "اسم المستخدم ";
            // 
            // lab_password
            // 
            this.lab_password.AutoSize = true;
            this.lab_password.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.lab_password.Font = new System.Drawing.Font("Tahoma", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_password.Location = new System.Drawing.Point(211, 128);
            this.lab_password.Name = "lab_password";
            this.lab_password.Size = new System.Drawing.Size(74, 17);
            this.lab_password.TabIndex = 2;
            this.lab_password.Text = "كلمة المرور";
            // 
            // TB_username
            // 
            this.TB_username.Location = new System.Drawing.Point(367, 66);
            this.TB_username.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TB_username.Name = "TB_username";
            this.TB_username.Size = new System.Drawing.Size(127, 20);
            this.TB_username.TabIndex = 3;
            // 
            // lab_login
            // 
            this.lab_login.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.lab_login.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lab_login.Location = new System.Drawing.Point(244, 199);
            this.lab_login.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lab_login.Name = "lab_login";
            this.lab_login.Size = new System.Drawing.Size(237, 68);
            this.lab_login.TabIndex = 4;
            this.lab_login.Text = "تسجيل الدخول";
            this.lab_login.UseVisualStyleBackColor = false;
            this.lab_login.Click += new System.EventHandler(this.lab_login_Click);
            // 
            // TB_password
            // 
            this.TB_password.Location = new System.Drawing.Point(361, 125);
            this.TB_password.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.TB_password.Name = "TB_password";
            this.TB_password.PasswordChar = '*';
            this.TB_password.Size = new System.Drawing.Size(133, 20);
            this.TB_password.TabIndex = 5;
            this.TB_password.UseSystemPasswordChar = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(686, 366);
            this.Controls.Add(this.TB_password);
            this.Controls.Add(this.lab_login);
            this.Controls.Add(this.TB_username);
            this.Controls.Add(this.lab_password);
            this.Controls.Add(this.lab_username);
            this.Controls.Add(this.lab_CurrencyConverter);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "LoginForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lab_CurrencyConverter;
        private System.Windows.Forms.Label lab_username;
        private System.Windows.Forms.Label lab_password;
        private System.Windows.Forms.TextBox TB_username;
        private System.Windows.Forms.Button lab_login;
        private System.Windows.Forms.TextBox TB_password;
    }
}


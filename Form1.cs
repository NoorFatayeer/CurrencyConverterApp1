
using CurrencyConverterApp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApp1
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void lab_login_Click(object sender, EventArgs e)
        {
            string username = TB_username.Text.Trim();
            string password = TB_password.Text;

            if (username == "Admin" && password == "123")
            {

                this.Hide();
                MainForm mainForm = new MainForm();
                mainForm.ShowDialog();
                RatesForm ratesForm = new RatesForm();
                ratesForm.Show();
               
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة.",
                    "تنبيه تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                TB_password.Clear();
                TB_password.Focus();

            }

        }
    }
}

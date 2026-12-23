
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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private bool menuOpen = true;
        private void btn_menu_Click(object sender, EventArgs e)
        {
            if (menuOpen)
            {
                panel_menu.Width = 55;
                menuOpen = false;
            }

            else
                panel_menu.Width = 220;
                    menuOpen = true;
        }



        private void btn_home_Click(object sender, EventArgs e)
        {
            for (int i = panel_home.Controls.Count - 1; i >= 0; i--)
            {
                Control ctrl = panel_home.Controls[i];
                if (ctrl is Form1)
                {
                    panel_menu.Controls.RemoveAt(i);
                    ctrl.Dispose();
                }
                else
                {
                    ctrl.Visible = true;

                }
            }
        }
        
        private void OpenChildForm(Form childForm)
        {
            panel_home.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panel_home.Controls.Add(childForm);
            childForm.Show();
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
        
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();

          
            var rates = Application.OpenForms.OfType<RatesForm>().FirstOrDefault();
            if (rates != null)
            {
                rates.Close();
            }
        }
        
            
        
        private void btn_rates_Click(object sender, EventArgs e)
        {
            RatesForm ratesForm = new RatesForm();
            ratesForm.Show();
        }

        


            private void btn_convert_Click(object sender, EventArgs e)
        {
            ConverterForm f = new ConverterForm();
            f.FormClosed += (s, args) => this.Show();
            f.Show();
            this.Hide();
        }




        private void btn_favorites_Click(object sender, EventArgs e)
        {
            // بدل FavoritesForm حطي اسم فورم المفضلة عندك
            FavoritesForm f = new FavoritesForm();
            f.FormClosed += (s, args) => this.Show();
            f.Show();
            this.Hide();
        }

        private void btn_history_Click(object sender, EventArgs e)
        {
            HistoryForm frm = new HistoryForm();
            frm.Show();
        }
    }

}


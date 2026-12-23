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
using System.Windows.Forms.Design;

namespace CurrencyConverterApp1
{
    public partial class ConverterForm : Form
    {
      
        public ConverterForm()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

      private async void ConverterForm_Load(object sender, EventArgs e)
        {
            string[] currencies = { "USD", "EUR", "ILS", "JOD", "EGP", "GBP", "SAR" };

            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            cmbFrom.Items.AddRange(currencies);
            cmbTo.Items.AddRange(currencies);

            cmbFrom.SelectedItem = "USD";
            cmbTo.SelectedItem = "ILS";

            // إذا جايين من المفضلة، اختار الزوج المحدد
            if (FavoritesForm.SelectedFrom != null && FavoritesForm.SelectedTo != null)
            {
                cmbFrom.SelectedItem = FavoritesForm.SelectedFrom;
                cmbTo.SelectedItem = FavoritesForm.SelectedTo;

                FavoritesForm.SelectedFrom = null;
                FavoritesForm.SelectedTo = null;
            }
        }
        
        
        private void btnConvert_Click(object sender, EventArgs e)
      
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                MessageBox.Show("اختار العملتين أولاً");
                return;
            }

            if (!decimal.TryParse(txtAmonut.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("اكتب مبلغ صحيح أكبر من صفر");
                return;
            }

            string latest = RatesForm.dataByDate.Keys.Max();
            var rates = RatesForm.dataByDate[latest];

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            decimal rateFrom = rates.First(r => r.Code == from).RatePerUSD;
            decimal rateTo = rates.First(r => r.Code == to).RatePerUSD;

            decimal result = amount / rateFrom * rateTo;

            LbLResult.Text = amount + " " + from + " = " + result.ToString("F4") + " " + to;
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                MessageBox.Show("اختار العملتين أولاً");
                return;
            }

            string from = cmbFrom.SelectedItem.ToString().Split('-')[0].Trim();
            string to = cmbTo.SelectedItem.ToString().Split('-')[0].Trim();

            if (from == to)
            {
                MessageBox.Show("لازم العملتين يكونوا مختلفين");
                return;
            }

            bool exists = FavoritesForm.Favorites.Any(f => f.From == from && f.To == to);
            if (exists)
            {
                MessageBox.Show("هاد الزوج موجود أصلاً في المفضلة");
                return;
            }

            FavoritesForm.Favorites.Add(new FavoritePair { From = from, To = to });
            MessageBox.Show("تمت الإضافة للمفضلة ❤️");
        }
    }
    


}




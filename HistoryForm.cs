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
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
        }

      

        private void btnShow_Click(object sender, EventArgs e)
        {
            chartHistory.Series.Clear();
            chartHistory.Series.Add("السعر");
            chartHistory.Series["السعر"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

            Random rnd = new Random();
            double price = 1.10;
            DateTime d = dtpFrom.Value.Date;

            while (d <= dtpTo.Value.Date)
            {
                price += (rnd.NextDouble() - 0.5) * 0.02;
                chartHistory.Series["السعر"].Points.AddXY(d.ToShortDateString(), price);
                d = d.AddDays(1);
            }

            LbLResult.Text = "النتيجة: تم عرض الرسم لـ " + cmbPair.Text;
        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            cmbPair.Items.Add("EUR/USD");
            cmbPair.Items.Add("GBP/USD");
            cmbPair.Items.Add("JPY/USD");
            cmbPair.Items.Add("CHF/USD");
            cmbPair.Items.Add("CAD/USD");
            cmbPair.SelectedIndex = 0;
        }
    }
}

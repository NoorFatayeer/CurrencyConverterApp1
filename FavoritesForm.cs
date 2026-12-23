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
  

    public partial class FavoritesForm : Form
    {
        public static List<FavoritePair> Favorites = new List<FavoritePair>();
        public static string SelectedFrom = null;
        public static string SelectedTo = null;

        public FavoritesForm()
        {
            InitializeComponent();
        }

        private void FavoritesForm_Load(object sender, EventArgs e)
        {
            
            dgvFavorites.Rows.Clear();
            foreach (var f in Favorites)
            {
                dgvFavorites.Rows.Add(f.From, f.To);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختار صف أولاً");
                return;
            }

            int index = dgvFavorites.SelectedRows[0].Index;
            Favorites.RemoveAt(index);
            dgvFavorites.Rows.RemoveAt(index);
        }

        private void btnUse_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختار صف أولاً");
                return;
            }

            string from = dgvFavorites.SelectedRows[0].Cells[0].Value.ToString();
            string to = dgvFavorites.SelectedRows[0].Cells[1].Value.ToString();

            SelectedFrom = from;
            SelectedTo = to;

            ConverterForm f = new ConverterForm();
            f.Show();
            this.Close();
        }
    }


    public class FavoritePair
    {
        public string From { get; set; }
        public string To { get; set; }
    }
}

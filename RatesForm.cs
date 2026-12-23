using CurrencyConverterApp1;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using System.Windows.Forms;


namespace CurrencyConverterApp
{

    public partial class RatesForm : Form
    {
        public static readonly SortedDictionary<string, List<CurrencyRow>> dataByDate =
            new SortedDictionary<string, List<CurrencyRow>>();

        public static readonly Dictionary<string, string> CurrencyNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "USD", "دولار أمريكي" },
                { "ILS", "شيكل" },
                { "JOD", "دينار أردني" },
                { "EGP", "جنيه مصري" },
                { "SAR", "ريال سعودي" },
                { "AED", "درهم إماراتي" },
                { "KWD", "دينار كويتي" },
                { "QAR", "ريال قطري" },
                { "BHD", "دينار بحريني" },
                { "OMR", "ريال عماني" },
                { "TRY", "ليرة تركية" }
            };

        public RatesForm()
        
        {
            InitializeComponent();
            ConfigureGrid();
            cmbDates.SelectedIndexChanged += cmbDates_SelectedIndexChanged;
            btnImport.Click += btnImport_Click;
            this.Load += RatesForm_Load;
        }

        


        private void ConfigureGrid()
        {
            dgvCurrencyRates.AutoGenerateColumns = true;
            dgvCurrencyRates.ReadOnly = true;
            dgvCurrencyRates.AllowUserToAddRows = false;
            dgvCurrencyRates.AllowUserToDeleteRows = false;
            dgvCurrencyRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCurrencyRates.Columns[0].DataPropertyName = "Code";
            dgvCurrencyRates.Columns[1].DataPropertyName = "Name";
            dgvCurrencyRates.Columns[2].DataPropertyName = "RatePerUSD";


            dgvCurrencyRates.Columns[2].DefaultCellStyle.Format = "N4";
        }

        private void RatesForm_Load(object sender, EventArgs e)
        {
            // تحميل تلقائي عند فتح الشاشة
            string dataFolder = Path.Combine(Application.StartupPath, "Data");
            if (Directory.Exists(dataFolder))
            {
                string[] files = Directory.GetFiles(dataFolder, "*.json");
                if (files.Length > 0)
                    LoadFiles(files);
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Files|*.json";
                ofd.Multiselect = true;
                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                LoadFiles(ofd.FileNames);
            }
        }

        private void LoadFiles(string[] filePaths)
        {
            var serializer = new JavaScriptSerializer();
            int loadedFiles = 0;
            List<string> errors = new List<string>();

            foreach (string filePath in filePaths)
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    var root = serializer.Deserialize<Dictionary<string, object>>(json);

                    if (root == null || !root.ContainsKey("date") || !root.ContainsKey("rates"))
                    {
                        errors.Add(Path.GetFileName(filePath) + ": بنية JSON ناقصة");
                        continue;
                    }

                    string dateText = Convert.ToString(root["date"], CultureInfo.InvariantCulture);
                    DateTime parsedDate;
                    if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                    {
                        errors.Add(Path.GetFileName(filePath) + ": تاريخ غير صالح");
                        continue;
                    }

                    var ratesObj = root["rates"] as IDictionary;
                    if (ratesObj == null)
                    {
                        errors.Add(Path.GetFileName(filePath) + ": حقل rates غير صالح");
                        continue;
                    }

                    var rows = new List<CurrencyRow>();
                    bool hasUsdOne = false;
                    bool invalidRate = false;

                    foreach (DictionaryEntry entry in ratesObj)
                    {
                        string code = Convert.ToString(entry.Key, CultureInfo.InvariantCulture).ToUpperInvariant();
                        decimal rate;
                        if (!decimal.TryParse(Convert.ToString(entry.Value, CultureInfo.InvariantCulture),
                            NumberStyles.Any, CultureInfo.InvariantCulture, out rate) || rate <= 0m)
                        {
                            invalidRate = true;
                            break;
                        }

                        if (code == "USD" && rate == 1.0m)
                            hasUsdOne = true;

                        string name = CurrencyNames.ContainsKey(code) ? CurrencyNames[code] : code;
                        rows.Add(new CurrencyRow
                        {
                            Code = code,
                            Name = name,
                            RatePerUSD = rate
                        });
                    }

                    if (invalidRate || !hasUsdOne)
                    {
                        errors.Add(Path.GetFileName(filePath) + ": الأسعار أو USD غير صالحة");
                        continue;
                    }

                    string key = parsedDate.ToString("yyyy-MM-dd");
                    dataByDate[key] = rows.OrderBy(r => r.Code).ToList();
                    loadedFiles++;
                }
                catch (Exception ex)
                {
                    errors.Add(Path.GetFileName(filePath) + ": " + ex.Message);
                }
            }

            RefreshDatesCombo();

            if (errors.Count > 0)
                MessageBox.Show(string.Join(Environment.NewLine, errors), "تنبيه");
            else if (loadedFiles > 0)
                MessageBox.Show("تم استيراد " + loadedFiles + " ملف بنجاح.");
        }

        private void RefreshDatesCombo()
        {
            cmbDates.Items.Clear();
            foreach (string key in dataByDate.Keys)
            {
            
                cmbDates.Items.Add(key);
            }

            if (cmbDates.Items.Count > 0)
                cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
            else
                ClearRatesView();
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null)
                return;

            ShowDateRates(cmbDates.SelectedItem.ToString());
        }

        private void ShowDateRates(string dateKey)
        {
            List<CurrencyRow> rows;
            if (!dataByDate.TryGetValue(dateKey, out rows))
            {
                ClearRatesView();
                return;
            }

            dgvCurrencyRates.DataSource = null;
            dgvCurrencyRates.DataSource = rows;
            LbLCount.Text = rows.Count.ToString();
        }

        private void ClearRatesView()
        {
            dgvCurrencyRates.DataSource = null;
            LbLCount.Text = "0";
        }

        private void dgvCurrencyRates_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

    public class CurrencyRow
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal RatePerUSD { get; set; }
    }
}
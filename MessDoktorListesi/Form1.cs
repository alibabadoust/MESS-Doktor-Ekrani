using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace MessDoktorListesi
{
    public partial class Form1 : Form
    {
        private readonly HttpClient client = new HttpClient();
        private const string BASE_URL = "http://localhost:8000/api/konum";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // اینجا باید کدهای پلی‌کلینیک رو خودت Add کنی یا از API بگیری
            cmbPoliklinik.Items.Add("01");
            cmbPoliklinik.Items.Add("02");
            cmbPoliklinik.Items.Add("03");
        }

        private async void cmbPoliklinik_SelectedIndexChanged(object sender, EventArgs e)
        {
            string poliklinikKodu = cmbPoliklinik.SelectedItem.ToString();
            await LoadDoktorlar(poliklinikKodu);
        }

        private async Task LoadDoktorlar(string poliklinikKodu)
        {
            try
            {
                string url = $"{BASE_URL}/konum/doktorlar/{poliklinikKodu}";
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("API Hatası: " + response.StatusCode);
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();
                var doktorlar = JsonConvert.DeserializeObject<List<Doktor>>(json);

                dgvDoktorlar.DataSource = doktorlar;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

    public class Doktor
    {
        public int doktorid { get; set; }
        public string adsoyad { get; set; }
        public string uzmanlikalani { get; set; }
        public int poliklinikid { get; set; }
        public string odakodu { get; set; }
    }
}

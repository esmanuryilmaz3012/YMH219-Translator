using YMH219_Translator.Services;

namespace YMH219_Translator
{
    public partial class Translator : Form
    {
        public Translator()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] diller = { "tr", "en", "de", "fr" };
            cmbKaynakDil.Items.AddRange(diller);
            cmbHedefDil.Items.AddRange(diller);
            cmbKaynakDil.SelectedIndex = 0; //tr
            cmbHedefDil.SelectedIndex = 1; //en

        }

        private readonly CeviriServisi _servis = new CeviriServisi();

        private async void btnCevir_Click(object sender, EventArgs e)
        {
            string metin = txtKaynakMetin.Text.Trim();

            if (string.IsNullOrWhiteSpace(metin))
            {
                lblDurum.Text = "Lütfen çevrilecek bir metin girin.";
                return;
            }

            btnCevir.Enabled = false;
            lblDurum.Text = "Çevriliyor...";

            try
            {
                string kaynak = cmbKaynakDil.SelectedItem.ToString();
                string hedef = cmbHedefDil.SelectedItem.ToString();

                txtSonuc.Text = await _servis.CevirAsync(metin, kaynak, hedef);
                lblDurum.Text = "Tamamlandı.";
            }
            catch (HttpRequestException)
            {
                lblDurum.Text = "İnternet bağlantısı yok veya servis erişilemiyor.";
            }
            catch (Exception)
            {
                lblDurum.Text = "Beklenmeyen bir hata oluştu.";
            }
            finally
            {
                btnCevir.Enabled = true;
            }
        }
    }
}

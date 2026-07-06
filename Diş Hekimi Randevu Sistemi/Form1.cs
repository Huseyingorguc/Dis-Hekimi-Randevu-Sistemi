using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Diş_Hekimi_Randevu_Sistemi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection baglanti = new SqlConnection("Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True");

        private void Form1_Load(object sender, EventArgs e)
        {
         
            txtKullaniciAdi.Text = Properties.Settings.Default.KayitliKullaniciAdi;
            txtSifre.Text = Properties.Settings.Default.KayitliSifre;

            if (!string.IsNullOrEmpty(txtKullaniciAdi.Text))
            {
                chkBeniHatirla.Checked = true;
            }

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ControlBox2_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
              string kullaniciAdi = txtKullaniciAdi.Text.Trim();
              string sifre = txtSifre.Text.Trim();

                if (kullaniciAdi == "" || sifre == "")
                {
                    MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.");
                    return;
                }

                using (SqlConnection baglanti = new SqlConnection("Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True"))
                {
                    try
                    {
                        baglanti.Open();
                    string sorgu = "SELECT KullaniciID, Rol FROM Kullanicilar WHERE KullaniciAdi = @KullaniciAdi AND Sifre = @Sifre";
                    SqlCommand komut = new SqlCommand(sorgu, baglanti);
                    komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@Sifre", sifre);

                    SqlDataReader reader = komut.ExecuteReader();

                    if (reader.Read())
                    {
                        int kullaniciID = Convert.ToInt32(reader["KullaniciID"]);
                        string rol = reader["Rol"].ToString();

                        MessageBox.Show("Giriş başarılı. Rol: " + rol);

                        if (rol == "Yönetici")
                        {
                            YoneticiFormu frmYonetici = new YoneticiFormu(kullaniciID, kullaniciAdi); // ✅ Buraya kullanıcı bilgileri gönder
                            frmYonetici.Show();
                        }
                        else if (rol == "Hasta")
                        {
                            int HastaID = 0;
                            using (SqlConnection conn = new SqlConnection("Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True"))
                            using (SqlCommand cmd = new SqlCommand("SELECT HastaID FROM Hastalar WHERE KullaniciID = @KullaniciID", conn))
                            {
                                cmd.Parameters.AddWithValue("@KullaniciID", kullaniciID);
                                conn.Open();
                                object result = cmd.ExecuteScalar();
                                if (result != null)
                                    HastaID = Convert.ToInt32(result);
                            }
                            HastaFormu frmHasta = new HastaFormu(kullaniciID, kullaniciAdi,HastaID);
                            frmHasta.Show();
                        }
                        else if (rol == "Dis Hekimi")
                        {
                            int hekimID = 0;
                            using (SqlConnection conn = new SqlConnection("Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True"))
                            using (SqlCommand cmd = new SqlCommand("SELECT HekimID FROM DisHekimleri WHERE KullaniciID = @KullaniciID", conn))
                            {
                                cmd.Parameters.AddWithValue("@KullaniciID", kullaniciID);
                                conn.Open();
                                object result = cmd.ExecuteScalar();
                                if (result != null)
                                    hekimID = Convert.ToInt32(result);
                            }

                            // Artık üç parametre ile formu açıyoruz
                            DisHekimiFormu frmHekim = new DisHekimiFormu(kullaniciID, kullaniciAdi, hekimID);
                            frmHekim.Show();
                            this.Hide();
                        }
                        
                        this.Hide();
                    }

                    else
                    {
                        MessageBox.Show("Hatalı kullanıcı adı veya şifre.");
                    }
                    reader.Close();
                }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata: " + ex.Message);
                    }
                }
            if (chkBeniHatirla.Checked)
            {
                Properties.Settings.Default.KayitliKullaniciAdi = kullaniciAdi;
                Properties.Settings.Default.KayitliSifre = sifre;
            }
            else
            {
                Properties.Settings.Default.KayitliKullaniciAdi = "";
                Properties.Settings.Default.KayitliSifre = "";
            }

            Properties.Settings.Default.Save();

        }

        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Kayıt_Ol frmKayıt_Ol = new Kayıt_Ol();
            frmKayıt_Ol.Show();
        }
    }
}

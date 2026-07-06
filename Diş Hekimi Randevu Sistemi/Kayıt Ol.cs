using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diş_Hekimi_Randevu_Sistemi
{
    public partial class Kayıt_Ol : Form
    {
        public Kayıt_Ol()
        {
            InitializeComponent();
        }
        
        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            string email = txtEmail.Text.Trim();
            string sifre = txtSifre.Text.Trim();
            string tcNo = txtTCNo.Text.Trim();
            string telefon = txtTelefon.Text.Trim();
            string adres = txtAdres.Text.Trim();
            DateTime dogumTarihi = dtpDogumTarihi.Value;

           
            SqlConnection baglanti = new SqlConnection("Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True");
            {
                
                baglanti.Open();

                // 1. Kullanıcıyı ekle
                SqlCommand cmd1 = new SqlCommand("sp_KullaniciEkleGuncelle", baglanti);
                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@KullaniciID", 0);
                cmd1.Parameters.AddWithValue("@Ad", ad);
                cmd1.Parameters.AddWithValue("@Soyad", soyad);
                cmd1.Parameters.AddWithValue("@Email", email);
                cmd1.Parameters.AddWithValue("@Sifre", sifre);
                cmd1.Parameters.AddWithValue("@Rol", cmbRol.SelectedItem.ToString());
                cmd1.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                cmd1.ExecuteNonQuery();

                // Yeni eklenen kullanıcının ID'sini al
                SqlCommand getID = new SqlCommand("SELECT KullaniciID FROM Kullanicilar WHERE Email=@Email", baglanti);
                getID.Parameters.AddWithValue("@Email", email);
                int kullaniciID = Convert.ToInt32(getID.ExecuteScalar());

                // 2. Hastayı ekle
                SqlCommand cmd2 = new SqlCommand("sp_HastaEkleGuncelle", baglanti);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@HastaID", 0);
                cmd2.Parameters.AddWithValue("@KullaniciID", kullaniciID);
                cmd2.Parameters.AddWithValue("@TCNo", tcNo);
                cmd2.Parameters.AddWithValue("@DogumTarihi", dogumTarihi);
                cmd2.Parameters.AddWithValue("@Telefon", telefon);
                cmd2.Parameters.AddWithValue("@Adres", adres);
                cmd2.Parameters.AddWithValue("@AdSoyad", ad + " " + soyad);
                cmd2.Parameters.AddWithValue("@Email", email);
                cmd2.ExecuteNonQuery();

                MessageBox.Show("Kayıt başarıyla oluşturuldu.");

                if (cmbRol.SelectedItem.ToString() == "Dis Hekimi")
                {
                    // 1. Adım: Kullanicilar tablosuna ekle
                    string uzmanlik = comboBoxUzmanlik.SelectedItem != null ? comboBoxUzmanlik.SelectedItem.ToString() : "";

                    SqlCommand cmd3 = new SqlCommand("EXEC sp_DisHekimiEkleGuncelle @HekimID = 0, @KullaniciID = @KullaniciID, @Ad = @Ad, @Soyad = @Soyad, @Uzmanlik = @Uzmanlik, @Email = @Email, @Telefon = @Telefon", baglanti);
                    cmd3.Parameters.AddWithValue("@KullaniciID", kullaniciID); // zaten yukarıdan geldi
                    cmd3.Parameters.AddWithValue("@Ad", ad);
                    cmd3.Parameters.AddWithValue("@Soyad", soyad);
                    cmd3.Parameters.AddWithValue("@Uzmanlik", uzmanlik);
                    cmd3.Parameters.AddWithValue("@Email", email);
                    cmd3.Parameters.AddWithValue("@Telefon", telefon);
                    cmd3.ExecuteNonQuery();
                }


            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            Form1 girisForm = new Form1(); 
            girisForm.Show();
        }

        private void cmbRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool hastaMi = cmbRol.SelectedItem.ToString() == "Hasta";

            txtTCNo.Visible = hastaMi;
            dtpDogumTarihi.Visible = hastaMi;
            txtTelefon.Visible = hastaMi;
            txtAdres.Visible = hastaMi;

            // Diş Hekimi için görünecekler
            bool hekimMi = cmbRol.SelectedItem.ToString() == "Dis Hekimi";
            comboBoxUzmanlik.Visible = hekimMi;
            txtTelefon.Visible = hastaMi || hekimMi; // Telefon hem hasta hem hekimde görünmeli     
        }

        private void Kayıt_Ol_Load(object sender, EventArgs e)
        {
            cmbRol.SelectedIndex = 1;
        }
    }
}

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
    public partial class YoneticiFormu : Form
    {
        private int kullaniciID;
        private string kullaniciAdi;

        public YoneticiFormu(int id, string ad)
        {
            InitializeComponent();
            kullaniciID = id;
            kullaniciAdi = ad;
        }
        private void YoneticiFormu_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'onlineRandevuSistemiDataSet.Randevular' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.randevularTableAdapter.Fill(this.onlineRandevuSistemiDataSet.Randevular);
            lblHosgeldin.Text = "Hoş geldiniz, " + kullaniciAdi;
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void sp_HastaListele()
        {
            SqlConnection baglanti = new SqlConnection("Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True");
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_HastaListele", baglanti);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void sp_DisHekimiListele()
        {
            SqlConnection baglanti = new SqlConnection("Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True");
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_DisHekimiListele", baglanti);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

            string secilen = comboBoxKullaniciTuru.SelectedItem.ToString();

            if (secilen == "Hasta")
            {
                sp_HastaListele();
            }
            else if (secilen == "Dis Hekimi")
            {
                sp_DisHekimiListele();
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string secilen = comboBoxKullaniciTuru.SelectedItem.ToString();
                int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

                SqlConnection baglanti = new SqlConnection("Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True");
                SqlCommand komut = new SqlCommand();
                komut.Connection = baglanti;

                if (secilen == "Hasta")
                {
                    komut.CommandText = "sp_HastaSil";
                    komut.Parameters.AddWithValue("@HastaID", id);
                }
                else if (secilen == "Diş Hekimi")
                {
                    komut.CommandText = "sp_DisHekimiSil";
                    komut.Parameters.AddWithValue("@HekimID", id);
                }

                komut.CommandType = CommandType.StoredProcedure;
                baglanti.Open();
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Kullanıcı silindi.");

                // Güncelle
                if (secilen == "Hasta")
                    sp_HastaListele();
                else if (secilen == "Diş Hekimi")
                    sp_DisHekimiListele();
            }
            else
            {
                MessageBox.Show("Lütfen bir kullanıcı seçin.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void RandevulariListele()
        {
            using (SqlConnection baglanti = new SqlConnection("Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True"))
            {
                SqlCommand komut = new SqlCommand("sp_RandevuListele", baglanti);
                komut.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewRandevular.DataSource = dt;
            }
        }
        private void tabRandevular_Click(object sender, EventArgs e)
        {
            
        }
        private void tabRandevular_Enter(object sender, EventArgs e)
        {
            RandevulariListele();
            ComboBoxHekimYukle();
        }

        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            
            
        }

        private void guna2TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (guna2TabControl1.SelectedIndex == 1) 
            {
                RandevulariListele();
                ComboBoxHekimYukle();
            }
        }
        private void ComboBoxHekimYukle()
        {
            // ComboBox'ı temizle
            comboBoxHekimler.Items.Clear();

            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";

            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                using (SqlCommand komut = new SqlCommand("sp_DisHekimiListele", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        baglanti.Open();
                        SqlDataReader reader = komut.ExecuteReader();

                        while (reader.Read())
                        {
                            // Okunan her hekim adını ComboBox'a ekle.
                            // Stored Procedure'dan dönen verinin sütun adını buraya yazmalısın.
                            // Örneğin, "HekimAdSoyad" veya "AdSoyad" olabilir.
                            // Eğer sadece bir sütun dönüyorsa, reader[0] da kullanabilirsin.
                            comboBoxHekimler.Items.Add(reader["Ad"].ToString() + " " + reader["Soyad"].ToString());
                        }

                        reader.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Veri yüklenirken bir hata oluştu: " + ex.Message);
                    }
                }
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (comboBoxHekimler.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir hekim seçin.");
                return;
            }

            string secilenHekim = comboBoxHekimler.SelectedItem.ToString();

            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection baglanti = new SqlConnection(connectionString))
            {
                SqlCommand komut = new SqlCommand("sp_RandevuListeleByHekim", baglanti);
                komut.CommandType = CommandType.StoredProcedure;
                komut.Parameters.AddWithValue("@HekimAd", secilenHekim);

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewRandevular.DataSource = dt;
            }
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            int? secilenHekimID = comboBoxHekimler.SelectedValue != null ? Convert.ToInt32(comboBoxHekimler.SelectedValue) : (int?)null;
            DateTime? secilenTarih = dtpTarih.Value.Date;
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_RandevuListeleFiltreli", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@HekimID", (object)secilenHekimID ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Tarih", (object)secilenTarih ?? DBNull.Value);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridViewRandevular.DataSource = dt;
                }
            }
        }

        private void btnGecmisRandevular_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GecmisRandevular", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                conn.Open();
                da.Fill(dt);
                conn.Close();

                dataGridViewRandevular.DataSource = dt;
            }
        }
        private void CakisanRandevulariYukle()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_CakisanRandevular", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                conn.Open();
                da.Fill(dt);
                conn.Close();

                dataGridViewRandevular.DataSource = dt;
            }
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            CakisanRandevulariYukle();
        }
        private void tabHizmetler_Enter(object sender, EventArgs e)
        {
            HizmetleriListele();
        }

        private void HizmetleriListele()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_HizmetListele", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    conn.Open();
                    da.Fill(dt);
                    dgvHizmetler.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hizmetler listelenirken hata oluştu: " + ex.Message, "Veritabanı Hatası");
                }
            }
        }


        private void btnEkleGuncelle_Click(object sender, EventArgs e)
        {
            // Giriş alanlarının boş olup olmadığını kontrol et
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtFiyat.Text))
            {
                MessageBox.Show("Lütfen 'Ad' ve 'Fiyat' alanlarını doldurun.", "Uyarı");
                return;
            }

            int hizmetID;
            // HizmetID alanı boş veya geçersizse 0 olarak kabul et (ekleme işlemi için)
            if (!int.TryParse(txtHizmetID.Text, out hizmetID))
            {
                hizmetID = 0;
            }

            decimal fiyat;
            if (!decimal.TryParse(txtFiyat.Text, out fiyat))
            {
                MessageBox.Show("Lütfen geçerli bir fiyat girin.", "Uyarı");
                return;
            }
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_HizmetEkleGuncelle", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Guna2TextBox'tan gelen metinleri direkt olarak parametreye ekliyoruz.
                    // AddWithValue metodu, veri türü dönüşümünü otomatik olarak yapar.
                    cmd.Parameters.AddWithValue("@HizmetID", hizmetID);
                    cmd.Parameters.AddWithValue("@Ad", txtAd.Text);
                    cmd.Parameters.AddWithValue("@Aciklama", txtAciklama.Text);
                    cmd.Parameters.AddWithValue("@SureDakika", (int)numSure.Value);
                    cmd.Parameters.AddWithValue("@Fiyat", fiyat);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    string mesaj = (hizmetID == 0) ? "Yeni hizmet başarıyla eklendi." : "Hizmet başarıyla güncellendi.";
                    MessageBox.Show(mesaj, "Başarılı");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message, "Veritabanı Hatası");
                }
            }

            HizmetleriListele();
            Temizle();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // DataGridView'de seçili bir satır olup olmadığını kontrol et
            if (dgvHizmetler.SelectedRows.Count > 0)
            {
                int hizmetID = Convert.ToInt32(dgvHizmetler.SelectedRows[0].Cells["HizmetID"].Value);

                DialogResult result = MessageBox.Show("Seçili hizmeti silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        try
                        {
                            SqlCommand cmd = new SqlCommand("sp_HizmetSil", conn);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@HizmetID", hizmetID);

                            conn.Open();
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Hizmet başarıyla silindi.", "Başarılı");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Silme işleminde hata: " + ex.Message, "Veritabanı Hatası");
                        }
                    }

                    HizmetleriListele();
                    Temizle();
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz hizmeti seçin.", "Uyarı");
            }
        }

        private void dgvHizmetler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Çift tıklama ile tek tıklama aynı işi yapabilir.
            dgvHizmetler_CellClick(sender, e);
        }

        private void dgvHizmetler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHizmetler.Rows[e.RowIndex];

                txtHizmetID.Text = row.Cells["HizmetID"].Value.ToString();
                txtAd.Text = row.Cells["Ad"].Value.ToString();
                txtAciklama.Text = row.Cells["Aciklama"].Value.ToString();
                numSure.Value = Convert.ToDecimal(row.Cells["SureDakika"].Value);
                txtFiyat.Text = row.Cells["Fiyat"].Value.ToString();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        private void Temizle()
        {
            txtHizmetID.Clear();
            txtAd.Clear();
            txtAciklama.Clear();
            txtFiyat.Clear();
            numSure.Value = 1;
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            HizmetleriListele();
        }
        private void tabOdemeYonetimi_Enter(object sender, EventArgs e)
        {
            PopulateRandevuComboBox();
            PopulateOdemeDurumuComboBox();
            ListeleOdemeler();
        }
       

        private void cmbRandevu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRandevu.SelectedValue != null && cmbRandevu.SelectedValue is int)
            {
                int selectedRandevuID = (int)cmbRandevu.SelectedValue;

                // Seçili randevunun HastaID'sini ve Hasta Adını bul
                DataTable dt = cmbRandevu.DataSource as DataTable;
                if (dt != null)
                {
                    DataRow[] rows = dt.Select($"RandevuID = {selectedRandevuID}");
                    if (rows.Length > 0)
                    {
                        // txtHastaAdSoyad'ı kullanarak hastanın adını gösterebiliriz
                        // Bu alanın formda bir Guna2TextBox veya Label olması gerekmektedir.
                        txtHastaAdSoyad.Text = rows[0]["HastaKullaniciAdi"].ToString();
                        // Asıl HastaID'yi bir Tag'e veya gizli bir alana saklayabiliriz.
                        // Veya doğrudan btnEkleGuncelle1_Click metodunda RandevuID'den alabiliriz.
                    }
                }
            }
            else
            {
                txtHastaAdSoyad.Text = ""; // Randevu seçilmediyse veya geçersizse temizle
            }
        }

        // Ödeme Durumu ComboBox'ını doldurur
        private void PopulateOdemeDurumuComboBox()
        {
            cmbOdemeDurumu.Items.Clear();
            cmbOdemeDurumu.Items.Add("Bekliyor");
            cmbOdemeDurumu.Items.Add("Ödendi");
            cmbOdemeDurumu.Items.Add("Kısmi");
            cmbOdemeDurumu.SelectedIndex = 0; // Varsayılanı "Bekliyor" yap
        }

        // Randevu ComboBox'ını doldurur
        private void PopulateRandevuComboBox()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT 
                        R.RandevuID,
                        R.KullaniciID AS HastaID, 
                        R.Tarih,
                        R.Saat,
                        D.Ad + ' ' + D.Soyad AS HekimAdSoyad,
                        K.KullaniciAdi AS HastaKullaniciAdi 
                    FROM Randevular R
                    INNER JOIN DisHekimleri D ON R.HekimID = D.HekimID
                    INNER JOIN Kullanicilar K ON R.KullaniciID = K.KullaniciID 
                    ORDER BY R.Tarih DESC, R.Saat DESC", conn);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    conn.Open();
                    da.Fill(dt); // Verileri DataTable'a doldur

                    // Hata ayıklama mesajı: Kaç satır veri geldiğini gösterir
                    MessageBox.Show($"Randevu ComboBox Durumu: Veritabanından {dt.Rows.Count} satır veri çekildi.", "Hata Ayıklama");

                    if (dt.Rows.Count > 0) // Eğer veri çekildiyse ComboBox'ı doldur
                    {
                        cmbRandevu.DisplayMember = "DisplayMember";
                        cmbRandevu.ValueMember = "RandevuID";

                        dt.Columns.Add("DisplayMember", typeof(string));
                        foreach (DataRow row in dt.Rows)
                        {
                            // Hata burada oluşuyordu: TimeSpan direkt olarak DateTime'a dönüştürülemez.
                            // row["Saat"] zaten TimeSpan olduğu için, direkt ToString() kullanıyoruz.
                            row["DisplayMember"] = $"{Convert.ToDateTime(row["Tarih"]).ToShortDateString()} {row["Saat"].ToString()} - {row["HekimAdSoyad"]} - {row["HastaKullaniciAdi"]}";
                        }
                        cmbRandevu.DataSource = dt;
                    }
                    else // Veri çekilmediyse ComboBox'ı temizle
                    {
                        cmbRandevu.DataSource = null;
                        cmbRandevu.Items.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Randevular combobox doldurulurken hata oluştu: " + ex.Message, "Veritabanı Hatası");
                }
            }
        }

        // Ödeme kayıtlarını DataGridView'e getiren metod
        private void ListeleOdemeler()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Ödemeleri listeleyen stored procedure'ü çağır
                SqlCommand cmd = new SqlCommand("sp_OdemeListele", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    conn.Open();
                    da.Fill(dt);
                    dgvOdemeler.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ödemeler listelenirken hata oluştu: " + ex.Message, "Veritabanı Hatası");
                }
            }
        }

        // Ekle/Güncelle butonu Click olayı (btnEkleGuncelle1 olarak güncellendi)
        private void btnEkleGuncelle1_Click(object sender, EventArgs e)
        {
            // Veri doğrulamaları
            if (cmbRandevu.SelectedValue == null || !int.TryParse(cmbRandevu.SelectedValue.ToString(), out int randevuID))
            {
                MessageBox.Show("Lütfen bir randevu seçin.", "Uyarı");
                return;
            }

            if (!decimal.TryParse(txtTutar.Text, out decimal tutar))
            {
                MessageBox.Show("Lütfen geçerli bir tutar girin.", "Uyarı");
                return;
            }

            // RandevuID üzerinden HastaID'yi bulalım
            int hastaID = 0;
            DataTable randevuDt = cmbRandevu.DataSource as DataTable;
            if (randevuDt != null)
            {
                DataRow[] rows = randevuDt.Select($"RandevuID = {randevuID}");
                if (rows.Length > 0)
                {
                    hastaID = (int)rows[0]["HastaID"];
                }
            }

            if (hastaID == 0)
            {
                MessageBox.Show("Seçilen randevu için geçerli bir hasta bulunamadı.", "Hata");
                return;
            }

            int odemeID;
            if (!int.TryParse(txtOdemeID.Text, out odemeID))
            {
                odemeID = 0; // Yeni kayıt için
            }
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_OdemeEkleGuncelle", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@OdemeID", odemeID);
                    cmd.Parameters.AddWithValue("@RandevuID", randevuID);
                    cmd.Parameters.AddWithValue("@HastaID", hastaID); // Otomatik bulunan HastaID
                    cmd.Parameters.AddWithValue("@Tutar", tutar);
                    cmd.Parameters.AddWithValue("@OdemeDurumu", cmbOdemeDurumu.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Tarih", dtTarih.Value.Date); // dtTarih olarak güncellendi
                    cmd.Parameters.AddWithValue("@Notlar", txtNotlar.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    string mesaj = (odemeID == 0) ? "Yeni ödeme kaydı başarıyla eklendi." : "Ödeme kaydı başarıyla güncellendi.";
                    MessageBox.Show(mesaj, "Başarılı");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message, "Veritabanı Hatası");
                }
            }

            ListeleOdemeler();
            TemizleOdemeFormu();
        }

        // Sil butonu Click olayı (btnSil1 olarak güncellendi)
        private void btnSil1_Click(object sender, EventArgs e)
        {
            if (dgvOdemeler.SelectedRows.Count > 0)
            {
                int odemeID = Convert.ToInt32(dgvOdemeler.SelectedRows[0].Cells["OdemeID"].Value);

                DialogResult result = MessageBox.Show("Seçili ödeme kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        try
                        {
                            SqlCommand cmd = new SqlCommand("sp_OdemeSil", conn);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@OdemeID", odemeID);

                            conn.Open();
                            cmd.ExecuteNonQuery();

                            MessageBox.Show("Ödeme kaydı başarıyla silindi.", "Başarılı");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Silme işleminde hata: " + ex.Message, "Veritabanı Hatası");
                        }
                    }

                    ListeleOdemeler();
                    TemizleOdemeFormu();
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz ödeme kaydını seçin.", "Uyarı");
            }
        }

        // Listele butonu Click olayı (btnListele1 olarak güncellendi)
        private void btnListele1_Click(object sender, EventArgs e)
        {
            ListeleOdemeler();
        }

        // DataGridView'deki satıra tıklandığında veya çift tıklandığında form elemanlarını doldurma
        private void dgvOdemeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOdemeler.Rows[e.RowIndex];

                txtOdemeID.Text = row.Cells["OdemeID"].Value.ToString();

                int randevuIdToSelect = Convert.ToInt32(row.Cells["RandevuID"].Value);
                cmbRandevu.SelectedValue = randevuIdToSelect;

                // Hasta Adı (txtHastaAdSoyad kontrolünün adının ve tipinin doğru olduğundan emin olun)
                // Bu sütun adı sp_OdemeListele prosedüründen gelmelidir.
                if (dgvOdemeler.Columns.Contains("HastaAdSoyad") && row.Cells["HastaAdSoyad"].Value != DBNull.Value)
                {
                    txtHastaAdSoyad.Text = row.Cells["HastaAdSoyad"].Value.ToString();
                }
                else if (dgvOdemeler.Columns.Contains("HastaKullaniciAdi") && row.Cells["HastaKullaniciAdi"].Value != DBNull.Value)
                {
                    txtHastaAdSoyad.Text = row.Cells["HastaKullaniciAdi"].Value.ToString();
                }
                else
                {
                    // Eğer bu alan hala hata veriyorsa veya boş geliyorsa,
                    // sp_OdemeListele prosedürünüzün 'HastaAdSoyad' veya 'HastaKullaniciAdi' sütununu döndürdüğünden emin olun.
                    txtHastaAdSoyad.Text = "Hasta Bilgisi Yok (Prosedürü ve Kontrol Adını Kontrol Edin)";
                }

                // Tutar (txtTutar kontrolünün adının ve tipinin doğru olduğundan emin olun)
                txtTutar.Text = row.Cells["Tutar"].Value.ToString();

                cmbOdemeDurumu.SelectedItem = row.Cells["OdemeDurumu"].Value.ToString();

                // dtTarih kontrolünün adının ve tipinin (DateTimePicker) doğru olduğundan emin olun
                dtTarih.Value = Convert.ToDateTime(row.Cells["Tarih"].Value);

                txtNotlar.Text = row.Cells["Notlar"].Value.ToString();
            }
        }

        // Temizle butonu Click olayı (btnTemizle1 olarak güncellendi)
        private void btnTemizle1_Click(object sender, EventArgs e)
        {
            TemizleOdemeFormu();
        }

        // Ödeme formundaki alanları temizleyen metod
        private void TemizleOdemeFormu()
        {
            txtOdemeID.Clear();
            cmbRandevu.SelectedIndex = -1; // Seçimi kaldır
            txtHastaAdSoyad.Clear(); // Salt okunur hasta alanı
            txtTutar.Clear();
            cmbOdemeDurumu.SelectedIndex = 0;
            dtTarih.Value = DateTime.Now; // Bugünün tarihini ayarla (dtTarih olarak güncellendi)
            txtNotlar.Clear();
        }

        private void tabOdeme_Enter(object sender, EventArgs e)
        {
            PopulateRandevuComboBox();
            PopulateOdemeDurumuComboBox();
            ListeleOdemeler();
        }

        private void txtOdemeID_TextChanged(object sender, EventArgs e)
        {

        }
        private void GenelGorunumYukle()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Toplam hasta sayısı
                SqlCommand cmdHasta = new SqlCommand("SELECT COUNT(*) FROM Hastalar", conn);
                lblToplamHasta.Text = cmdHasta.ExecuteScalar().ToString();

                // Toplam hekim sayısı
                SqlCommand cmdHekim = new SqlCommand("SELECT COUNT(*) FROM DisHekimleri", conn);
                lblToplamHekim.Text = cmdHekim.ExecuteScalar().ToString();

                // Bugünkü randevu sayısı
                SqlCommand cmdBugun = new SqlCommand("SELECT COUNT(*) FROM Randevular WHERE Tarih = CAST(GETDATE() AS date)", conn);
                lblBugunkuRandevu.Text = cmdBugun.ExecuteScalar().ToString();

                // Bekleyen ödeme sayısı
                SqlCommand cmdBekleyen = new SqlCommand("SELECT COUNT(*) FROM OdemeKayitlari WHERE OdemeDurumu = 'Bekliyor'", conn);
                lblBekleyenOdeme.Text = cmdBekleyen.ExecuteScalar().ToString();

                // Son eklenen 5 hasta listesi
                SqlDataAdapter daHasta = new SqlDataAdapter("SELECT TOP 5 AdSoyad, Telefon, Email FROM Hastalar ORDER BY HastaID DESC", conn);
                DataTable dtHasta = new DataTable();
                daHasta.Fill(dtHasta);
                dataGridSonHastalar.DataSource = dtHasta;

                // Son eklenen 5 randevu listesi
                SqlDataAdapter daRandevu = new SqlDataAdapter(@"
                    SELECT k.Ad, k.Soyad, h.TCNo, h.Telefon, h.Email
                    FROM Hastalar h
                    JOIN Kullanicilar k ON h.KullaniciID = k.KullaniciID
                    ORDER BY h.HastaID DESC
                    OFFSET 0 ROWS FETCH NEXT 5 ROWS ONLY;", conn);
                DataTable dtRandevu = new DataTable();
                daRandevu.Fill(dtRandevu);
                dataGridSonRandevular.DataSource = dtRandevu;
            }
        }
        private void tabGenel_Enter(object sender, EventArgs e)
        {
            GenelGorunumYukle();
        }

    }
}


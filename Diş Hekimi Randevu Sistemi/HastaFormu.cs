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
    public partial class HastaFormu : Form
    {
        private int _HastaID;
        private string _kullaniciAdi;
        public HastaFormu()
        {
            InitializeComponent();
        }
        private int kullaniciID;
        private string kullaniciAdi;

        public HastaFormu(int kullaniciID, string kullaniciAdi, int HastaID)
        {
            InitializeComponent();
            this.kullaniciID = kullaniciID;
            this.kullaniciAdi = kullaniciAdi;
            this._HastaID = HastaID;
            _HastaID = HastaID;
            _kullaniciAdi = kullaniciAdi;

            lblKullaniciAdi.Text = "Hoş geldiniz, " + kullaniciAdi;
        }
        private void HastaFormu_Load(object sender, EventArgs e)
        {
            HekimListesiGetir();
            HizmetListesiGetir();

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
            
        }
        private void HekimListesiGetir()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT HekimID, Ad + ' ' + Soyad AS AdSoyad FROM DisHekimleri", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbHekim.DataSource = dt;
                cmbHekim.DisplayMember = "AdSoyad";
                cmbHekim.ValueMember = "HekimID";
            }
        }
        private void HizmetListesiGetir()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT HizmetID, Ad FROM Hizmetler", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbHizmet.DataSource = dt;
                cmbHizmet.DisplayMember = "Ad";
                cmbHizmet.ValueMember = "HizmetID";
            }
        }
        private void dtpTarih_ValueChanged(object sender, EventArgs e)
        {
            if (cmbHekim.SelectedValue != null)
            {
                int seciliHekimID = Convert.ToInt32(cmbHekim.SelectedValue);
                DateTime secilenTarih = dtpTarih.Value.Date;

                MusaitSaatleriGetir(seciliHekimID, secilenTarih);
            }
        }

        private void MusaitSaatleriGetir(int hekimID, DateTime tarih)
        {// Ön tanımlı tüm saatler
            List<string> tumSaatler = new List<string> { "09:00", "10:00", "11:00", "13:00", "14:00", "15:00" };
            List<string> doluSaatler = new List<string>();

            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT Saat FROM Randevular WHERE HekimID=@HekimID AND Tarih=@Tarih", conn))
            {
                cmd.Parameters.AddWithValue("@HekimID", hekimID);
                cmd.Parameters.AddWithValue("@Tarih", tarih.Date);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    doluSaatler.Add(dr["Saat"].ToString());
                }
                

                conn.Close();
            }

            // Müsait saatleri hesapla
            var musaitSaatler = tumSaatler.Except(doluSaatler).ToList();

            // ComboBox'a ekle
            cmbSaat.DataSource = musaitSaatler;

            // Dolu saatleri DataGridView'e ekle
            DataTable dtDolu = new DataTable();
            dtDolu.Columns.Add("Dolu Saatler");
            foreach (var saat in doluSaatler)
            {
                dtDolu.Rows.Add(saat);
            }
            dgvMusaitSaatler.DataSource = dtDolu;

            // Eğer boş saat yoksa uyarı ver
            if (musaitSaatler.Count == 0)
            {
                MessageBox.Show("Seçilen gün için boş saat bulunmamaktadır!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnDurumKaydet_Click(object sender, EventArgs e)
        {
            if (cmbHekim.SelectedValue != null && cmbHizmet.SelectedValue != null && cmbSaat.SelectedItem != null)
            {
                string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_RandevuEkleGuncelle", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@RandevuID", 0); // yeni kayıt için 0
                    cmd.Parameters.AddWithValue("@KullaniciID", _HastaID); // giriş yapan hasta ID
                    cmd.Parameters.AddWithValue("@HekimID", Convert.ToInt32(cmbHekim.SelectedValue));
                    cmd.Parameters.AddWithValue("@HizmetID", Convert.ToInt32(cmbHizmet.SelectedValue));
                    cmd.Parameters.AddWithValue("@Tarih", dtpTarih.Value.Date);
                    cmd.Parameters.AddWithValue("@Saat", TimeSpan.Parse(cmbSaat.SelectedItem.ToString()));
                    cmd.Parameters.AddWithValue("@Durum", "Beklemede");

                    conn.Open();
                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Randevu başarıyla oluşturuldu!");
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Hata: " + ex.Message);
                    }
                }

                MusaitSaatleriGetir(Convert.ToInt32(cmbHekim.SelectedValue), dtpTarih.Value.Date);
            }
        }

        private void RandevularimiGetir()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"SELECT r.RandevuID,
                                                    dh.Ad + ' ' + dh.Soyad AS HekimAdi,
                                                    h.Ad AS HizmetTuru,
                                                    r.Tarih,
                                                    r.Saat,
                                                    r.Durum
                                             FROM Randevular r
                                             JOIN DisHekimleri dh ON r.HekimID = dh.HekimID
                                             JOIN Hizmetler h ON r.HizmetID = h.HizmetID
                                             WHERE r.KullaniciID = @HastaID
                                             ORDER BY r.Tarih DESC, r.Saat ASC", conn))
            {
                cmd.Parameters.AddWithValue("@HastaID", _HastaID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRandevular.DataSource = dt;

                // RandevuID sütununu gizlemek istersen:
                if (dgvRandevular.Columns.Contains("RandevuID"))
                    dgvRandevular.Columns["RandevuID"].Visible = false;
            }
        }

        private void tabPage2_Enter(object sender, EventArgs e)
        {
            RandevularimiGetir();
            label3.Text = "Hoş geldiniz, " + kullaniciAdi;
        }

        private void guna2TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
        private void btnRandevuIptal_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.CurrentRow != null)
            {
                int seciliRandevuID = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells["RandevuID"].Value);

                string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("sp_RandevuIptal", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RandevuID", seciliRandevuID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("Randevu iptal edildi.");
                RandevularimiGetir2(); // DataGridView’i güncelle
            }
            else
            {
                MessageBox.Show("Lütfen iptal etmek istediğiniz randevuyu seçin.");
            }
        }

        private void tabPage3_Enter(object sender, EventArgs e)
        {
            RandevularimiGetir2();
        }
        private void RandevularimiGetir2()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"SELECT r.RandevuID,
                                                    dh.Ad + ' ' + dh.Soyad AS HekimAdi,
                                                    h.Ad AS HizmetTuru,
                                                    r.Tarih,
                                                    r.Saat,
                                                    r.Durum
                                             FROM Randevular r
                                             JOIN DisHekimleri dh ON r.HekimID = dh.HekimID
                                             JOIN Hizmetler h ON r.HizmetID = h.HizmetID
                                             WHERE r.KullaniciID = @HastaID
                                             ORDER BY r.Tarih DESC, r.Saat ASC", conn))
            {
                cmd.Parameters.AddWithValue("@HastaID", _HastaID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                guna2DataGridView1.DataSource = dt;

                // RandevuID sütununu gizlemek istersen:
                if (guna2DataGridView1.Columns.Contains("RandevuID"))
                    guna2DataGridView1.Columns["RandevuID"].Visible = false;
                foreach (DataGridViewRow row in guna2DataGridView1.Rows)
                {
                    if (row.Cells["Durum"].Value != null && row.Cells["Durum"].Value.ToString() == "İptal")
                    {
                        row.DefaultCellStyle.BackColor = Color.Red;
                        row.DefaultCellStyle.ForeColor = Color.White;
                    }
                }
            }
        }

        private void grpOdemeYap_Click(object sender, EventArgs e)
        {

        }
        private void OdemelerimiGetir()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT o.OdemeID, o.RandevuID, r.Tarih AS RandevuTarihi, 
                   h.Ad + ' ' + h.Soyad AS HekimAdi, 
                   hz.Ad AS HizmetAdi,
                   o.Tutar, o.OdemeDurumu, o.Notlar
            FROM OdemeKayitlari o
            JOIN Randevular r ON o.RandevuID = r.RandevuID
            JOIN DisHekimleri h ON r.HekimID = h.HekimID
            JOIN Hizmetler hz ON r.HizmetID = hz.HizmetID
            WHERE o.HastaID = @HastaID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@HastaID", _HastaID);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvOdemelerim.DataSource = dt;

                    // Renk kodlama
                    foreach (DataGridViewRow row in dgvOdemelerim.Rows)
                    {
                        if (row.Cells["OdemeDurumu"].Value?.ToString() == "Ödendi")
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        else if (row.Cells["OdemeDurumu"].Value?.ToString() == "Bekliyor")
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                }
            }
        }

        private void dgvOdemelerim_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOdemelerim.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvOdemelerim.SelectedRows[0];
                txtRandevuID.Text = row.Cells["RandevuID"].Value.ToString();
                txtTutar.Text = row.Cells["Tutar"].Value.ToString();
                cmbOdemeDurumu.SelectedItem = row.Cells["OdemeDurumu"].Value.ToString();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRandevuID.Text))
            {
                MessageBox.Show("Lütfen bir ödeme seçin!");
                return;
            }

            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_OdemeEkleGuncelle", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OdemeID", DBNull.Value); // Güncelleme için ID gönderebilirsin
                cmd.Parameters.AddWithValue("@RandevuID", Convert.ToInt32(txtRandevuID.Text));
                cmd.Parameters.AddWithValue("@HastaID", _HastaID);
                cmd.Parameters.AddWithValue("@Tutar", Convert.ToDecimal(txtTutar.Text));
                cmd.Parameters.AddWithValue("@OdemeDurumu", cmbOdemeDurumu.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Tarih", DateTime.Now.Date);
                cmd.Parameters.AddWithValue("@Notlar", txtNotlar.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Ödeme bilgisi kaydedildi!");
            OdemelerimiGetir(); // Grid yenile
        }

        private void tabPage4_Enter(object sender, EventArgs e)
        {
            OdemelerimiGetir();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click_1(object sender, EventArgs e)
        {

        }
        private void RandevuGecmisiGetir()
        {
            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"SELECT 
                                                r.RandevuID,
                                                r.Tarih,
                                                h.Ad AS HizmetAdi,
                                                d.Ad + ' ' + d.Soyad AS HekimAdi,
                                                h.Fiyat,
                                                r.Durum
                                            FROM Randevular r
                                            JOIN Hizmetler h ON r.HizmetID = h.HizmetID
                                            JOIN DisHekimleri d ON r.HekimID = d.HekimID
                                            WHERE r.KullaniciID = @HastaID
                                            ORDER BY r.Tarih DESC", conn))
            {
                cmd.Parameters.AddWithValue("@HastaID", _HastaID); // Giriş yapan hastanın ID'si
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRandevuGecmisi.DataSource = dt;

                // Renk kodlama
                foreach (DataGridViewRow row in dgvRandevuGecmisi.Rows)
                {
                    if (row.Cells["Durum"].Value != null)
                    {
                        string durum = row.Cells["Durum"].Value.ToString();
                        if (durum == "Onaylandı")
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        else if (durum == "Bekliyor")
                            row.DefaultCellStyle.BackColor = Color.Khaki;
                        else if (durum == "İptal")
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                }
            }
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            DateTime tarih = dtpTarihFiltre.Value.Date;

            string query = @"SELECT r.RandevuID, r.Tarih, h.Ad AS HizmetAdi, d.Ad + ' ' + d.Soyad AS HekimAdi,
                            h.Fiyat, r.Durum
                     FROM Randevular r
                     JOIN Hizmetler h ON r.HizmetID = h.HizmetID
                     JOIN DisHekimleri d ON r.HekimID = d.HekimID
                     WHERE r.KullaniciID = @HastaID
                       AND r.Tarih = @Tarih
                     ORDER BY r.Tarih DESC";

            string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@HastaID", _HastaID);
                cmd.Parameters.AddWithValue("@Tarih", tarih);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRandevuGecmisi.DataSource = dt;

                // Renk kodlama
                foreach (DataGridViewRow row in dgvRandevuGecmisi.Rows)
                {
                    if (row.Cells["Durum"].Value != null)
                    {
                        string d = row.Cells["Durum"].Value.ToString();
                        if (d == "Onaylandı")
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        else if (d == "Bekliyor")
                            row.DefaultCellStyle.BackColor = Color.Khaki;
                        else if (d == "İptal")
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                    }
                }
            }
        }

        private void tabPage1_Enter(object sender, EventArgs e)
        {
            RandevuGecmisiGetir();
        }
    }
}

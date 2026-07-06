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
    public partial class DisHekimiFormu : Form
    {
        string connectionString = "Data Source=HUSEYIN\\SQLEXPRESS;Initial Catalog=OnlineRandevuSistemi;Integrated Security=True";
        private int kullaniciID;
        private string kullaniciAdi;
        private int _hekimID;
        public DisHekimiFormu(int kullaniciID, string kullaniciAdi, int hekimID)
        {
            InitializeComponent();
            this.kullaniciID = kullaniciID;
            this.kullaniciAdi = kullaniciAdi;
            this._hekimID = hekimID;
            lblKullaniciAdi.Text = "Hoş geldiniz, " + kullaniciAdi;
            
        }

        private void DisHekimiFormu_Load(object sender, EventArgs e)
        {
            RandevularimiGetir();
            HastalarimiGetir();

            cmbDurum.Items.AddRange(new string[] { "Bekliyor", "Tamamlandı", "İptal" });
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }
        private void RandevularimiGetir()
        {
                            string query = @"
                SELECT r.RandevuID,
                       h.AdSoyad AS HastaAdiSoyadi,
                       r.Tarih,
                       r.Saat,
                       hiz.Ad AS HizmetTuru,
                       r.Durum
                FROM Randevular r
                JOIN Hastalar h ON r.KullaniciID = h.KullaniciID
                JOIN Hizmetler hiz ON r.HizmetID = hiz.HizmetID
                WHERE r.HekimID = @HekimID
                ORDER BY r.Tarih DESC, r.Saat DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@HekimID", _hekimID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

               

                dgvRandevularim.AutoGenerateColumns = true;
                dgvRandevularim.DataSource = dt;
            }
        }

        private void HastalarimiGetir()
        {
                    string query = @"
                        SELECT DISTINCT h.TCNo, h.AdSoyad, h.Telefon, h.Email
            FROM Randevular r
            JOIN Hastalar h ON r.KullaniciID = h.KullaniciID
            WHERE r.HekimID = @HekimID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@HekimID", _hekimID);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHastalarim.DataSource = dt;
            }

        }

        private void btnDurumKaydet_Click(object sender, EventArgs e)
        {
            if (dgvRandevularim.CurrentRow != null && cmbDurum.SelectedItem != null)
            {
                int seciliRandevuID = Convert.ToInt32(dgvRandevularim.CurrentRow.Cells["RandevuID"].Value);
                string yeniDurum = cmbDurum.SelectedItem.ToString();

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("UPDATE Randevular SET Durum=@Durum WHERE RandevuID=@RandevuID", conn))
                {
                    cmd.Parameters.AddWithValue("@Durum", yeniDurum);
                    cmd.Parameters.AddWithValue("@RandevuID", seciliRandevuID);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                RandevularimiGetir();
            }
        }

        private void tabPage3_Enter(object sender, EventArgs e)
        {
            RandevularimiGetir();
        }

        private void tabProgram_Enter(object sender, EventArgs e)
        {
            rdbGunluk.Checked = true;
            dtpProgramTarih.Value = DateTime.Today;
            ProgramGunuListele(DateTime.Today);
        }
        private void dtpProgramTarih_ValueChanged(object sender, EventArgs e)
        {
            if (rdbGunluk.Checked)
                ProgramGunuListele(dtpProgramTarih.Value.Date);
            else
                ProgramHaftaListele(dtpProgramTarih.Value.Date);
        }

        private void rdbGunluk_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbGunluk.Checked)
                ProgramGunuListele(dtpProgramTarih.Value.Date);
        }

        private void rdbHaftalik_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbHaftalik.Checked)
                ProgramHaftaListele(dtpProgramTarih.Value.Date);
        }
        private void ProgramGunuListele(DateTime gunTarih)
        {
            string sql = @"
                            SELECT 
                                r.RandevuID,
                                h.AdSoyad   AS Hasta,
                                r.Tarih,
                                r.Saat,
                                hiz.Ad      AS Hizmet,
                                r.Durum
                            FROM Randevular r
                            JOIN Hastalar   h   ON r.KullaniciID = h.KullaniciID
                            JOIN Hizmetler  hiz ON r.HizmetID = hiz.HizmetID
                            WHERE r.HekimID = @HekimID
                              AND r.Tarih   = @Tarih
                            ORDER BY r.Saat";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@HekimID", SqlDbType.Int).Value = _hekimID;
                cmd.Parameters.Add("@Tarih", SqlDbType.Date).Value = gunTarih.Date;

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                dgvProgram.DataSource = dt;

                if (dgvProgram.Columns["RandevuID"] != null)
                    dgvProgram.Columns["RandevuID"].Visible = false;

                lblProgramOzet.Text = $"Günlük Program: {gunTarih:dd.MM.yyyy} – {dt.Rows.Count} randevu";
            }
        }

                private static (DateTime baslangic, DateTime bitis) HaftaAraligi(DateTime referans)
                {
                    // Pazartesi başlangıç olacak şekilde
                    int diff = ((int)referans.DayOfWeek + 6) % 7; // Mon:0, Sun:6 yapar
                    DateTime bas = referans.Date.AddDays(-diff);
                    DateTime bit = bas.AddDays(6);
                    return (bas, bit);
                }

        private void ProgramHaftaListele(DateTime referans)
        {
            var (bas, bit) = HaftaAraligi(referans);

            string sql = @"
                    SELECT 
                        r.RandevuID,
                        h.AdSoyad   AS Hasta,
                        r.Tarih,
                        r.Saat,
                        hiz.Ad      AS Hizmet,
                        r.Durum
                    FROM Randevular r
                    JOIN Hastalar   h   ON r.KullaniciID = h.KullaniciID
                    JOIN Hizmetler  hiz ON r.HizmetID = hiz.HizmetID
                    WHERE r.HekimID = @HekimID
                      AND r.Tarih BETWEEN @Bas AND @Bit
                    ORDER BY r.Tarih, r.Saat";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@HekimID", SqlDbType.Int).Value = _hekimID;
                cmd.Parameters.Add("@Bas", SqlDbType.Date).Value = bas;
                cmd.Parameters.Add("@Bit", SqlDbType.Date).Value = bit;

                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                dgvProgram.DataSource = dt;

                if (dgvProgram.Columns["RandevuID"] != null)
                    dgvProgram.Columns["RandevuID"].Visible = false;

                lblProgramOzet.Text = $"Haftalık Program: {bas:dd.MM}–{bit:dd.MM} ({dt.Rows.Count} randevu)";
            }
        }

        private void guna2TabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tabIstatistik_Click(object sender, EventArgs e)
        {

        }

        private void tabIstatistik_Enter(object sender, EventArgs e)
        {
            IstatistikleriGetir();
        }
        private void IstatistikleriGetir()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 1. Toplam hasta sayısı (benzersiz)
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT COUNT(DISTINCT r.KullaniciID)
            FROM Randevular r
            WHERE r.HekimID = @HekimID", conn))
                {
                    cmd.Parameters.AddWithValue("@HekimID", _hekimID);
                    lblToplamHasta.Text = "Toplam Hasta: " + cmd.ExecuteScalar()?.ToString();
                }

                // 2. Aylık randevu sayısı (bu ay)
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT COUNT(*)
            FROM Randevular
            WHERE HekimID = @HekimID
              AND MONTH(Tarih) = MONTH(GETDATE())
              AND YEAR(Tarih) = YEAR(GETDATE())", conn))
                {
                    cmd.Parameters.AddWithValue("@HekimID", _hekimID);
                    lblAylikRandevu.Text = "Bu Ayki Randevular: " + cmd.ExecuteScalar()?.ToString();
                }

                // 3. İptal edilen randevu sayısı
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT COUNT(*)
            FROM Randevular
            WHERE HekimID = @HekimID
              AND Durum = 'İptal'", conn))
                {
                    cmd.Parameters.AddWithValue("@HekimID", _hekimID);
                    lblIptalSayisi.Text = "İptal Sayısı: " + cmd.ExecuteScalar()?.ToString();
                }

                // 4. Hizmet türüne göre dağılım
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT h.Ad AS HizmetAdi, COUNT(*) AS Sayi
            FROM Randevular r
            JOIN Hizmetler h ON r.HizmetID = h.HizmetID
            WHERE r.HekimID = @HekimID
            GROUP BY h.Ad", conn))
                {
                    cmd.Parameters.AddWithValue("@HekimID", _hekimID);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    chartHizmetDagilimi.Series.Clear();
                    chartHizmetDagilimi.ChartAreas[0].Area3DStyle.Enable3D = true; // 3D aktif
                    chartHizmetDagilimi.ChartAreas[0].Area3DStyle.Inclination = 45; // eğim
                    chartHizmetDagilimi.ChartAreas[0].Area3DStyle.Rotation = 25;   // dönüş

                    var series = chartHizmetDagilimi.Series.Add("Hizmetler");
                    series.XValueMember = "HizmetAdi";
                    series.YValueMembers = "Sayi";
                    series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

                    // 📌 Etiket ayarları
                    series.IsValueShownAsLabel = true;
                    series.Label = "#VALX: #VAL (#PERCENT{P0})";
                    series.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                    // 📌 Renkler
                    series.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.BrightPastel;

                    chartHizmetDagilimi.DataSource = dt;
                    chartHizmetDagilimi.DataBind();
                }
            }
        }

    }

}

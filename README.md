# Diş Hekimi Randevu Sistemi 🦷📅

Bu proje, bir diş kliniğinin randevu süreçlerini, hasta kayıtlarını ve hekim çalışma programlarını dijital olarak yönetmek amacıyla geliştirilmiş kapsamlı bir **C# Windows Forms** masaüstü uygulamasıdır. Arayüz tasarımında modern, şık ve dinamik bir görünüm yakalamak için **Guna UI2** ve **Bunifu** kütüphanelerinden yararlanılmıştır.

---

## 🚀 Öne Çıkan Özellikler

* **Rol Tabanlı Giriş ve Yetkilendirme:** Sistemde `Yönetici`, `Hasta` ve `Diş Hekimi` olmak üzere üç farklı kullanıcı rolü bulunur ve her rol kendi yetki alanındaki formlara yönlendirilir.
* **Beni Hatırla Özelliği:** `Properties.Settings` altyapısı kullanılarak kullanıcı adı ve şifre güvenli bir şekilde yerel hafızada saklanabilir.
* **Hekim Paneli & Randevu Durum Yönetimi:** Hekimler kendilerine atanan randevuları listeleyebilir, durumlarını (Bekliyor, Tamamlandı, İptal) güncelleyebilir ve kendilerine kayıtlı benzersiz hastaları görebilirler.
* **Günlük ve Haftalık Program Takibi:** Hekimler seçtikleri tarihe göre günlük ya da pazartesi başlangıçlı haftalık çalışma programlarını dinamik SQL sorgularıyla filtreleyebilirler.
* **Gelişmiş İstatistiksel Raporlama:** * Toplam benzersiz hasta sayısı, içinde bulunulan aya ait aylık randevu hacmi ve iptal edilen randevuların anlık takibi.
  * Alınan randevuların klinik hizmet türlerine göre (Dolgu, İmplant vb.) dağılımını gösteren **3D Destekli Pasta Grafik (Pie Chart)** raporlaması.

---

## 📸 Uygulama Ekran Görüntüleri

### 1. Kullanıcı Giriş Paneli
Kullanıcıların kendi rollerine göre (Yönetici, Hekim, Hasta) "Beni Hatırla" desteğiyle güvenli giriş yaptığı modern arayüz ekranı.
![Giriş Ekranı](Screenshots/Giris_Ekrani.png)

### 2. Hasta Kayıt ve Yönetim Paneli
Klinikten hizmet alan hastaların kimlik bilgileri, iletişim detayları ve geçmiş kayıtlarının tutulduğu yönetim alanı.
![Hasta Kayıt](Screenshots/Hasta_Kayit.png)

### 3. Diş Hekimi Yönetim Paneli
Klinik bünyesinde çalışan diş hekimlerinin uzmanlık alanları, çalışma günleri ve iletişim bilgilerinin listelendiği panel.
![Hekim Yönetimi](Screenshots/Hekim_Yonetimi.png)

### 4. Randevu Oluşturma Ekranı
Hastaların istedikleri tarihe, uygun hekime ve klinik hizmet türüne göre yeni randevu tanımlaması yaptığı alan.
![Randevu Al](Screenshots/Randevu_Al.png)

### 5. Hekim Çalışma ve Randevu Paneli
Hekimlerin kendilerine atanan günlük/haftalık randevu takvimini takip ettiği ve randevu durumlarını güncellediği ekran.
![Hekim Paneli](Screenshots/Hekim_Paneli.png)

### 6. Klinik İstatistikleri ve 3D Grafik Raporu
Klinik performansının, aktif hasta hacminin ve tedavi türlerinin 3D Pasta Grafik (Pie Chart) üzerinde görselleştirildiği raporlama alanı.
![Grafik Raporu](Screenshots/Grafik_Raporu.png)

---

## 🛠️ Kullanılan Teknolojiler ve Diller

* **Programlama Dili:** C# (.NET Framework 4.8)
* **Arayüz Bileşenleri:** Guna.UI2.WinForms & Bunifu UI
* **Veritabanı:** MS SQL Server (ADO.NET - `SqlConnection`, `SqlCommand`, `SqlDataAdapter`)
* **Veri Görselleştirme:** Windows Forms DataVisualization Chart (3D Pie Chart)

---

## 🔧 Nasıl Çalıştırılır?

1. Bu depoyu bilgisayarınıza indirin (clone).
2. Local SQL Server (SSMS) üzerinde `OnlineRandevuSistemi` adında bir veritabanı oluşturun.
3. Proje klasöründeki `Database/` dizininde yer alan `.sql` dosyasını SQL Server üzerinde çalıştırarak tabloları ve test verilerini içeri aktarın.
4. `App.config`, `Form1.cs` ve `DisHekimiFormu.cs` dosyalarında bulunan veritabanı bağlantı adresini (`connectionString`) kendi yerel SQL Server (`Data Source=...`) bilgilerinize göre güncelleyin.
5. Projeyi **Visual Studio** ile açarak `Start` butonuna basabilir veya `F5` tuşuyla uygulamayı derleyip çalıştırabilirsiniz.
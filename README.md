<div align="center">

# 🦷 Diş Hekimi Randevu Sistemi

...

</div>
### Modern, Rol Tabanlı Diş Kliniği Yönetim Sistemi

C# Windows Forms ve Microsoft SQL Server kullanılarak geliştirilen kapsamlı bir diş kliniği otomasyon sistemi.

<p>

<img src="https://img.shields.io/badge/C%23-.NET_Framework_4.8-512BD4?style=for-the-badge&logo=csharp&logoColor=white">

<img src="https://img.shields.io/badge/Windows_Forms-0078D4?style=for-the-badge">

<img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white">

<img src="https://img.shields.io/badge/ADO.NET-00599C?style=for-the-badge">

<img src="https://img.shields.io/badge/Guna_UI2-00AEEF?style=for-the-badge">

<img src="https://img.shields.io/badge/Bunifu_UI-6A1B9A?style=for-the-badge">

</p>

</div>

---

# 📖 Proje Hakkında

**Diş Hekimi Randevu Sistemi**, diş kliniklerinde gerçekleştirilen hasta kayıt, randevu planlama, ödeme takibi ve klinik yönetim süreçlerini dijital ortama taşıyan masaüstü otomasyon uygulamasıdır.

Proje **C# Windows Forms** teknolojisi kullanılarak geliştirilmiş olup veriler **Microsoft SQL Server** üzerinde güvenli şekilde saklanmaktadır.

Sistem içerisinde **Hasta**, **Diş Hekimi** ve **Yönetici** olmak üzere üç farklı kullanıcı rolü bulunmaktadır. Her kullanıcı yalnızca kendi yetkisi dahilindeki ekranlara erişebilir.

---

# 📑 İçindekiler

- [📖 Proje Hakkında](#-proje-hakkında)
- [✨ Genel Özellikler](#-genel-özellikler)
- [👤 Hasta Modülü](#-hasta-modülü)
- [👨‍⚕️ Diş Hekimi Modülü](#dis-hekimi-modulu)
- [👨‍💼 Yönetici Modülü](#yonetici-modulu)
- [🗄️ Veritabanı ER Diyagramı](#er-diyagrami)
- [📸 Uygulama Ekran Görüntüleri](#-uygulama-ekran-görüntüleri)
- [🚀 Kurulum](#kurulum)
- [💡 Gelecekte Yapılabilecek Geliştirmeler](#gelecekte-yapilabilecek-gelistirmeler)
- [👨‍💻 Geliştirici](#-geliştirici)
---

# ✨ Genel Özellikler

- 🔐 Rol tabanlı kullanıcı girişi
- 👤 Hasta kayıt sistemi
- 📅 Online randevu yönetimi
- ❌ Randevu iptal işlemleri
- 💳 Ödeme takip sistemi
- 📋 Hasta işlem geçmişi
- 👨‍⚕️ Diş hekimi çalışma programı
- 📈 Grafik destekli istatistik ekranı
- 👥 Kullanıcı yönetimi
- 🦷 Klinik hizmet yönetimi
- 📊 SQL Server tabanlı veri yönetimi
- 🎨 Modern arayüz (Guna UI2 & Bunifu)

---

# 👤 Hasta Modülü

Hasta kullanıcıları aşağıdaki işlemleri gerçekleştirebilir.

- Sisteme güvenli giriş yapabilir.
- Yeni hesap oluşturabilir.
- Diş hekimlerinden uygun tarih ve saat seçerek randevu oluşturabilir.
- Mevcut randevularını görüntüleyebilir.
- Bekleyen randevularını iptal edebilir.
- Tedavi geçmişini görüntüleyebilir.
- Ödeme bilgilerini takip edebilir.

---

<h1 id="dis-hekimi-modulu">👨‍⚕️ Diş Hekimi Modülü</h1>

Diş hekimleri kendilerine ait panel üzerinden;

- Kendilerine atanmış randevuları görüntüleyebilir.
- Randevu durumunu **Bekliyor**, **Tamamlandı** veya **İptal** olarak güncelleyebilir.
- Hastalarını listeleyebilir.
- Günlük ve haftalık çalışma programlarını görüntüleyebilir.
- Toplam hasta sayısı, aylık randevu yoğunluğu ve hizmet dağılımlarını grafiklerle analiz edebilir.

---

<h1 id="yonetici-modulu">👨‍💼 Yönetici Modülü</h1>

Yönetici paneli sistem üzerindeki tüm verileri merkezi olarak yönetmektedir.

Yönetici;

- Kullanıcı ekleme, güncelleme ve silme
- Hizmet ekleme, güncelleme ve silme
- Tüm randevuları yönetme
- Ödeme kayıtlarını yönetme
- Klinik genel verilerini görüntüleme

işlemlerini gerçekleştirebilir.



---

<h1 id="kurulum">🚀 Kurulum</h1>

1. Repoyu klonlayın.
2. SQL Server'da veritabanını geri yükleyin.
3. Connection String'i güncelleyin.
4. Gerekli NuGet paketlerini yükleyin.
5. Visual Studio ile çalıştırın.

<h1 id="gelecekte-yapilabilecek-gelistirmeler">💡 Gelecekte Yapılabilecek Geliştirmeler</h1>

- SMS/E-posta bildirimleri
- Online ödeme
- PDF raporlama
- Doktor performans raporları
- Mobil uygulama desteği


<h1 id="er-diyagrami">🗄️ Veritabanı ER Diyagramı</h1>	

Aşağıdaki diyagram sistemde kullanılan temel tablolar ve ilişkileri göstermektedir.

```text
                          KULLANICILAR
                   ┌─────────────────────┐
                   │ KullaniciID (PK)    │
                   │ Ad                  │
                   │ Soyad               │
                   │ Email               │
                   │ KullaniciAdi        │
                   │ Sifre               │
                   │ Rol                 │
                   └─────────┬───────────┘
                             │
              ┌──────────────┴──────────────┐
              │                             │
              ▼                             ▼
         HASTALAR                     DISHEKIMLERI
              │                             │
              └──────────────┬──────────────┘
                             ▼
                       RANDEVULAR
                  ┌──────────────────┐
                  │ RandevuID        │     
                  │ HastaID          │
                  │ HekimID          │
                  │ HizmetID         │
                  │ Tarih            │
                  │ Saat             │
                  │ Durum            │
                  └──────┬───────────┘
                         │
             ┌───────────┴───────────┐
             ▼                       ▼
        HIZMETLER              ODEMELER
                         │
                         ▼
                  SISTEM LOGLARI
```

---

# 📸 Uygulama Ekran Görüntüleri
## 🔐 1. Giriş Ekranı

Kullanıcıların **Hasta**, **Diş Hekimi** ve **Yönetici** rolleriyle sisteme güvenli şekilde giriş yaptığı ekrandır. "Beni Hatırla" özelliği sayesinde kullanıcı bilgileri yerel olarak saklanabilir.Eğer üyeliği yoksa kayıt ol butonu ile kayıt olabilir.

![Giriş Ekranı](Screenshots/Giris_Ekrani.png)

---

## 📝 2. Kullanıcı Kayıt

Yeni hasta/diş hekimi/yöneticilerin sisteme kayıt oluşturduğu ekrandır. Kullanıcının temel bilgileri alınarak veritabanına güvenli şekilde kaydedilir.

![Kullanıcı Kayıt](Screenshots/Kullanici_Kayit.png)

---

## 📅 3. Hasta Paneli - Randevu Al

Hastaların uygun diş hekimi, hizmet türü, tarih ve saat seçerek yeni randevu oluşturabildiği ekrandır.

![Randevu Al](Screenshots/Hasta_Formu_(RandevuAl).png)

---

## 📋 4. Hasta Paneli - Randevularım

Hastanın oluşturduğu tüm randevuların tarih, saat, hekim ve durum bilgileriyle listelendiği ekrandır.

![Randevularım](Screenshots/Hasta_Formu_(Randevularım).png)

---

## ❌ 5. Hasta Paneli - Randevu İptal

Bekleyen randevuların iptal edilmesini sağlayan ekrandır.

![Randevu İptal](Screenshots/Hasta_Formu_(Randevuİptal).png)

---

## 💳 6. Hasta Paneli - Ödeme

Hastanın ödeme geçmişi ve mevcut ödeme bilgilerinin görüntülendiği ve yeni ödeme yapabildiği ekrandır.

![Ödeme](Screenshots/Hasta_Formu_(odeme).png)

---

## 🦷 7. Hasta Paneli - İşlem Geçmişi

Hastaya uygulanan tedavi ve işlemlerin geçmiş kayıtlarını gösteren ekrandır.

![İşlem Geçmişi](Screenshots/Hasta_Formu_(İslem_Gecmisi).png)

---

## 👨‍⚕️ 8. Diş Hekimi Paneli - Randevular

Diş hekiminin kendisine ait randevuları görüntülediği ve durumlarını güncellediği ekrandır.

![Randevular](Screenshots/Dis_Hekimi_Formu_(Randevular).png)

---

## 👥 9. Diş Hekimi Paneli - Hastalar

Diş hekiminin tedavi ettiği hastaların listelendiği ekrandır.

![Hastalar](Screenshots/Dis_Hekimi_Formu_(Hastalar).png)

---

## 📆 10. Diş Hekimi Paneli - Günlük / Haftalık Program

Seçilen tarihe göre günlük veya haftalık çalışma planının görüntülendiği ekrandır.

![Program](Screenshots/Dis_Hekimi_Formu_(Günlük-HaftalıkProgram).png)

---

## 📊 11. Diş Hekimi Paneli - İstatistikler

Toplam hasta sayısı, aylık randevular ve hizmet dağılımlarının grafiklerle gösterildiği analiz ekranıdır.

![İstatistikler](Screenshots/Dis_Hekimi_Formu_(İstatistikler).png)

---

## 📌 12. Yönetici Paneli - Genel

Yöneticiye sistemin genel durumunu ve özet bilgileri sunan ana paneldir.

![Genel](Screenshots/Yonetici_Formu_(Genel).png)

---

## 👤 13. Yönetici Paneli - Kullanıcı Yönetimi

Sistemde bulunan kullanıcıların eklenmesi, güncellenmesi ve silinmesi işlemlerinin yapıldığı yönetim ekranıdır.

![Kullanıcı Yönetimi](Screenshots/Yonetici_Formu_(KullaniciYonet).png)

---

## 🦷 14. Yönetici Paneli - Hizmet Yönetimi

Klinikte sunulan hizmetlerin eklenmesi, düzenlenmesi ve silinmesini sağlayan yönetim ekranıdır.

![Hizmet Yönetimi](Screenshots/Yonetici_Formu_(HizmetYonet).png)

---

## 💰 15. Yönetici Paneli - Ödeme Yönetimi

Hasta ödemelerinin takip edildiği ve ödeme kayıtlarının yönetildiği ekrandır.

![Ödeme Yönetimi](Screenshots/YoneticiFormu_(OdemeYonet).png)

---

## 📅 16. Yönetici Paneli - Randevu Yönetimi

Sistemdeki tüm randevuların görüntülenip yönetildiği merkezi yönetim ekranıdır.

![Randevu Yönetimi](Screenshots/Yonetici_Formu_(RandevuYonet).png)


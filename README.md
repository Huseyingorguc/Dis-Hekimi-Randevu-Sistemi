# 🦷 Diş Hekimi Randevu Sistemi

> C# Windows Forms ve SQL Server kullanılarak geliştirilen rol tabanlı diş kliniği otomasyon sistemi.

## 📑 İçindekiler
- Proje Hakkında
- Özellikler
- Ekran Görüntüleri
- Veritabanı ER Diyagramı
- Kullanılan Teknolojiler
- Kurulum
- Proje Yapısı
- Gelecekte Yapılabilecek Geliştirmeler
- Geliştirici

---

# 📖 Proje Hakkında

Bu proje; hasta kayıtlarını, diş hekimlerini, randevuları, ödemeleri ve klinik hizmetlerini tek bir sistem üzerinden yönetmek amacıyla geliştirilmiştir. Uygulama C# Windows Forms ile geliştirilmiş olup SQL Server veritabanı kullanmaktadır.

## ✨ Özellikler

### 👤 Hasta
- Kayıt olma
- Güvenli giriş
- Randevu oluşturma
- Randevularımı görüntüleme
- Randevu iptal etme
- İşlem geçmişi
- Ödeme bilgileri

### 👨‍⚕️ Diş Hekimi
- Randevu listesi
- Hasta listesi
- Günlük / Haftalık program
- Randevu durumu güncelleme
- İstatistik ekranı

### 👨‍💼 Yönetici
- Kullanıcı yönetimi
- Hizmet yönetimi
- Randevu yönetimi
- Ödeme yönetimi

# 🗄️ Veritabanı ER Diyagramı

```text
KULLANICILAR
    │
    ├──────────────┐
    ▼              ▼
HASTALAR     DISHEKIMLERI
      \        /
       \      /
      RANDEVULAR
      /   |    \
HIZMETLER |  ODEMELER
           |
      SISTEM LOGLARI
```

# 📸 Uygulama Ekran Görüntüleri

> Aşağıdaki dosya adlarını GitHub'daki **Screenshots** klasöründeki gerçek dosya adlarıyla birebir aynı olacak şekilde kullanın.

1. **Giriş Ekranı** – Kullanıcıların sisteme rol bazlı giriş yaptığı ekran.
2. **Kullanıcı Kayıt** – Yeni hasta hesabı oluşturma ekranı.
3. **Hasta - Randevu Al** – Hekim, hizmet ve tarih seçilerek randevu oluşturma.
4. **Hasta - Randevularım** – Aktif ve geçmiş randevuların listesi.
5. **Hasta - Randevu İptal** – Bekleyen randevuları iptal etme.
6. **Hasta - Ödeme** – Ödeme bilgileri ve borç durumu.
7. **Hasta - İşlem Geçmişi** – Yapılan tedavi işlemlerinin listesi.
8. **Diş Hekimi - Randevular** – Hekime ait randevular.
9. **Diş Hekimi - Hastalar** – Hekimin hasta listesi.
10. **Diş Hekimi - Günlük/Haftalık Program** – Çalışma planı.
11. **Diş Hekimi - İstatistikler** – Grafik ve özet bilgiler.
12. **Yönetici - Genel** – Sistem özeti.
13. **Yönetici - Kullanıcı Yönetimi** – Kullanıcı CRUD işlemleri.
14. **Yönetici - Hizmet Yönetimi** – Hizmet CRUD işlemleri.
15. **Yönetici - Ödeme Yönetimi** – Ödeme kayıtları.
16. **Yönetici - Randevu Yönetimi** – Tüm randevuların yönetimi.

# 🛠️ Kullanılan Teknolojiler

- C# (.NET Framework 4.8)
- Windows Forms
- SQL Server
- ADO.NET
- Guna UI2
- Bunifu UI
- Newtonsoft.Json
- Chart Controls

# 📂 Proje Yapısı

```text
Forms/
Database/
Screenshots/
Properties/
Resources/
```

# 🚀 Kurulum

1. Repoyu klonlayın.
2. SQL Server'da veritabanını geri yükleyin.
3. Connection String'i güncelleyin.
4. Gerekli NuGet paketlerini yükleyin.
5. Visual Studio ile çalıştırın.

# 💡 Gelecekte Yapılabilecek Geliştirmeler

- SMS/E-posta bildirimleri
- Online ödeme
- PDF raporlama
- Doktor performans raporları
- Mobil uygulama desteği

# 👨‍💻 Geliştirici

**Hüseyin Görgüç**

Yönetim Bilişim Sistemleri Öğrencisi

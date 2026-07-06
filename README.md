\# Diş Hekimi Randevu Sistemi 🦷📅



Bu proje, bir diş kliniğinin randevu süreçlerini, hasta kayıtlarını ve hekim çalışma programlarını dijital olarak yönetmek amacıyla geliştirilmiş kapsamlı bir \*\*C# Windows Forms\*\* masaüstü uygulamasıdır\[cite: 35, 38, 39]. Arayüz tasarımında modern bir görünüm için \*\*Guna UI2\*\* ve \*\*Bunifu\*\* kütüphanelerinden yararlanılmıştır\[cite: 34, 38].



\## 🚀 Öne Çıkan Özellikler



\* \*\*Rol Tabanlı Giriş ve Yetkilendirme:\*\* Sistemde `Yönetici`, `Hasta` ve `Dis Hekimi` olmak üzere üç farklı kullanıcı rolü bulunur ve her rol kendi yetki alanındaki formlara yönlendirilir\[cite: 39].

\* \*\*Beni Hatırla Özelliği:\*\* `Properties.Settings` altyapısı kullanılarak kullanıcı adı ve şifre güvenli bir şekilde yerel hafızada saklanabilir\[cite: 34, 39].

\* \*\*Hekim Paneli \& Randevu Durum Yönetimi:\*\* Hekimler kendilerine atanan randevuları listeleyebilir, durumlarını (Bekliyor, Tamamlandı, İptal) güncelleyebilir ve kendilerine kayıtlı benzersiz hastaları görebilirler\[cite: 35].

\* \*\*Günlük ve Haftalık Program Takibi:\*\* Hekimler seçtikleri tarihe göre günlük ya da pazartesi başlangıçlı haftalık çalışma programlarını dinamik SQL sorgularıyla filtreleyebilirler\[cite: 35].

\* \*\*Gelişmiş İstatistiksel Raporlama:\*\* 

&#x20;   \* Toplam benzersiz hasta sayısı, içinde bulunulan aya ait aylık randevu hacmi ve iptal edilen randevuların takibi\[cite: 35].

&#x20;   \* Alınan randevuların klinik hizmet türlerine göre (Dolgu, İmplant vb.) dağılımını gösteren \*\*3D Destekli Pasta Grafik (Pie Chart)\*\* raporlaması\[cite: 35].



\## 🛠️ Kullanılan Teknolojiler ve Diller



\* \*\*Programlama Dili:\*\* C# (.NET Framework 4.8)\[cite: 34, 38]

\* \*\*Arayüz Bileşenleri:\*\* Guna.UI2.WinForms \& Bunifu UI\[cite: 34, 38]

\* \*\*Veritabanı:\*\* MS SQL Server (ADO.NET - `SqlConnection`, `SqlCommand`, `SqlDataAdapter`)\[cite: 34, 35]

\* \*\*Veri Görselleştirme:\*\* Windows Forms DataVisualization Chart (3D Pie Chart)\[cite: 35, 38]



\## 🔧 Nasıl Çalıştırılır?



1\. Bu depoyu bilgisayarınıza indirin (clone).

2\. Local SQL Server (SSMS) üzerinde `OnlineRandevuSistemi` adında bir veritabanı oluşturun.

3\. `App.config`, `Form1.cs` ve `DisHekimiFormu.cs` dosyalarında bulunan `connectionString` alanındaki `Data Source=...` kısmını kendi yerel SQL Server sunucu adınızla güncelleyin\[cite: 34, 35, 39].

4\. Projenin çalışabilmesi için bağımlılıklar arasında yer alan \*\*Guna.UI2\*\* ve \*\*Newtonsoft.Json\*\* paketlerinin NuGet üzerinden yüklendiğinden emin olun\[cite: 34, 38].

5\. Projeyi \*\*Visual Studio\*\* ile açarak çalıştırın\[cite: 38].


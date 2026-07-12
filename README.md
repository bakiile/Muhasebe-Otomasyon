# Muhasebe Otomasyonu

> * Visual Studio Community 2019 (16.1.1), MS SQL Server, DevExpress 19.1, C# (.NET Framework 4.7.2)
> * Bitirme Tarihi: 13.10.2019
> * Yazar: Enes Sirkecioğlu

## Teknik Genel Bakış

| Bileşen | Teknoloji |
|---------|-----------|
| UI | Windows Forms + DevExpress 19.1 (Ribbon, Grid, Reports) |
| Runtime | .NET Framework 4.7.2 |
| Veritabanı | MS SQL Server (`DbStok`) |
| Veri erişimi | LINQ to SQL (`Fonksiyonlar/StokDatabase.dbml`) |
| Çözüm dosyası | `Otomasyon/Otomasyon.sln` |

### Modüller

| Klasör | İşlev |
|--------|-------|
| `Modul_Stok` | Stok kartı, gruplar, liste, hareketler |
| `Modul_Cari` | Cari kartı, gruplar, liste, hareketler |
| `Modul_Banka` | Banka hesapları, işlemler, hareketler |
| `Modul_Kasa` | Kasa, tahsilat/ödeme, devir |
| `Modul_Fatura` | Satış faturası, listeleme, rapor |
| `Modul_Cek` | Çek yönetimi |
| `Modul_Kullanici` | Kullanıcı yönetimi |

### Mimari

```
Program.cs → frm_Login → frm_Anasayfa (Ribbon MDI)
                              ↓
                        FormYonetici → Modul_* formları
                              ↓
                   DbContextFactory → ConnectionHelper
                              ↓
                   StokDatabaseDataContext → DbStok (SQL Server)
```

## Kurulum

### Gereksinimler

- Windows 10/11
- Visual Studio 2019 veya üzeri
- .NET Framework 4.7.2 SDK
- DevExpress 19.1 (WinForms bileşenleri)
- SQL Server Express veya tam sürüm

### Veritabanı

1. SQL Server Management Studio veya `sqlcmd` ile `Database/DbStok.sql` dosyasını çalıştırın.
2. Script `DbStok` veritabanını, tabloları, görünümleri ve varsayılan admin kullanıcısını oluşturur.
3. Varsayılan giriş: **kullanıcı adı** `admin`, **şifre** `admin` (ilk girişte şifre otomatik hash'lenir).

### Bağlantı Ayarları

- Uygulama varsayılan olarak `localhost\SQLEXPRESS` üzerindeki `DbStok` veritabanına bağlanır.
- Giriş ekranındaki bağlantı ayarlarından sunucu, veritabanı ve SQL kimlik bilgileri değiştirilebilir.
- Ayarlar `CustomConnectionString` kullanıcı ayarına kaydedilir ve tüm formlar `DbContextFactory` üzerinden bu bağlantıyı kullanır.

### Derleme

1. `Otomasyon/Otomasyon.sln` dosyasını Visual Studio ile açın.
2. DevExpress 19.1 referanslarının yüklü olduğundan emin olun.
3. **Build → Build Solution** ile derleyin.
4. Çıktı: `Otomasyon/Otomasyon/bin/Debug/Otomasyon.exe`

## Güvenlik Notları

- Şifreler artık SHA-256 ile hash'lenerek saklanır (`Fonksiyonlar/PasswordHelper.cs`).
- Eski düz metin şifreler ilk başarılı girişte otomatik olarak hash'e dönüştürülür.
- Yeni kullanıcı oluştururken ve şifre güncellerken hash otomatik uygulanır.

## Bilinen Kısıtlamalar

- Uygulama yalnızca Windows üzerinde çalışır (DevExpress WinForms).
- DevExpress DLL'leri `bin/Debug` altında referans olarak bulunur; NuGet paket yönetimi kullanılmamaktadır.
- Linux/macOS ortamlarında derleme ve çalıştırma desteklenmez.

## Uygulamanın Kullanımı ve Ekran Görüntüleri

#### Giriş Sayfası
 ![Resim](ScreenShots/EkranAlintisi.JPG)
* Uygulama ilk çalıştırıldığında giriş ekranı sayfası gelmektedir.
* Giriş yapmadan önce bağlantı ayarlarından bağlanılacak veritabanı seçilebilir.
 ![Resim](ScreenShots/EkranAlintisi2.JPG)
* Yeni giriş kutusu seçilmeden giriş işlemi yapılmamaktadır.
 ![Resim](ScreenShots/EkranAlintisi3.JPG)
* Uygulamaya giriş yapıldığında yukarıdaki görseldeki gibi ekran açılacaktır.
* Uygulamanın sol üst köşesinde bulunan butona basınca kullanıcı yönetim paneli açılmaktadır.
* Listeleme işlemi 'gridControl' aracı ve Linq kodları kullanılarak yapılmaktadır.
 ![Resim](ScreenShots/EkranAlintisi3-1.JPG)
 * Yukarıdaki yönetim panelinde kullanıcı ekleme, silme ve güncelleme işlemleri yapılmaktadır.

#### Stok İşlemleri
###### Stok Kartı
* Stok Kartı formu herhangi bir stok eklemek veya güncellemek için kullanılır.
![Resim](ScreenShots/EkranAlintisi4.JPG)
* Stok Kodu alanının butonundan bir stok seçilirse güncelleme ve silme işlemleri aktif hale gelmektedir.
* Grup Kodu alanının butonundan grup seçilerek stoğun grubu değiştirilebilir.
![Resim](ScreenShots/EkranAlintisi4-1.JPG)
* Herhangi bir işlem yapılmadan önce onay mesajı gösterilmektedir. Bu onay sorusunun cevabına göre işlemler devam etmektedir.
![Resim](ScreenShots/EkranAlintisi4-2.JPG)
* İşlemler başarılı olursa veya hata alınırsa bunların da mesajları gösterilmektedir.
![Resim](ScreenShots/EkranAlintisi4-3.JPG)

###### Stok Listesi
* Stok Listesi seçildiğinde anasayfa üzerinde pencere olarak açılmaktadır. Eğer başka
bir formdan çağrılırsa ayrı bir pencere olarak açılmaktadır.
![Resim](ScreenShots/EkranAlintisi5.JPG)

###### Stok Grupları
* Bu formda stok grupları listelenmektedir.
* Listeden herhangi bir veriye çift tıklanarak seçilirse güncelleme ve silme işlemi aktif olacaktır.
* Aramak istenen grup bilgileri girilerek arama yapılabilir. (Arama sorgusu linq komutları ile yapılmaktadır.)
* Uygulamada listelemeler için gridControl araçları kullanılmıştır.

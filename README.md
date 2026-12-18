# VetCare – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

| Bilgi | Değer |
| --- | --- |
| Öğrenci numarası | B211200581 |
| Adı soyadı | Ziad Al-Ezzi Ahmed |
| Ders grubu | A Grubu |
| Ders | Web Programlama – 2026–2027 Güz Dönemi |
| GitHub | [ziadahmed-creator/VetCare](https://github.com/ziadahmed-creator/VetCare) |

## 1. Projenin amacı

VetCare, tek bir veteriner kliniğinin hizmetlerini, hekimlerini, hayvan sahiplerini, evcil hayvan kayıtlarını, aşı geçmişini ve randevularını yönetmesini sağlayan bir ASP.NET Core MVC uygulamasıdır. Hayvan sahipleri uygun saatleri sorgulayabilir, evcil hayvanları için randevu oluşturabilir ve aşı kayıtlarını takip edebilir. Hekimler randevuları değerlendirir ve muayene notlarını kaydeder. Yönetici klinik bilgilerini ve sistem genelindeki kayıtları yönetir.

Uygulama ayrıca REST API ve Model Context Protocol (MCP) sunucusu sunar. Böylece bir MCP istemcisi, yetkili kullanıcının verileriyle çalışabilir ve randevu oluşturabilir.

## 2. Kullanılan teknolojiler

- ASP.NET Core MVC ve C# (.NET 10)
- Entity Framework Core 10, Code First, Migration ve LINQ
- SQLite
- ASP.NET Core Identity, rol bazlı yetkilendirme
- HTML5, CSS3, Bootstrap 5, JavaScript ve jQuery
- ModelContextProtocol.AspNetCore; MCP Inspector
- Git ve GitHub; Visual Studio

## 3. Kullanıcı rolleri ve işlevler

| Rol | Yetkiler |
| --- | --- |
| Admin | Yönetim paneli; hizmet, hekim, hekim müsaitliği ve klinik çalışma saatlerini yönetme; randevuları inceleme ve onaylama/reddetme; aşı kayıtlarını yönetme. |
| Veteriner | Kendisine atanmış randevuları görüntüleme, onaylama/reddetme; muayene notu kaydetme ve ilgili hastaların aşı kayıtlarını yönetme. |
| Üye | Kendi evcil hayvanlarını ekleme, görüntüleme, düzenleme ve uygun durumlarda silme; randevu alma ve bekleyen randevuları düzenleme; kendi evcil hayvanlarının aşı ve muayene kayıtlarını görüntüleme; MCP kullanımı. |

CRUD işlemleri (Create, Read, Update, Delete) hizmet, veteriner, evcil hayvan, aşı kaydı ve randevu modüllerinde uygulanır. Randevu düzenleme/silme gibi işlemler sahiplik, rol, durum ve kayıt ilişkilerine göre kısıtlanır.

## 4. Veritabanı modeli (ER diyagramı)

Aşağıdaki diyagram veritabanının mantıksal ilişkilerini gösterir. Veritabanı şeması Entity Framework Core migration dosyalarından oluşturulur.

```mermaid
erDiagram
    IDENTITY_USER ||--o{ PET : owns
    IDENTITY_USER o|--o{ VETERINARIAN : associated_with
    IDENTITY_USER }o--o{ IDENTITY_ROLE : assigned
    VETERINARIAN }o--o{ CLINIC_SERVICE : offers
    VETERINARIAN ||--o{ VETERINARIAN_AVAILABILITY : has
    PET ||--o{ VACCINATION_RECORD : has
    PET ||--o{ APPOINTMENT : receives
    VETERINARIAN ||--o{ APPOINTMENT : attends
    CLINIC_SERVICE ||--o{ APPOINTMENT : selected
    CLINIC_SETTINGS {
        int Id PK
    }
```

| Varlık | Saklanan bilgiler ve amaç |
| --- | --- |
| IdentityUser / IdentityRole | Kullanıcı hesapları, kimlik doğrulama ve roller. |
| ClinicSettings | Tek kliniğin çalışma saatleri. |
| ClinicService | Hizmet adı, açıklama, süre ve ücret. |
| Veterinarian | Hekim adı, uzmanlık alanı, iletişim bilgileri, kullanıcı hesabı ve sunabildiği hizmetler. |
| VeterinarianAvailability | Hekimin haftanın günlerine göre başlangıç ve bitiş saatleri. |
| Pet | Hayvan adı, türü, ırkı, doğum tarihi, kilosu ve sahibi. |
| VaccinationRecord | Evcil hayvan, aşı adı, aşı tarihi, sonraki doz tarihi ve notlar. |
| Appointment | Evcil hayvan, hekim, hizmet, randevu tarihi/saati, süre, ücret, durum ve muayene notu. |

Bir kullanıcı birden fazla evcil hayvana sahip olabilir. Bir hekim birden fazla hizmet verebilir ve bir hizmet birden fazla hekim tarafından verilebilir (çoktan çoğa ilişki). Her evcil hayvanın birden fazla randevusu ve aşı kaydı olabilir. Tek klinik seçildiği için klinik çalışma saatleri ayrı bir ayar tablosunda tutulur.

## 5. Uygulama mimarisi ve randevu kuralları

- **Models:** Veritabanı varlıkları ve form modelleri.
- **Data:** ApplicationDbContext, veritabanı yapılandırması, Identity ve migration dosyaları.
- **Controllers:** MVC istekleri, yönetim, yetkilendirme ve REST API uçları.
- **Views / wwwroot:** Razor görünümleri, Bootstrap arayüzü, CSS ve jQuery.
- **Services:** BookingService ve PatientRecordsService; MVC, REST API ve MCP için ortak iş kuralları.
- **Mcp:** VetCareTools; MCP araçları.

Randevu oluşturulurken seçilen hayvanın kullanıcıya ait olup olmadığı, hizmet ile hekimin uyumu, klinik ve hekim çalışma saatleri, randevunun tarihi ve süre çakışmaları kontrol edilir. Randevu bitiş zamanı hizmet süresiyle hesaplanır. Çakışma kontrolünde mevcut başlangıç ve bitiş saatleri dikkate alınır; aynı hekim veya aynı evcil hayvan için örtüşen randevular engellenir.

Yeni randevu **Pending (Bekliyor)** durumunda kaydedilir. Yetkili yönetici veya ilgili hekim randevuyu **Approved (Onaylandı)** ya da **Rejected (Reddedildi)** durumuna getirebilir. Hekim muayene notunu kaydettiğinde randevu **Completed (Tamamlandı)** durumuna geçer. Demo için durum geçişleri manuel olarak yapılır.

Formlar veri modeli doğrulaması ve istemci tarafı doğrulama mekanizmaları kullanır. Sunucu tarafında rol ve kayıt sahipliği ayrıca kontrol edilir. Fiyat ve süre sunucu tarafındaki hizmet bilgileriyle belirlenir.

## 6. REST API

API, veritabanı sorgularında LINQ ve veri aktarımında DTO kullanır. Web arayüzündeki uygun saat arama işlemi API ile iletişim kurar.

| HTTP yöntemi ve uç | Açıklama |
| --- | --- |
| GET `/api/vetcare/services` | Hizmetleri, süreleri ve ücretleri listeler. |
| GET `/api/vetcare/veterinarians?serviceId=1` | Seçilen hizmeti verebilen hekimleri filtreler. |
| GET `/api/vetcare/availability?serviceId=1&date=2026-12-21` | Seçilen tarih ve hizmet için uygun hekim ve saatleri listeler. |
| GET `/api/vetcare/vaccinations/1` | Oturum açmış üyenin kendisine ait evcil hayvanının aşı kayıtlarını döndürür. |

### Örnek istek ve gerçek test cevabı

```http
GET /api/vetcare/services HTTP/1.1
Host: localhost:7077
Accept: application/json
```

Başarılı cevap: **200 OK**. Demo veritabanı ile alınan örnek JSON:

```json
[
  {"id":1,"name":"General Examination","durationMinutes":30,"price":600.0},
  {"id":2,"name":"Vaccination","durationMinutes":20,"price":750.0},
  {"id":3,"name":"Dental Cleaning","durationMinutes":45,"price":1500.0},
  {"id":4,"name":"Surgery","durationMinutes":90,"price":3500.0}
]
```

![REST API hizmet listesi](docs/screenshots/rest-services.png)

Uygun olmayan veya eksik parametreler için 400, bulunamayan ya da kullanıcıya ait olmayan ilgili kayıtlar için 404 durum kodu kullanılır. Diğer üye hesabıyla yapılan aşı kaydı sorgusunun sonucu:

![Başka kullanıcıya ait aşı kaydına erişim engeli](docs/screenshots/rest-privacy.png)

## 7. MCP (Model Context Protocol) entegrasyonu

MCP sunucusu `/mcp` adresinde Streamable HTTP üzerinden çalışır. MCP uç noktası geçici Bearer erişim belirteci ve Üye rolüyle korunur. Kimliği doğrulanmış kullanıcı için kendi kayıtlarına erişim sınırı uygulanır. Erişim belirteci 30 dakika geçerlidir. MVC'de kullanılan ortak servisler MCP tarafında da kullanılır.

| Araç | Parametreler | İşlev |
| --- | --- | --- |
| `uygun_saatler` | `hizmetId`, `tarih` | Tarihe ve hizmete uygun hekim/saatleri getirir. |
| `asi_takvimi` | `hayvanAdi` | Üyenin kendi hayvanına ait aşı kayıtlarını ve sonraki doz tarihlerini getirir. |
| `randevu_olustur` | `hayvanAdi`, `hekimId`, `hizmetId`, `tarihSaat` | Uygunluk ve sahiplik kontrollerinden sonra bekleyen randevu oluşturur; veri yazan araçtır. |

### MCP Inspector ile deneme

1. Uygulamayı çalıştırıp Üye hesabıyla giriş yapın.
2. **MCP Access** sayfasında **Generate Access Token**, sonra **Copy Authorization Header** düğmesine basın.
3. Node.js kurulu bir PowerShell terminalinde `npx @modelcontextprotocol/inspector` komutuyla Inspector'ı başlatın.
4. Streamable HTTP bağlantısında çalışmakta olan uygulamanın `https://localhost:7077/mcp` adresini kullanın.
5. Custom Headers alanında `Authorization` anahtarına kopyalanan Bearer değerini yapıştırın ve bağlanın. Belirteci kaydetmeyin veya paylaşmayın.
6. Tools ekranından araçları seçerek çalıştırın. Demo örneği: `asi_takvimi` için `hayvanAdi = Pamuk`.

MCP Inspector ile üç aracın listelendiği ve aşı sorgusunun gerçek JSON sonucu:

![MCP Inspector – asi_takvimi sonucu](docs/screenshots/mcp-inspector.png)

Randevu oluşturma işlemi denendikten sonra web arayüzünde görülen bekleyen randevular (geliştirme aşamasındaki ekran görüntüsü):

![MCP denemesi sonrasında web arayüzündeki randevular](docs/screenshots/mcp-appointments.png)

## 8. Uygulama ekran görüntüleri

Aşağıdaki ekran görüntüleri yerel demo uygulamasından alınmıştır. Kayıtlar örnek verilerdir.

### Ana sayfa

![VetCare ana sayfası](docs/screenshots/home.png)

### Yönetim paneli

![Admin paneli ve kayıt sayıları](docs/screenshots/admin.png)

### Evcil hayvan ve aşı kayıtları

![My Pets ekranı](docs/screenshots/pets.png)

![Aşı kayıtları](docs/screenshots/vaccinations.png)

### Üye randevu ekranı

![Randevu listesi](docs/screenshots/appointments.png)

### Veteriner kontrol paneli

![Onay, ret ve tamamlanan randevu ile muayene notu](docs/screenshots/veterinarian.png)

## 9. Kurulum ve çalıştırma

Gereksinimler: .NET 10 hedefini destekleyen SDK, Git ve isteğe bağlı olarak Visual Studio. MCP Inspector denemesi için Node.js/npm gereklidir. Aşağıdaki komutlar Windows PowerShell içindir.

```powershell
git clone https://github.com/ziadahmed-creator/VetCare.git
cd VetCare
dotnet restore
```

EF aracı sistemde kurulu değilse:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

SQLite veritabanını migration dosyalarıyla oluşturun:

```powershell
dotnet ef database update
```

Yönetici hesabını yerel geliştirme ayarlarına tanımlayın. Parola olarak dersin proje yönergesinde belirtilen demo yönetici parolasını girin. Parola veya API belirteci GitHub deposunda tutulmaz.

```powershell
dotnet user-secrets set "DemoAdmin:Email" "B211200581@sakarya.edu.tr"
dotnet user-secrets set "DemoAdmin:Password" (Read-Host "Demo yonetici parolasi")
dotnet dev-certs https --trust
dotnet run --launch-profile https
```

Tarayıcıda terminalin gösterdiği HTTPS adresini açın. Visual Studio'da da HTTPS çalıştırma profili kullanılabilir. SQLite bağlantısı yerel `VetCare.db` dosyasını kullanır.

Yeni veritabanı örnek kayıtları içermeyebilir. Yönergeye uygun yönetici hesabıyla giriş yaparak klinik çalışma saatleri, klinik hizmetleri, veteriner hekim ve müsaitlik bilgilerini tanımlayın. Üye kaydı oluşturun, bir evcil hayvan ekleyin ve örnek randevu alın. Veteriner hesabını oluşturup yönetici üzerinden ilgili hekim kaydıyla ilişkilendirin. Bu şekilde demo verileri yeniden oluşturulabilir.

## 10. Gerçekleştirilen kontroller

| Manuel test | Gözlenen sonuç |
| --- | --- |
| Uygulama derleme | Başarılı. |
| Kayıt, giriş ve rol bazlı yönetim | Üye, veteriner ve yönetici ekranları açıldı; yetkisiz yönetim erişimi engellendi. |
| Evcil hayvan ve aşı kaydı | Pamuk ve Rabies aşı kaydı görüntülendi. |
| Randevu oluşturma / müsaitlik | Uygun saat için randevu oluşturuldu; hekimin uygun olmadığı zaman reddedildi. |
| Çakışan randevu | Aynı hekim ve aynı saat için ikinci randevu reddedildi. |
| Randevu durumları | Onaylandı, reddedildi ve tamamlandı; muayene notu kaydedildi. |
| REST API | Hizmetler JSON olarak döndü. |
| REST API sahiplik | Farklı üyenin aşı kaydı isteği 404 döndürdü. |
| MCP | Inspector'a bağlantı sağlandı; üç araç görüntülendi; aşı sorgusu ve randevu oluşturma denendi. |

## 11. Sonuç

VetCare projesi, veteriner kliniği randevularını ve hasta kayıtlarını MVC arayüzü, REST API ve MCP entegrasyonu ile bir araya getirir. Rol bazlı yetkilendirme, randevu çakışma kontrolleri ve ortak servis katmanı temel işlevleri destekler. Uygulama ders kapsamında yerel gösterim amacıyla geliştirilmiştir; gerçek bir klinikte kullanımdan önce kapsamlı güvenlik, eşzamanlılık, zaman ve kullanıcı senaryosu testlerinin artırılması gerekir.

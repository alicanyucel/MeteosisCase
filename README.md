# Sehir Project

Bu proje örnek bir C# ASP.NET Core Web API uygulaması içerir ve MySQL veritabanında `meteosis` şeması ile `sehir` tablosunun temel verilerini sağlar. Ayrıca Docker ve docker-compose konfigürasyonları mevcuttur.

Özellikler:
- MySQL üzerinde `meteosis` veritabanı
- `Sehir` tablosu (10 adet data sütunu: Data1..Data10) ve örnek veri (ankara, istanbul, izmir)
- Web API: şehir listesi, seçilen şehir verileri ve istatistikler (max, min, average, std, count)
- Dockerfile ve docker-compose ile kolay kurulum

Nasıl çalıştırılır

1) Docker ile (önerilen)

- Docker ve docker-compose kurulu olduğundan emin olun.
- Proje kök dizininde aşağıdaki komutu çalıştırın:

  docker compose up --build

- API artık `http://localhost:5000` üzerinden ulaşılabilir.
  - Swagger UI: `http://localhost:5000/swagger`
  - Örnek uç noktalar:
    - `GET /api/sehir` — şehirlerin id ve isim listesini döner
    - `GET /api/sehir/{id}` — seçilen şehrin data dizisini ve istatistiklerini döner

2) Lokal olarak (dotnet)

- .NET 6 SDK yüklü olmalıdır.
- `SehirService` dizinine gidip:

  dotnet run

- Uygulama `http://localhost:5000` üzerinde çalışacaktır.

Veritabanı ve migration

- Uygulama ilk başladığında EF Core migrations ile veritabanını oluşturur ve `OnModelCreating` ile seed edilen verileri ekler.

Notlar

- İstenirse Windows Forms veya ayrı bir .exe uygulaması eklenebilir. Bu repo temel olarak web servisi ve Docker yapılandırmasını içerir.
- Eğer proje Windows Form .exe olarak teslim edilmesi gerekiyorsa, bunu ekleyebiliriz. Şu anki teslimat web tabanlı servis + Docker içerir.


Proje dosyaları önemli noktalar

- `SehirService/Models/Sehir.cs` — Entity model
- `SehirService/Data/SehirContext.cs` — EF Core DbContext ve seed verileri
- `SehirService/Controllers/SehirController.cs` — API uç noktaları
- `SehirService/Dockerfile` — Web API için Dockerfile
- `docker-compose.yml` — MySQL ve Web API servislerini başlatır

İletişim

Daha fazla özellik veya Windows Forms .exe isteğiniz varsa belirtin, ekleyip README ve docker-compose konfigurasyonunu güncellerim.

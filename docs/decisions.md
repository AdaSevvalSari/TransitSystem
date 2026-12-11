# Tasarım Kararları

Projede verdiğim önemli kararları ve nedenlerini burada tutuyorum.

---

## 1. .NET 8 yerine .NET 10

- **Karar:** Proje .NET 10 (LTS) ile yazıldı.
- **Neden:** .NET 8'in desteği 10 Kasım 2026'da bitti. .NET 10 da LTS sürümü ve Kasım 2028'e kadar destekleniyor. Raporda kullanılan kütüphanelerin hepsinin .NET 10 sürümü mevcut.
- **Etkisi:** Kod yapısı rapordakiyle aynı kalıyor, sadece hedef sürüm `net10.0`.

## 2. Veritabanı: PostgreSQL 18

- **Karar:** Rapordaki gibi PostgreSQL kullanıldı, sürüm olarak en güncel kararlı sürüm olan 18 seçildi.
- **Neden:** EF Core 10 ile uyumlu Npgsql sağlayıcısı mevcut. PG 15 ve sonrasında `public` şemasına ayrıca yetki vermek gerekiyor, bu yüzden kurulumda `GRANT ALL ON SCHEMA public` çalıştırıldı.

## 3. Katmanlı yapı

- **Karar:** Solution dört projeden oluşuyor: `Api`, `Core`, `Infrastructure`, `Tests`.
- **Neden:** Veritabanı kodu (`Infrastructure`) ile iş kuralları (`Core`) ayrı duruyor. `Api` sadece HTTP tarafıyla ilgileniyor. Bu sayede iş kuralları veritabanı olmadan test edilebiliyor.

## 4. Controller tabanlı API ve Swashbuckle

- **Karar:** Minimal API yerine Controller kullanıldı (`--use-controllers`). Swagger için raporda geçen Swashbuckle paketi kullanıldı.
- **Neden:** Rapordaki Controller → Service → Repository yapısına birebir uyuyor.
- **Not:** Şablonla gelen `Microsoft.AspNetCore.OpenApi` paketi kaldırıldı. Swashbuckle zaten bu işi yapıyor ve paket bağımlılığı güvenlik uyarısı (NU1903) veriyordu.

## 5. Bağlantı dizesi: User Secrets

- **Karar:** Veritabanı şifresi `appsettings.json` içinde değil, User Secrets'ta tutuluyor.
- **Neden:** Repo herkese açık. `appsettings` dosyaları Git'e girdiği için şifre orada olursa herkes görür. User Secrets dosyası proje klasörünün dışında duruyor ve Git'e hiç girmiyor.

## 6. Loglama: Serilog

- **Karar:** Varsayılan logger yerine Serilog kullanıldı, ayarlar `appsettings.json` içindeki `Serilog` bölümünden okunuyor.
- **Neden:** Log seviyeleri koddan değil ayar dosyasından değiştirilebiliyor. Simülasyon servisi geldiğinde logları takip etmek kolaylaşacak.

## 7. Açılışta veritabanı bağlantı kontrolü

- **Karar:** Uygulama açılırken PostgreSQL'e bir bağlantı açılıp kapatılıyor, sonuç loglanıyor.
- **Neden:** Bağlantı ayarı yanlışsa bunu ilk istekte değil, uygulama açılır açılmaz görmek için.

## 8. Health check (raporda yok, ekstra)

- **Karar:** `/health` adresi eklendi, uygulama ayaktaysa `Healthy` döner.
- **Neden:** Şablon dosyaları silindikten sonra API'de test edilecek bir adres kalmadı. İlk controller'lar gelene kadar uygulamanın çalışıp çalışmadığını buradan kontrol ediyorum.

# MQTT IoT Cihaz İzleme ve Yönetim Paneli

BİL387 Web Tasarımı ve Uygulamaları dersi projesi.

IoT cihazları ölçümlerini MQTT ile gönderir. Sistem ölçümleri kaydeder, tanımlanan kurallara göre alarm üretir ve panelden cihazlara başlat/durdur komutu gönderir.

## Proje yapısı

| Proje | Katman | İçerik |
|---|---|---|
| `MqttPanel.Core` | Ortak | Entity'ler (`Device`, `Telemetry`, `AlarmRule`, `Alarm`), DTO'lar |
| `MqttPanel.DataAccess` | Veri | `AppDbContext` (EF Core), `IRepository<T>` / `Repository<T>` |
| `MqttPanel.Business` | İş | Servisler, alarm kontrolü, MQTT bağlantısı ve dinleyicisi |
| `MqttPanel.Api` | Sunum (Web API) | REST controller'lar, JWT, DI ayarları |
| `MqttPanel.Client` | Arayüz | React (Vite) |
| `MqttPanel.Simulator` | Test | Sahte cihaz |

Bağımlılık yönü: `Core ← DataAccess ← Business ← Api`. Arayüz sadece API ile konuşur.

## Akış

**Ölçüm:** Cihaz → Mosquitto → `MqttListener` → `TelemetryService` → `AlarmService` → PostgreSQL → React

**Komut:** React "Başlat" → API → Mosquitto → Cihaz → `status: on` → API → veritabanı → React

Panel cihazın durumunu kendisi belirlemez, cihazın bildirdiğini gösterir. Cihaz aniden kapanırsa Mosquitto onun yerine `off` yayınlar (Last Will).

## Cihaz kaydı

Her cihazın değişmeyen bir **seri numarası** vardır (ör. `SN-1001`). Cihazı admin panelden seri numarasıyla kaydeder. Kayıtlı olmayan seri numarasından gelen mesajlar yok sayılır.

## MQTT topic'leri

| Topic | Yön | Örnek |
|---|---|---|
| `devices/{seriNo}/telemetry` | Cihaz → Sunucu | `{"temperature":24.5,"humidity":40}` |
| `devices/{seriNo}/status` | Cihaz → Sunucu | `on`, `off` |
| `devices/{seriNo}/commands` | Sunucu → Cihaz | `on`, `off` |

## Alarm

Kural: metrik, `>` veya `<`, eşik (ör. sıcaklık > 30). Alarm değer eşiği **ilk aştığında** oluşur; eşiğin üstünde kaldıkça tekrar oluşmaz, normale dönüp tekrar aşarsa yeni alarm oluşur.

## Giriş ve roller

API'ye erişim JWT ile korunur. Giriş yapınca API bir token verir, arayüz her istekte bu token'ı gönderir. Token'sız istek `401` alır.

| Kullanıcı | Şifre | Rol | Yetki |
|---|---|---|---|
| `admin` | `admin123` | Admin | Her şey |
| `operator` | `op123` | User | İzleme, başlat/durdur |

Kullanıcılar `MqttPanel.Api/appsettings.json` içindeki `Users` listesindedir.

## Çalıştırma

PostgreSQL ve Mosquitto çalışıyor olmalı (ikisi de Windows servisi). Veritabanı (`mqttpanel_v2`) ilk açılışta otomatik oluşur.

En kolayı: proje kökündeki `start.bat` dosyasını çalıştır. API, arayüz ve simülatörü ayrı pencerelerde başlatır, tarayıcıyı açar. Sadece bazı cihazlar için: `start.bat SN-1001 SN-1003`.

Elle başlatmak için:

```
dotnet run --project MqttPanel.Api
cd MqttPanel.Client && npm install && npm run dev
dotnet run --project MqttPanel.Simulator
```

Simülatör 6 cihazı tek pencerede çalıştırır: `SN-1001`–`SN-1006` (sıcaklık/nem, ışık, CO₂). Her cihaz Mosquitto'ya ayrı bağlanır. Sadece bazılarını çalıştırmak için seri numaralarını ver: `-- SN-1001 SN-1003`.

Tarayıcıda `http://localhost:5200` adresini aç, panelde bir cihaza girip **Başlat**'a bas. Simülatördeki cihaz panelde kayıtlı değilse önce aynı seri numarasıyla ekle.

## API

Swagger: `http://localhost:5100/swagger`. Önce `POST /api/auth/login` ile token al, sağ üstteki **Authorize** butonuna yapıştır.

| Metot | Adres | Yetki |
|---|---|---|
| POST | `/api/auth/login` | Herkes |
| GET | `/api/devices`, `/api/devices/{id}` | Giriş yapmış |
| POST, DELETE | `/api/devices`, `/api/devices/{id}` | Admin |
| POST | `/api/devices/{id}/command/{on\|off}` | Giriş yapmış |
| GET | `/api/telemetry?deviceId=` | Giriş yapmış |
| GET | `/api/rules?deviceId=` | Giriş yapmış |
| POST, DELETE | `/api/rules`, `/api/rules/{id}` | Admin |
| GET | `/api/alarms?deviceId=` | Giriş yapmış |

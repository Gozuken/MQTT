# MQTT IoT Cihaz İzleme ve Yönetim Paneli

BİL387 Web Tasarımı ve Uygulamaları dersi projesi.

MQTT ile cihazlardan gelen ölçümleri kaydeder, tanımlanan kurallara göre alarm üretir ve cihazlara uzaktan komut gönderir.

## Proje yapısı

| Proje | Katman |
|---|---|
| `MqttPanel.Core` | Common (Entity'ler) |
| `MqttPanel.DataAccess` | Data (DbContext, Interface, Repository) |
| `MqttPanel.Business` | Business (servisler, MQTT) |
| `MqttPanel.Api` | Web API |
| `MqttPanel.Web` | View (ASP.NET Core MVC) |
| `MqttPanel.Simulator` | Test için sahte cihaz |

## Kullanılan teknolojiler

- .NET 9, ASP.NET Core Web API ve MVC
- Entity Framework Core, PostgreSQL
- MQTTnet, Mosquitto

## Çalıştırma

1. PostgreSQL ve Mosquitto çalışıyor olmalı.
2. `MqttPanel.Api/appsettings.json` içindeki bağlantı bilgilerini düzenle.
3. Projeleri çalıştır:

```
dotnet run --project MqttPanel.Api
dotnet run --project MqttPanel.Web
dotnet run --project MqttPanel.Simulator -- 1
```

4. Tarayıcıda `http://localhost:5200` adresini aç.

Veritabanı ve tablolar ilk çalıştırmada otomatik oluşturulur.

## Giriş ve roller

Kullanıcılar `appsettings.json` içindeki `Users` listesinden ilk çalıştırmada veritabanına eklenir. Şifreler hash'lenerek saklanır.

| Kullanıcı | Şifre | Rol | Yetki |
|---|---|---|---|
| `admin` | `admin123` | Admin | Her şey |
| `operator` | `op123` | User | İzleme ve başlat/durdur |

API JWT ile korunur. Web arayüzü girişte API'den token alır ve her istekte gönderir.

## MQTT topic'leri

| Topic | Yön | Örnek |
|---|---|---|
| `devices/{id}/telemetry` | Cihaz → Sunucu | `{"temperature":24.5,"humidity":40}` |
| `devices/{id}/commands` | Sunucu → Cihaz | `on`, `off` |
| `devices/{id}/status` | Cihaz → Sunucu | `on`, `off` (cihazın gerçek durumu) |

## API

API'yi denemek için Swagger: `http://localhost:5100/swagger`. Önce `POST /api/Auth/login` ile token al, sağ üstteki **Authorize** butonuna yapıştır.

| Metot | Adres |
|---|---|
| POST | `/api/auth/login` |
| GET, POST | `/api/devices` |
| GET, PUT, DELETE | `/api/devices/{id}` |
| POST | `/api/devices/{id}/command/{cmd}` |
| GET | `/api/telemetry/device/{deviceId}` |
| GET, POST | `/api/alarmrules` |
| GET, PUT, DELETE | `/api/alarmrules/{id}` |
| GET | `/api/alarms` |

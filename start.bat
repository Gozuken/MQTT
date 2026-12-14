@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"

rem Kullanım: start.bat                    (simülatör 6 cihazın hepsini başlatır)
rem           start.bat SN-1001 SN-1003    (sadece seçilen cihazlar)
set DEVICES=%*

echo MQTT Panel başlatılıyor...
echo.

rem Altyapı: Mosquitto ve PostgreSQL Windows servisi olarak çalışmalı
sc query mosquitto | findstr /c:"RUNNING" >nul || echo [UYARI] Mosquitto servisi çalışmıyor.
sc query | findstr /i "postgresql" >nul || echo [UYARI] PostgreSQL servisi çalışmıyor.

rem İlk çalıştırmada arayüz paketlerini kur
if not exist "MqttPanel.Client\node_modules" (
  echo Arayüz paketleri kuruluyor, ilk çalıştırma biraz sürebilir...
  pushd MqttPanel.Client
  call npm install
  popd
)

rem Her parça kendi penceresinde çalışır; kapatmak için pencereyi kapat
start "MQTT Panel - API" cmd /k dotnet run --project MqttPanel.Api
start "MQTT Panel - Arayüz" /d MqttPanel.Client cmd /k npm run dev
start "MQTT Panel - Simülatör" cmd /k dotnet run --project MqttPanel.Simulator -- %DEVICES%

echo API hazırlanıyor, tarayıcı birazdan açılacak...
timeout /t 12 /nobreak >nul
start "" http://localhost:5200

echo.
echo Hazır. Giriş: admin / admin123
echo Simülatör SN-1001 ... SN-1006 cihazlarını çalıştırır. Panelde bir cihaza girip Başlat'a bas.

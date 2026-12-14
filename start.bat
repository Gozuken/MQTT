@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0"

rem Kullanım: start.bat            (simülatör SN-1001 olarak başlar)
rem           start.bat SN-2000    (başka bir seri numarasıyla)
set SERIAL=%~1
if "%SERIAL%"=="" set SERIAL=SN-1001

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
start "MQTT Panel - Simülatör %SERIAL%" cmd /k dotnet run --project MqttPanel.Simulator -- %SERIAL%

echo API hazırlanıyor, tarayıcı birazdan açılacak...
timeout /t 12 /nobreak >nul
start "" http://localhost:5200

echo.
echo Hazır. Giriş: admin / admin123
echo Panelden %SERIAL% seri numaralı bir cihaz kayıtlı değilse ekle, sonra Başlat'a bas.

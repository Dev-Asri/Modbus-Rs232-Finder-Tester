# ⚡ Modbus Finder-Tester

**Endüstriyel Modbus İstemci, Otomatik Cihaz Bulucu, Protokol Analizörü, Simülatör ve Canlı İzleme Platformu**  
**Industrial Modbus Client, Auto Device Finder, Protocol Analyzer, Simulator & Live Telemetry Suite**

[![Platform](https://img.shields.io/badge/Platform-Windows%20x64%20(WPF%20%2F%20.NET%208)-0284C7)](#)
[![Language Support](https://img.shields.io/badge/Dil%20%2F%20Language-🇹🇷%20Türkçe%20%7C%20🇬🇧%20English-16A34A)](#)
[![Single File EXE](https://img.shields.io/badge/Dağıtım%20%2F%20Deployment-Tek%20Dosya%20Portable%20.EXE-7C3AED)](https://github.com/Dev-Asri/Modbus-Finder-Tester/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-F59E0B)](LICENSE)

> **Geliştirici / Developer:** Asri Akdeniz  
> **İletişim / Contact:** `asriakdeniz@gmail.com` • [www.asriakdeniz.com](https://www.asriakdeniz.com)  
> **Dil Desteği / Language Support:** 🇹🇷 **Türkçe** & 🇬🇧 **English** (Arayüz, durum mesajları ve detaylı Modbus yardım kılavuzu anlık çift dilli / Instant bilingual UI, status messages, and detailed Modbus reference manual)

---

## 🌍 İçindekiler / Table of Contents
1. [🇹🇷 Türkçe — Genel Bakış ve Tüm Özellikler](#-türkçe--genel-bakış-ve-tüm-özellikler)
   - [Öne Çıkan Özellikler](#-öne-çıkan-özellikler)
   - [Hazır Endüstriyel Cihaz Profilleri (1.766+ Register & RS-485 Bağlantı Şemaları)](#-hazır-endüstriyel-cihaz-profilleri-1766-register--rs-485-bağlantı-şemaları)
   - [Sekme ve Modül Detayları](#-sekme-ve-modül-detayları)
   - [Kurulumsuz Tek Dosya (.EXE) Kullanımı ve Derleme](#-kurulumsuz-tek-dosya-exe-kullanımı-ve-derleme)
2. [🇬🇧 English — Overview & Detailed Feature Guide](#-english--overview--detailed-feature-guide)
   - [Key Highlights](#-key-highlights)
   - [Built-in Industrial Device Profiles (1,766+ Mapped Registers & RS-485 Wiring Guides)](#-built-in-industrial-device-profiles-1766-mapped-registers--rs-485-wiring-guides)
   - [Workspace Tabs & Modules](#-workspace-tabs--modules)
   - [Portable Single-File (.EXE) Usage & Building from Source](#-portable-single-file-exe-usage--building-from-source)

---

# 🇹🇷 Türkçe — Genel Bakış ve Tüm Özellikler

**Modbus Finder-Tester**; sahadaki **Modbus RTU**, **Modbus ASCII**, **Modbus TCP** ve **Modbus RTU-over-TCP** cihazlarına bağlanmak, **haberleşme parametreleri (Baud hızı, Data biti, Parity, Stop biti, Slave ID veya IP/Port) bilinmeyen cihazları otomatik tarayarak bulmak**, hazır endüstriyel cihaz profilleriyle canlı veri izlemek/yazmak, **32-bit/64-bit Endianness (`ABCD`, `CDAB`, `BADC`, `DCBA`)** karmaşasını çözmek ve ham Hex paket trafiğini analiz etmek için geliştirilmiş kapsamlı bir mühendislik yazılımıdır.

### ✨ Öne Çıkan Özellikler

- **🇹🇷 / 🇬🇧 Tam Çift Dilli (Türkçe ve İngilizce) Arayüz & Yardım Sistemi:**
  - Üst bardaki **`TR / EN`** butonu veya **`🎨 Tema-Dil-Yardım`** sekmesi üzerinden tüm arayüz, tablolar, hata/durum mesajları ve detaylı Modbus adres yorumlama kılavuzu yeniden başlatmaya gerek kalmadan **Türkçe** ve **English** arasında anında değiştirilebilir.
- **☀️ Açık / 🌙 Koyu Tema & 📌 Her Zaman Üstte (Always-on-Top):**
  - Saha bilgisayarlarında ve pano başında yüksek okunabilirlik sağlayan **Açık (`☀️`)** ve **Koyu (`🌙`)** tema desteği.
  - **`📌 Üstte`** butonu ile PLC/SCADA yazılımlarıyla çalışırken pencereyi her zaman en üstte tutabilme.
- **📦 Kurulumsuz Tek Dosya (`Modbus Finder-Tester.exe`):**
  - Tüm `.NET 8`, `WPF`, `ScottPlot/SkiaSharp`, `SQLite` kütüphaneleri ve **8 hazır endüstriyel cihaz profili** tek bir `.exe` dosyası içine gömülüdür. Bilgisayarda `.NET` kurulu olmasa bile tek `.exe` dosyasını kopyalayıp doğrudan çalıştırabilirsiniz.
- **💾 Tüm Ayarları Otomatik Hatırlama (`user_settings.json`):**
  - Seçilen bağlantı tipi, COM port, Baud hızı, Data Bit (`8`/`7`), Parity, Stop Biti, Slave ID, aktif cihaz profili, tarama onay kutuları, adres görünümü (`0-Tabanlı` / `1-Tabanlı 40001`), aktif sekme, tema ve dil tercihleri otomatik kaydedilir; bir sonraki açılışta aynı ayarlarla açılır.
- **↔️ Fare ile Genişletilip Daraltılabilen Dikey Bölümler (`GridSplitter`):**
  - Tüm sekmelerdeki dikey paneller arasına yerleştirilen etkileşimli ayırıcılar sayesinde her bölüm fare ile istenildiği gibi daraltılıp genişletilebilir.

---

### 🏭 Hazır Endüstriyel Cihaz Profilleri (1.766+ Register & RS-485 Bağlantı Şemaları)

Programın içinde gömülü olarak gelen ve ilk açılışta otomatik yüklenen **8 hazır cihaz profili** (her profilde cihazın RS-485 A+/B- klemens numaraları, ön panel haberleşme parametre ayarları ve register açıklamaları yer alır):

| Cihaz Modeli | Üretici | Kayıt Sayısı | Varsayılan Haberleşme | RS-485 Pin / Klemens & Önemli Notlar |
| :--- | :--- | :---: | :--- | :--- |
| **Omron E5DC / E5□C Serisi** (`omron_e5dc.json`) | Omron | **217** | `9600, 8-Even-1 (veya 8-None-2), ID=1` | **Klemens 3 = B(+), Klemens 4 = A(-)**. `PSEL=Mod` yapılmalı, yazma için `CMWt=ON` (`0x2000..0x3335` 2-Byte Mod). |
| **Omron EJ1 Modüler Sıcaklık Kontrolörü** (`omron_ej1.json`) | Omron | **810** | `9600 / 38400, 8-Even-1, ID=1` | **Port B (EDU): B(+), A(-)**. 2-Byte Mod (`CH1..CH4 PV = 0x0200..0x0203`, `SP = 0x0240`). |
| **Autonics TM4 (4 Kanallı Kontrolör)** (`autonics_tm4.json`) | Autonics | **234** | `9600, 8-None-2, ID=1` | **Klemens 11 = A(+), Klemens 12 = B(-)**. `CH1 PV = 1000 (0x03E8, FC04)`, `CH1 SV = 0 (FC03/06)`. |
| **Fuji Electric PUM / PUMA-B** (`fuji_puma_pumb.json`) | Fuji Electric | **411** | `9600 / 19200, 8-None-1 / 8-Even-1, ID=1` | Üst haberleşme bus / RS-485 `(+)` ve `(-)`. `CH1 SV = 0`, `CH1 PV = 1`, `PID P = 1101`. |
| **STAUFF LPM-II-plus Partikül & Kirlilik Sensörü** (`stauff_lpm2_plus.json`) | STAUFF | **75** | `Oto-Baud (9600..115200), 8-Even-1 / 8-None-1, ID=4 & 204` | **8-Pin Kablo: Pin 1 (Sarı) = RS485 A(+), Pin 3 (Yeşil) = RS485 B(-)**. Her zaman sabit `ID=204`'e de yanıt verir. `Reg 0 = 54237`, `ISO 4406 = Reg 56..63`. |
| **Puls Elektronik HGX-1050 Loadcell İndikatör** (`puls_hgx1050.json`) | Puls Elektronik | **12** | `9600..57600, 8-None-1, ID=1` | **DB9 Soket: Pin 2 = RS485 A(+), Pin 3 = RS485 B(-)**. `0-40001..B-40012` (32-bit Net Ağırlık HI/LO, Durum Biti, Dara/Sıfır Komutu, Reçete). |
| **Carel uChiller Soğutma Grubu** (`carel_uchiller.json`) | Carel | **3** | `19200, 8-None-2, ID=1` | BMS RS-485 `(+ / - / GND)`. `Float32 CDAB` (Word-Swap), 1-tabanlı kılavuz adresleri (`308 -> 0-tabanlı 307`). |
| **Örnek Enerji Analizörü PM-100** (`sample_meter.json`) | SampleCorp | **4** | `TCP 127.0.0.1:5502, ID=1` | Dahili Modbus TCP Simülatörü ile tam uyumlu test profili. |

---

### 🗂️ Sekme ve Modül Detayları

#### 1. `🔌 Bağlantı` (Connection)
- **4 Farklı İletişim Protokolü:**
  - **Modbus RTU** (Seri COM Port — CRC-16)
  - **Modbus ASCII** (Seri COM Port — `:HEX...LRC\r\n`)
  - **Modbus TCP** (Ethernet/Wi-Fi — 7-Byte MBAP Başlığı)
  - **Modbus RTU-over-TCP** (TCP Soketi üzerinden CRC-16'lı ham RTU paketi — Seri-Ethernet dönüştürücüler için)
- **Eksiksiz Seri Port Ayarları:** COM Port seçimi ve yenileme (`↻`), Baud Hızı (`1200` .. `115200`), **Data Bit (`8` / `7`)**, Eşlik / Parity (`None`, `Even`, `Odd`, `Mark`, `Space`), Stop Biti (`One`, `OnePointFive`, `Two`), Slave/Unit ID (`1..247`), Zaman Aşımı (`ms`), Tekrar Deneme Sayısı ve Otomatik Yeniden Bağlanma.
- **Akıllı Seri Port Cihaz Doğrulaması:** Ucunda fiziksel cihaz bulunmayan bir COM portuna (örn. boş `COM1`) bağlanıldığında sahte "Bağlı" durumu oluşturmaz; cihazın hatta gerçekten yanıt verip vermediğini kontrol eder ve yanıt yoksa portu donmadan temiz şekilde kapatır.
- **Üst Bar Özet Göstergesi:** Sol üstte seçili bağlantı parametrelerini kısa metinsel formatta (`COM4, Rtu, 9600, 8, 1, E` veya `127.0.0.1:5502, Tcp`) anlık gösterir.

#### 2. `📊 Canlı İzleme ve Kontrol` (Live Monitor & Control)
- **Akıllı Blok Okuma Optimizasyonu (`BlockReadOptimizer`):** Ardışık ve yakın adresli kayıtları `125` register limitine uygun şekilde tek Modbus paketinde birleştirerek tarama hızını maksimuma çıkarır.
- **0-Tabanlı (`0..65535`) ve 1-Tabanlı (`40001 / 30001`) Anlık Adres Dönüşümü:** Tek tıkla tüm tabloyu protokol adresinden Modicon 1-tabanlı görünüme geçirebilme.
- **Hızlı Arama ve Filtreleme:** Parametre adı, Decimal adres (`8451`), Hex adres (`0x2103`), birim veya açıklamaya göre anlık filtreleme; `Tümü`, `Yazılabilir (R/W)` ve `Salt Okunur (RO)` filtreleri; sadece filtrelenen kayıtları okuma (`Sadece Filtreyi Oku`) seçeneği.
- **Doğrudan Değer Yazma & Tekil İşlem Çubuğu:** Tablo içinden veya sağ detay kartından ölçekli değer yazma (`FC 05`, `FC 06`, `FC 15`, `FC 16`); ayrıca profil dışı herhangi bir adrese hızlı tekil `FC 01..16` okuma/yazma komutu gönderme.
- **🔬 Çoklu Veri Tipi Çözümleyici (Multi-Type Live Inspector):** Seçili adresten 4 ardışık register okuyarak aynı anda şu 13 formatta çözümler:
  - `Raw Hex`, `Int16`, `UInt16`, `Int32 (ABCD)`, `Int32 (CDAB)`, `UInt32 (ABCD)`, `Float32 (ABCD)`, `Float32 (CDAB)`, `Float32 (DCBA)`, `Float32 (BADC)`, `Float64 (ABCD)`, `Binary (16-Bit)`, `ASCII`.
- **📊 CSV / Excel (`.xlsx`) İçe ve Dışa Aktarma Sihirbazı:** Kendi cihaz tablolarınızı sütun eşleştirme sihirbazıyla (`ImportWizardWindow`) içe aktarıp `JSON`, `YAML` veya `CSV` profili olarak kaydedebilirsiniz.

#### 3. `🔍 Otomatik Cihaz Bulma` (Auto Device Finder)
- Haberleşme ayarı veya Slave ID'si bilinmeyen bir cihazı bulmak için tasarlanmıştır:
  - **Seri Port (RTU / ASCII) Taraması:**
    - **Ayrı Ayrı Seçilebilir Baud Hızları:** `1200`, `2400`, `4800`, `9600`, `19200`, `38400`, `57600`, `115200` (Hızlı `Tümü` ve `Yaygın` seçim butonlarıyla).
    - **Ayrı Ayrı Seçilebilir Çerçeve Parametreleri:** Data Bit (`8 Bit`, `7 Bit`), Parity (`None`, `Even`, `Odd`) ve Stop Biti (`1 Bit`, `2 Bit`).
    - **Slave ID Aralığı (`1..247`) ve Test Adresi (`0-based`):** Cihazdan normal veri yanıtı **veya** Modbus İstisna yanıtı (`Exception 01/02/03`) geldiği anda cihazı yakalar ve listeler.
  - **Ağ / TCP (IP Aralığı & Port) Taraması:** Yerel alt ağı otomatik algılama (`Yerel Alt Ağ`), çoklu TCP port taraması (`502, 5502, 5020`) ve Slave ID taraması.
  - **Anında Durdurma & Tek Tıkla Bağlanma:** **`⏹ Taramayı Durdur`** butonu aktif seri/ağ okumasını kilitlenmeden anında keser; bulunan cihaz listesindeki **`⚡ Connect / Bağlan`** butonu tüm parametreleri kopyalayıp cihaza bağlanır.

#### 4. `🧭 Cihaz Keşfi & Adres Tarama` (Discovery & Address Scan)
- **FC 43 / 14 (MEI) Cihaz Kimliği & Otomatik İmza Testi:** Cihaz `FC 43/14 (0x2B/0x0E)` destekliyorsa üretici/model bilgisini okur ve uygun profili otomatik önerir; desteklemiyorsa (çoğu sıcaklık kontrolörü ve sensör gibi) otomatik olarak `FC 03` / `FC 04` cihaz imza adreslerini (`Reg[0..1]`, STAUFF `54237`, Omron `0x2000`, Autonics `0x03E8`) yoklayarak sonucu tabloda gösterir.
- **SunSpec Model Tarayıcı (`'SunS'`):** Solar PV İnverter ve SunSpec uyumlu enerji analizörlerinde `40000`, `50000` ve `0` adreslerindeki `0x53756E53 ('SunS')` model zincirini (`Model 1`, `Model 101..103`, `Model 201..204`) ve Scale Factor (`SF`) değerlerini otomatik çözer.
- **Register Adres Tarayıcı (`Auto-Scan`):** Dokümanı olmayan cihazlarda belirtilen başlangıç ve bitiş adresleri arasındaki tüm `Coil`, `Discrete Input`, `Holding Register` veya `Input Register` adreslerini tarayarak aktif adresleri ve değerlerini listeler.

#### 5. `📡 Hex Sniffer` (Protokol Paket Analizörü)
- Gönderilen (`TX`) ve alınan (`RX`) tüm Modbus paketlerini zaman damgası, yön, protokol, Slave ID, başlık (`MBAP` / `Address`), `PDU`, sağlama (`CRC-16` / `LRC`), tam ham Hex dizisi ve açıklama özetiyle canlı listeler.
- Yön filtreleme (`Tümü / TX / RX`), Hex veya özet metin arama, duraklatma (`⏸ Duraklat`) ve **`💾 CSV / TXT Dışa Aktarma`** özelliklerine sahiptir.

#### 6. `📈 Trend ve Veri Kaydı` & `🔔 Alarmlar ve Günlük`
- **Canlı ScottPlot Trend Grafiği:** Tabloda `Trend` kutusu işaretlenen parametreleri gerçek zamanlı çok kanallı grafikte çizer.
- **Eşzamanlı CSV ve SQLite Veri Kaydı:** Okunan tüm telemetri verilerini aynı anda hem `.csv` hem de `.db` (SQLite) veritabanına kaydeder.
- **Alarm Yönetimi:** Profillerde tanımlanan alt/üst limit (`AlarmLow` / `AlarmHigh`) aşım olaylarını zaman damgalı olarak `Alarm Geçmişi` tablosuna kaydeder ve satırı renklendirir.

#### 7. `🎨 Tema-Dil-Yardım` & Detaylı Modbus Adres Yorumlama Kılavuzu
- Modicon 1-tabanlı (`00001`, `10001`, `30001`, `40001`) adreslerin 0-tabanlı protokol adresine dönüşüm tablosu,
- Hexadecimal (`0xXXXX`) adreslerin yorumlanması ve `+/- 1` adres kayma sorununun teşhisi,
- 32-Bit Endianness (`ABCD`, `CDAB`, `BADC`, `DCBA`), `Int16` Two's Complement negatif sayı kodlaması ve Modbus Exception (`01..04`) hata kodlarının çözümleri.

---

### 🚀 Kurulumsuz Tek Dosya (.EXE) Kullanımı ve Derleme

#### A) Hazır Tek Dosya `.EXE` İndirerek Çalıştırma (Önerilen)
1. [**GitHub Releases**](https://github.com/Dev-Asri/Modbus-Finder-Tester/releases) sayfasından **`Modbus.Finder-Tester.exe`** (veya `Modbus Finder-Tester.exe`) dosyasını indirin.
2. Kurulum gerekmez; dosyayı istediğiniz klasöre koyup çift tıklayarak çalıştırın (ilk açılışta gömülü 8 cihaz profili otomatik olarak yanındaki `profiles\` klasörüne çıkartılır).

#### B) Kaynak Koddan Derleme (.NET 8 SDK)
```bat
:: Hızlı tek dosya derleme ve başlatma:
baslat.bat

:: Veya komut satırından Tek Dosya (Single-File Self-Contained) EXE üretme:
dotnet publish "src\UI\ModbusStudio.UI.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=embedded -o "Publish"

:: Birim ve Entegrasyon Testlerini Çalıştırma (38 Test):
dotnet test "tests\ModbusStudio.Tests.csproj"
```

---
---

# 🇬🇧 English — Overview & Detailed Feature Guide

**Modbus Finder-Tester** is an industrial-grade Windows WPF engineering application designed for connecting to **Modbus RTU**, **Modbus ASCII**, **Modbus TCP**, and **Modbus RTU-over-TCP** devices, **automatically discovering devices with unknown communication parameters (Baud rate, Data bits, Parity, Stop bits, Slave ID, or IP/Port)**, monitoring and writing live registers using built-in industrial device profiles, resolving **32-bit/64-bit Endianness (`ABCD`, `CDAB`, `BADC`, `DCBA`)**, and inspecting raw hexadecimal protocol frames.

### ✨ Key Highlights

- **🇹🇷 / 🇬🇧 Full Bilingual Support (Turkish & English):**
  - Switch the entire user interface, data grid headers, status messages, and the comprehensive Modbus Address Interpretation Manual between **Turkish (`TR`)** and **English (`EN`)** instantly at runtime without restarting.
- **☀️ Light / 🌙 Dark Theme & 📌 Always-on-Top:**
  - High-contrast **Light (`☀️`)** and **Dark (`🌙`)** industrial themes plus an **Always-on-Top (`📌`)** toggle for side-by-side work with PLC/SCADA environments.
- **📦 Standalone Portable Single-File Executable (`Modbus Finder-Tester.exe`):**
  - Bundles `.NET 8`, `WPF`, `ScottPlot/SkiaSharp`, `SQLite`, and **all 8 industrial device profiles** into a single self-contained `.exe`. Copy the single `.exe` to any Windows x64 machine and run it immediately with zero installation.
- **💾 Automatic Session & Settings Persistence (`user_settings.json`):**
  - Automatically remembers all user choices across sessions: connection type, COM port, Baud rate, Data bits (`8`/`7`), Parity, Stop bits, Slave ID, active device profile, discovery checkboxes, addressing mode (`0-Based` / `1-Based 40001`), active tab, theme, and language.
- **↔️ Mouse-Resizable Vertical Splitters (`GridSplitter`):**
  - Every multi-column workspace tab includes interactive vertical splitters so panels can be freely widened or narrowed with the mouse.

---

### 🏭 Built-in Industrial Device Profiles (1,766+ Mapped Registers & RS-485 Wiring Guides)

All 8 profiles are embedded directly inside the executable and include detailed RS-485 terminal pinouts, front-panel setup instructions, scaling factors, and bit descriptions:

| Device Profile | Vendor | Registers | Default Framing | RS-485 Pinout & Key Notes |
| :--- | :--- | :---: | :--- | :--- |
| **Omron E5DC / E5□C Series** (`omron_e5dc.json`) | Omron | **217** | `9600, 8-Even-1 (or 8-None-2), ID=1` | **Terminal 3 = B(+), Terminal 4 = A(-)**. Set `PSEL=Mod`, enable `CMWt=ON` for writes (`0x2000..0x3335` 2-Byte Mode). |
| **Omron EJ1 Modular Controller** (`omron_ej1.json`) | Omron | **810** | `9600 / 38400, 8-Even-1, ID=1` | **Port B (EDU): B(+), A(-)**. 2-Byte Mode (`CH1..CH4 PV = 0x0200..0x0203`, `SP = 0x0240`). |
| **Autonics TM4 (4-Channel Controller)** (`autonics_tm4.json`) | Autonics | **234** | `9600, 8-None-2, ID=1` | **Terminal 11 = A(+), Terminal 12 = B(-)**. `CH1 PV = 1000 (0x03E8, FC04)`, `CH1 SV = 0 (FC03/06)`. |
| **Fuji Electric PUM / PUMA-B** (`fuji_puma_pumb.json`) | Fuji Electric | **411** | `9600 / 19200, 8-None-1 / 8-Even-1, ID=1` | Upper bus / RS-485 terminals `(+)` and `(-)`. `CH1 SV = 0`, `CH1 PV = 1`, `PID P = 1101`. |
| **STAUFF LPM-II-plus Particle Monitor** (`stauff_lpm2_plus.json`) | STAUFF | **75** | `Auto-Baud (9600..115200), 8-Even-1 / 8-None-1, ID=4 & 204` | **8-Pin Cable: Pin 1 (Yellow) = RS485 A(+), Pin 3 (Green) = RS485 B(-)**. Always responds to fixed `ID=204`. `Reg 0 = 54237`, `ISO 4406 = Reg 56..63`. |
| **Puls Elektronik HGX-1050 Loadcell Indicator** (`puls_hgx1050.json`) | Puls Elektronik | **12** | `9600..57600, 8-None-1, ID=1` | **DB9 Connector: Pin 2 = RS485 A(+), Pin 3 = RS485 B(-)**. `0-40001..B-40012` (32-bit Net Weight HI/LO, Status Word, Tare/Zero Command, Recipe). |
| **Carel uChiller** (`carel_uchiller.json`) | Carel | **3** | `19200, 8-None-2, ID=1` | BMS RS-485 `(+ / - / GND)`. `Float32 CDAB` (Word-Swapped), 1-based manual addresses (`308 -> 0-based 307`). |
| **Sample Energy Analyzer PM-100** (`sample_meter.json`) | SampleCorp | **4** | `TCP 127.0.0.1:5502, ID=1` | Test profile pre-configured for the Built-in Modbus TCP Simulator. |

---

### 🗂️ Workspace Tabs & Modules

1. **`🔌 Connection` (`Bağlantı`):**
   - Full configuration for **Modbus RTU**, **Modbus ASCII**, **Modbus TCP**, and **Modbus RTU-over-TCP** including COM Port, Baud Rate (`1200..115200`), **Data Bits (`8` / `7`)**, Parity (`None`, `Even`, `Odd`), Stop Bits (`One`, `Two`), Slave ID (`1..247`), Timeout, Retries, and Auto-Reconnect.
   - **Smart Serial Device Verification:** Verifies that the target Slave ID actually responds on the serial line before entering the connected state, and uses non-blocking `BytesToRead` serial I/O so unresponsive COM ports never freeze the UI on disconnect.
   - **Compact Top-Bar Summary:** Displays active parameters in concise form (`COM1, Rtu, 9600, 8, 2, N` or `127.0.0.1:5502, Tcp`) alongside the Built-in TCP Simulator.
2. **`📊 Live Monitor & Control` (`Canlı İzleme ve Kontrol`):**
   - Coalesced block polling (`FC 01..04`), single & multi-register writes (`FC 05, 06, 15, 16`), live `0-Based` vs `1-Based (40001)` address toggle, search & access filtering (`All / R/W / RO`), CSV/Excel (`.xlsx`) Import Wizard, and the **13-Format Multi-Type Live Inspector**.
3. **`🔍 Auto Device Finder` (`Otomatik Cihaz Bulma`):**
   - Individual checkboxes for every Baud Rate (`1200`, `2400`, `4800`, `9600`, `19200`, `38400`, `57600`, `115200`), Data Bits (`8 Bit`, `7 Bit`), Parity (`None`, `Even`, `Odd`), and Stop Bits (`1 Bit`, `2 Bit`), plus TCP IP Range & Port scanning, instant cancellation (`⏹ Stop Scan`), and one-click connection (`⚡ Connect`).
4. **`🧭 Discovery & Address Scan` (`Cihaz Keşfi & Adres Tarama`):**
   - `FC 43/14` MEI Device Identification with automatic `FC 03/04` Register Signature Fallback Probe, `SunSpec ('SunS')` Solar Inverter / Energy Meter model chain scanner, and `Auto-Scan` register address range scanner.
5. **`📡 Hex Sniffer`:**
   - Live `TX` / `RX` packet analyzer with MBAP / Unit ID / PDU / CRC-16 / LRC breakdown, direction & text filtering, pause, and CSV/TXT export.
6. **`📈 Trend & Data Logging` & `🔔 Alarms & System Log`:**
   - Real-time `ScottPlot` telemetry charting, simultaneous `CSV` and `SQLite` database logging, and threshold alarm history.
7. **`🎨 Theme-Lang-Help` & Detailed Help Window (`?`):**
   - Interactive bilingual guide covering Modicon 1-based vs 0-based protocol vs Hex (`0xXXXX`) addressing, 32-bit Endianness (`ABCD`/`CDAB`/`BADC`/`DCBA`), signed `Int16` Two's Complement encoding, and Modbus Exception troubleshooting.

---

### 📧 İletişim / Contact
- **Geliştirici / Author:** Asri Akdeniz
- **E-Mail:** [asriakdeniz@gmail.com](mailto:asriakdeniz@gmail.com)
- **Web:** [www.asriakdeniz.com](https://www.asriakdeniz.com)

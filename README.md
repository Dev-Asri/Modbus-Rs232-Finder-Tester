# ⚡ Modbus RS232 Finder & Tester

**Endüstriyel Modbus (RS-485 / TCP) & RS-232 Seri Test, Otomatik Cihaz/Baud Bulucu, Protokol Analizörü ve Canlı İzleme Platformu**  
**Industrial Modbus (RS-485 / TCP) & RS-232 Serial Tester, Auto Device/Baud Finder, Protocol Analyzer & Live Telemetry Suite**

[![Platform](https://img.shields.io/badge/Platform-Windows%20x64%20(WPF%20%2F%20.NET%208)-0284C7)](#)
[![Dual Workspace](https://img.shields.io/badge/Modlar%20%2F%20Workspaces-⚡%20RS--485%20Modbus%20%7C%20🖥️%20RS--232%20Serial-EA580C)](#)
[![Language Support](https://img.shields.io/badge/Dil%20%2F%20Language-🇹🇷%20Türkçe%20%7C%20🇬🇧%20English-16A34A)](#)
[![Single File EXE](https://img.shields.io/badge/Dağıtım%20%2F%20Deployment-Tek%20Dosya%20Portable%20.EXE-7C3AED)](https://github.com/Dev-Asri/Modbus-Rs232-Finder-Tester/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-F59E0B)](LICENSE)

> **Geliştirici / Developer:** Asri Akdeniz  
> **İletişim / Contact:** `asriakdeniz@gmail.com` • [www.asriakdeniz.com](https://www.asriakdeniz.com)  
> **Dil Desteği / Language Support:** 🇹🇷 **Türkçe** & 🇬🇧 **English** (Arayüz, durum mesajları, Modbus adres yorumlama ve RS-232 DB9 bağlantı kılavuzu anlık çift dilli / Instant bilingual UI, status messages, Modbus address interpretation, and RS-232 DB9 wiring manual)

---

## 📸 Ekran Görüntüleri ve Tanıtım Videosu / Screenshots & Demo Video

### 🎬 Uygulama Tanıtım Videosu / Application Demo Video (`.MP4`)
- 🎥 **[▶️ ModbusRs232FinderTester.mp4 — Tanıtım Videosunu İzle / İndir (Watch / Download Demo Video)](https://raw.githubusercontent.com/Dev-Asri/Modbus-Rs232-Finder-Tester/main/ModbusRs232FinderTester.mp4)**

### 1️⃣ ⚡ RS-485 / Modbus & TCP Çalışma Alanı (`Rs485_ekran_goruntusu.jpg`)
![RS-485 / Modbus Workspace Screenshot](https://raw.githubusercontent.com/Dev-Asri/Modbus-Rs232-Finder-Tester/main/Rs485_ekran_goruntusu.jpg)

### 2️⃣ 🖥️ RS-232 / Seri Test Çalışma Alanı (`Rs232_ekran_goruntusu.jpg`)
![RS-232 / Serial Test Workspace Screenshot](https://raw.githubusercontent.com/Dev-Asri/Modbus-Rs232-Finder-Tester/main/Rs232_ekran_goruntusu.jpg)

---

## 🌍 İçindekiler / Table of Contents
1. [🇹🇷 Türkçe — Genel Bakış ve Tüm Özellikler](#-türkçe--genel-bakış-ve-tüm-özellikler)
   - [İzole Çift Çalışma Alanı: RS-485/Modbus (Mavi) vs RS-232/Seri Test (Turuncu)](#-izole-çift-çalışma-alanı-rs-485modbus-mavi-vs-rs-232seri-test-turuncu)
   - [Bölüm 1: ⚡ RS-485 / Modbus & TCP Çalışma Alanı ve 8 Hazır Cihaz Profili](#-bölüm-1--rs-485--modbus--tcp-çalışma-alanı-ve-8-hazır-cihaz-profili)
   - [Bölüm 2: 🖥️ RS-232 / Seri Test Çalışma Alanı (Detaylı Özellikler)](#-bölüm-2-️-rs-232--seri-test-çalışma-alanı-detaylı-özellikler)
   - [Kurulumsuz Tek Dosya (.EXE) Kullanımı ve Derleme](#-kurulumsuz-tek-dosya-exe-kullanımı-ve-derleme)
2. [🇬🇧 English — Overview & Detailed Feature Guide](#-english--overview--detailed-feature-guide)
   - [Isolated Dual Workspaces: RS-485/Modbus (Blue) vs RS-232/Serial Test (Orange)](#-isolated-dual-workspaces-rs-485modbus-blue-vs-rs-232serial-test-orange)
   - [Part 1: ⚡ RS-485 / Modbus & TCP Workspace & 8 Built-in Industrial Profiles](#-part-1--rs-485--modbus--tcp-workspace--8-built-in-industrial-profiles)
   - [Part 2: 🖥️ RS-232 / Serial Test Workspace (Detailed Features)](#-part-2-️-rs-232--serial-test-workspace-detailed-features)
   - [Portable Single-File (.EXE) Usage & Building from Source](#-portable-single-file-exe-usage--building-from-source)

---

# 🇹🇷 Türkçe — Genel Bakış ve Tüm Özellikler

**Modbus RS232 Finder & Tester**; endüstriyel otomasyon sahasında ihtiyaç duyulan **RS-485 / Modbus (RTU, ASCII, TCP, RTU-over-TCP)** ile **RS-232 Seri Haberleşme (Terazi, Barkod/RFID Okuyucu, Lazer Sensör, Özel ASCII/HEX Protokol)** araçlarını **birbirine hiç karıştırmadan** tek bir taşınabilir (`.EXE`) programda birleştiren kapsamlı bir mühendislik yazılımıdır.

### 🔀 İzole Çift Çalışma Alanı: RS-485/Modbus (Mavi) vs RS-232/Seri Test (Turuncu)

Sol üst köşedeki iki büyük mod geçiş butonu ile iki ayrı çalışma alanı arasında anında geçiş yapılır:
1. **`🟢 ⚡ RS-485 / MODBUS` (Canlı Elektrik Mavisi Mod):**
   - Seçildiğinde üst bar mavi vurgu şeridiyle aydınlanır, Modbus bağlantı özeti (`COM4, Rtu, 9600, 8, 1, E` veya `127.0.0.1:5502, Tcp`), Dahili Modbus TCP Simülatörü ve **8 Modbus sekmesi** aktif olur.
2. **`🟢 🖥️ RS-232 / SERİ TEST` (Canlı Turuncu Mod):**
   - Seçildiğinde Modbus ekranı tamamen gizlenir, üst bar ve aktif sekme başlıkları **Turuncu (`#EA580C`)** renge dönüşür; RS-232 bağlantı özeti (`COM1, RS-232, 9600, 8, 1, N`), hızlı `▶ Portu Aç / ⏹ Kapat`, `🔍 Oto-Baud Bul`, `🔄 Loopback Test` butonları ve **3 özel RS-232 sekmesi** ekrana gelir.

### ✨ Ortak Platform Özellikleri
- **🇹🇷 / 🇬🇧 Tam Çift Dilli (Türkçe & İngilizce) Arayüz ve Yardım Kılavuzu:** Üst bardaki `TR / EN` butonuyla yeniden başlatmadan anlık dil değişimi.
- **☀️ Açık / 🌙 Koyu Tema & 📌 Her Zaman Üstte (Always-on-Top):** Pano başında yüksek kontrastlı görünüm ve PLC/SCADA yazılımlarının üzerinde sabit kalabilme.
- **📦 Kurulumsuz Tek Dosya (`Modbus RS232 Finder & Tester.exe`):** Tüm `.NET 8`, `WPF`, `ScottPlot/SkiaSharp`, `SQLite` kütüphaneleri ve **8 hazır endüstriyel cihaz profili** tek `.exe` içine gömülüdür (.NET kurulu olmayan bilgisayarlarda bile tek `.exe` doğrudan çalışır).
- **💾 Tüm Ayarları Otomatik Hatırlama (`user_settings.json`):** Hem RS-485/Modbus hem RS-232 modundaki tüm port, Baud, Data Bit (`8`/`7`), Parity, Stop Biti, DTR/RTS, tarama kutuları, aktif profil, son açık kalan mod/sekme, tema ve dil tercihleri otomatik kaydedilir; sonraki açılışta aynı seçimlerle açılır.
- **↔️ Fare ile Daraltılıp Genişletilebilen Dikey Bölümler (`GridSplitter`):** Tüm sekmelerdeki dikey paneller fare ile sürüklenerek yeniden boyutlandırılabilir.

---

## ⚡ Bölüm 1: RS-485 / Modbus & TCP Çalışma Alanı ve 8 Hazır Cihaz Profili

### 🏭 Gömülü Hazır Endüstriyel Cihaz Profilleri (1.766+ Register & RS-485 Pin Şemaları)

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

### 🗂️ RS-485 / Modbus Sekmeleri
1. **`🔌 Bağlantı`:** Modbus RTU, Modbus ASCII, Modbus TCP ve RTU-over-TCP; Baud (`1200..115200`), **Data Bit (`8`/`7`)**, Parity, Stop Biti, Slave ID; ayrıca ucunda cihaz olmayan COM portlarında (`COM1` vb.) sahte bağlantıyı ve donmayı önleyen **Akıllı Seri Cihaz Doğrulaması**.
2. **`📊 Canlı İzleme ve Kontrol`:** Blok okuma optimizasyonu (`FC 01..04`), değer yazma (`FC 05, 06, 15, 16`), `0-Tabanlı` / `1-Tabanlı (40001)` geçişi, arama/filtreleme, CSV/Excel (`.xlsx`) içe aktarma sihirbazı ve 4 register'ı aynı anda 13 tipte (`Int16`, `UInt16`, `Int32 ABCD/CDAB`, `Float32 ABCD/CDAB/DCBA/BADC`, `Float64`, `Binary`, `ASCII`) çözen **🔬 Çoklu Veri Tipi Çözümleyici**.
3. **`🔍 Otomatik Cihaz Bulma`:** Tek tek seçilebilen Baud hızları (`1200..115200`), Data Bit (`8`/`7`), Parity (`None`/`Even`/`Odd`), Stop Biti (`1`/`2`) ve Slave ID aralığı veya TCP IP/Port aralığı taraması; kilitlenmeden anında durdurma (`⏹ Taramayı Durdur`) ve tek tıkla bağlanma.
4. **`🧭 Cihaz Keşfi & Adres Tarama`:** `FC 43/14` cihaz kimliği okuma + otomatik `FC 03/04` imza yoklaması, `SunSpec ('SunS')` solar inverter/analizör model tarayıcı ve `Auto-Scan` register adres tarayıcı.
5. **`📡 Hex Sniffer`:** Canlı `TX`/`RX` ham Hex paket yakalayıcı (`MBAP`, `PDU`, `CRC-16`/`LRC` ayrıştırmalı) ve CSV/TXT dışa aktarma.
6. **`📈 Trend ve Veri Kaydı` & `🔔 Alarmlar ve Günlük`:** Canlı `ScottPlot` trend grafiği, eşzamanlı `CSV` ve `SQLite` veri kaydı, alt/üst limit alarm geçmişi.

---

## 🖥️ Bölüm 2: RS-232 / Seri Test Çalışma Alanı (Detaylı Özellikler)

Modbus kullanmayan **endüstriyel teraziler, loadcell indikatörleri, barkod/QR/RFID okuyucular, lazer mesafe sensörleri, kumpaslar, SCPI ölçüm cihazları ve özel ASCII/HEX protokolü kullanan PLC/cihazlar** için 3 özel sekmeden oluşur:

### 1. `🔌 RS-232 Bağlantı & Pin Kontrol` Sekmesi
- **Eksiksiz Seri Çerçeve ve Akış Kontrolü (Flow Control / Handshake):**
  - COM Port, Baud Hızı (`1200..115200`), Data Bit (`8` / `7`), Parity (`None`, `Even`, `Odd`, `Mark`, `Space`), Stop Biti (`One`, `OnePointFive`, `Two`).
  - **Akış Kontrolü (`Handshake`):** `None`, `XOnXOff (Yazılımsal)`, `RtsCts (Donanımsal RTS/CTS)`, `RtsCtsXOnXOff`.
  - **Satır Sonu (`Line Ending`):** `CrLf (\r\n)`, `Cr (\r)`, `Lf (\n)`, `StxEtx (0x02..0x03)`, `None (Ham)`.
  - **Otomatik Sağlama (`Auto Checksum`):** `None`, `Crc16Modbus`, `LrcAscii`, `XorBcc (Block Check Character)`, `Sum8 (1-Byte)`.
- **⚡ Donanım Çıkış Pinleri (`DTR` & `RTS` +12V Kontrolü):**
  - Port açıkken bile anlık değiştirilebilen **`DTR (Data Terminal Ready - DB9 Pin 4)`** ve **`RTS (Request To Send - DB9 Pin 7)`** onay kutuları (porttan beslenen opto-izoleli dönüştürücüler ve DTR/RTS bekleyen cihazlar için).
- **💡 Canlı RS-232 Hat / Pin Durum Göstergeleri (DB9 LED Paneli):**
  - Port açıkken 150 ms'de bir güncellenen **`CTS (Pin 8 - Giriş)`**, **`DSR (Pin 6 - Giriş)`**, **`CD (Pin 1 - Giriş)`**, **`DTR (Pin 4 - Çıkış)`** ve **`RTS (Pin 7 - Çıkış)`** canlı LED göstergeleri.
- **🔄 RS-232 Kablo ve USB-Seri Dönüştürücü Loopback Test Aracı (`Pin 2 RX ↔ Pin 3 TX`):**
  - Sahada haberleşme kurulamadığında sorunun PC/USB-RS232 dönüştürücüde mi yoksa karşı cihazda mı olduğunu saniyeler içinde tespit eder.
  - DB9 soketinde **Pin 2 (`RXD`) ile Pin 3 (`TXD`)** bir tel veya cımbızla kısa devre edilip **`🔄 Loopback Donanım Testini Çalıştır`** butonuna basıldığında test paketi gönderilir, `%100` geri dönüş ve `CTS/DSR` sinyal durumu raporlanır.
- **📌 Sabit DB9 Pin Dizilimi ve Null-Modem (2↔3 Çapraz) Kablo Rehberi:**
  - PC (`DTE`) ile Terazi/PLC/Sensör (`DTE`) arasındaki `Pin 2 (RXD) ↔ Pin 3 (TXD)` çapraz ve `Pin 5 (GND) ↔ Pin 5 (GND)` düz bağlantı şeması doğrudan ekranda yer alır.

### 2. `🖥️ RS-232 Serbest Terminal & Canlı Veri` Sekmesi
- **Yeşil `▶ Başlat` ve Kırmızı `⏹ Durdur` Kontrolü:**
  - Yeşil **`▶ Başlat`** butonu port kapalıysa portu otomatik açar ve canlı veri yakalamayı başlatır; kırmızı **`⏹ Durdur`** butonu canlı akışı ve varsa periyodik gönderimi anında durdurur.
- **ASCII ve HEX Komut Gönderici & Periyodik Otomatik Gönderim:**
  - İster ASCII metin (`READ?`, `TARE`) ister HEX bayt dizisi (`02 30 31 03`) gönderin; seçili satır sonu ve sağlama toplamı (`CRC-16`, `LRC`, `XOR`, `Sum8`) pakete otomatik eklenir.
  - **Periyodik Gönder (`ms`):** Belirtilen milisaniye aralığında sorgu komutunu otomatik tekrarlar.
  - **Hızlı Endüstriyel Komut Butonları:** `READ?`, `TARE (Dara)`, `ZERO (Sıfır)`, `PRINT`, `SI (Sürekli Tartım)`, `*IDN? (SCPI Kimlik)`, `@00RD0000000157* (Omron HostLink)`.
- **⚖️ Terazi / Sensör Canlı Sayısal Değer Ayıklayıcı (Live Stream Value Extractor):**
  - Sürekli veri basan terazilerin (örn. `"ST,GS, +0024.50 kg\r\n"`), lazer sensörlerin (`"D=125.4 mm"`) veya sıcaklık transmitterlerinin gelen her satırındaki sayısal değeri ve birimi otomatik ayıklar.
  - Sağdaki büyük dijital göstergede **Ayıklanan Ölçüm Değeri**, **Min / Max İstatistikleri**, **Son Gelen Ham ASCII Satırı**, **RX / TX Paket Sayıları** canlı gösterilir ve **`📈 Ayıklanan sayısal değerleri Trend Grafiğine aktar`** kutusuyla gerçek zamanlı **ScottPlot Trend Grafiğine** çizdirilir.

### 3. `🔍 RS-232 Otomatik Baud Bulucu` Sekmesi
- Baud hızı, Data biti (`8`/`7`), Parity veya Stop biti bilinmeyen RS-232 cihazları otomatik tespit eder:
  - **3 Arama Yöntemi:**
    1. **`Hepsi (Önce Pasif Dinleme, Yanıt Yoksa Aktif Sorgu)` (Varsayılan):** Her Baud ve çerçeve adımında önce cihazın kendi kendine veri basıp basmadığını (pasif) dinler; veri gelmezse otomatik olarak sorgu komutunu (`READ?` vb.) gönderip yanıtı (aktif) dinler.
    2. **`Pasif Dinleme (Sürekli Veri Basan Terazi / Barkod / Sensör)`**
    3. **`Aktif Komut Göndererek Arama (Sorgu-Yanıt Cihazları)`**
  - **Ayrı Ayrı Seçilebilir Onay Kutuları:** Baud hızları (`1200`, `2400`, `4800`, `9600`, `19200`, `38400`, `57600`, `115200`), Data Bit (`8 Bit`, `7 Bit`), Parity (`None`, `Even`, `Odd`), Stop Biti (`1 Bit`, `2 Bit`).
  - Gelen verinin okunabilir ASCII ve satır sonu uyum yüzdesini (`%`) hesaplar, örnek ASCII/HEX veriyi tabloda gösterir ve **`⚡ Portu Aç`** butonuyla bulunan ayarları uygulayıp terminale bağlanır.

---

### 🚀 Kurulumsuz Tek Dosya (.EXE) Kullanımı ve Derleme

1. [**GitHub Releases**](https://github.com/Dev-Asri/Modbus-Rs232-Finder-Tester/releases) sayfasından **`Modbus-RS232-Finder-Tester.exe`** dosyasını indirin ve doğrudan çalıştırın (kurulum gerektirmez).
2. Kaynak koddan derlemek için:
```bat
baslat.bat
```

---
---

# 🇬🇧 English — Overview & Detailed Feature Guide

**Modbus RS232 Finder & Tester** is a comprehensive industrial Windows WPF engineering suite that unifies **RS-485 / Modbus (RTU, ASCII, TCP, RTU-over-TCP)** and **RS-232 Serial Communication (Scales, Barcode/RFID Scanners, Laser Sensors, Custom ASCII/HEX Protocols)** into a single portable `.EXE` with **two completely isolated workspaces**.

### 🔀 Isolated Dual Workspaces: RS-485/Modbus (Blue) vs RS-232/Serial Test (Orange)

Use the two prominent mode buttons at the top-left of the window to switch modes with zero overlap:
1. **`🟢 ⚡ RS-485 / MODBUS` (Electric Blue Mode):**
   - Displays the blue accent bar, Modbus connection summary (`COM4, Rtu, 9600, 8, 1, E` or `127.0.0.1:5502, Tcp`), Built-in Modbus TCP Simulator, and all **8 Modbus workspace tabs**.
2. **`🟢 🖥️ RS-232 / SERIAL` (Vibrant Orange Mode):**
   - Completely hides the Modbus workspace and switches the top accent bar and active tab headers to **Vibrant Orange (`#EA580C`)**, presenting the RS-232 summary (`COM1, RS-232, 9600, 8, 1, N`), quick `▶ Open Port / ⏹ Close`, `🔍 Auto-Baud`, `🔄 Loopback Test` buttons, and **3 dedicated RS-232 workspace tabs**.

---

## ⚡ Part 1: RS-485 / Modbus & TCP Workspace & 8 Built-in Industrial Profiles

- **4 Transports:** Modbus RTU, Modbus ASCII, Modbus TCP, and Modbus RTU-over-TCP with Data Bits (`8`/`7`), Baud (`1200..115200`), Parity, Stop Bits, and **Smart Serial Device Presence Verification** (prevents false "Connected" states and UI freezes on empty COM ports).
- **8 Embedded Industrial Device Profiles (1,766+ Registers & RS-485 Pinouts):**
  - **Omron E5DC / E5□C** (`217` regs), **Omron EJ1** (`810` regs), **Autonics TM4** (`234` regs), **Fuji Electric PUM/PUMA-B** (`411` regs), **STAUFF LPM-II-plus** (`75` regs), **Puls HGX-1050 Loadcell** (`12` regs), **Carel uChiller** (`3` regs), **Sample PM-100** (`4` regs).
- **13-Format Multi-Type Live Inspector**, **Auto Device Finder** (individual Baud/DataBits/Parity/StopBits checkboxes + TCP IP/Port range scanner), **FC 43/14 & Signature Fallback Probe**, **SunSpec (`'SunS'`) Scanner**, **Auto-Scan Address Mapper**, **Hex Sniffer**, and **Live ScottPlot Trend + CSV/SQLite Logger**.

---

## 🖥️ Part 2: RS-232 / Serial Test Workspace (Detailed Features)

Designed for non-Modbus RS-232 field devices such as **industrial weighing scales, loadcell indicators, barcode/QR/RFID readers, laser distance sensors, SCPI instruments, and custom ASCII/HEX controllers**:

1. **`🔌 RS-232 Connection & Pins` Tab:**
   - **Full Framing & Flow Control (`Handshake`):** `None`, `XOnXOff`, `RtsCts`, `RtsCtsXOnXOff`; Line Endings (`CrLf`, `Cr`, `Lf`, `StxEtx`, `None`); Auto Checksums (`None`, `Crc16Modbus`, `LrcAscii`, `XorBcc`, `Sum8`).
   - **Hardware Output Pin Control (`DTR` Pin 4 & `RTS` Pin 7):** Toggle `+12V` DTR and RTS lines live at any time.
   - **Live RS-232 Line Status LEDs:** Real-time 150 ms monitoring of **`CTS (Pin 8)`**, **`DSR (Pin 6)`**, **`CD (Pin 1)`**, **`DTR (Pin 4)`**, and **`RTS (Pin 7)`**.
   - **🔄 RS-232 Loopback Hardware Tester (`Pin 2 RX ↔ Pin 3 TX`):** Short DB9 Pin 2 and Pin 3 together and click **`Run Loopback Hardware Test`** to verify USB-RS232 adapters and cables in seconds.
   - **📌 Built-in DB9 Pinout & Null-Modem (`2 ↔ 3` Cross) Wiring Guide.**
2. **`🖥️ RS-232 Free Terminal & Live Data` Tab:**
   - **Green `▶ Start` & Red `⏹ Stop` Monitoring Buttons:** Green `▶ Start` opens the port (if closed) and starts live capture; Red `⏹ Stop` stops capture and auto-send immediately.
   - **ASCII & HEX Command Sender + Periodic Auto-Send + Industrial Presets (`READ?`, `TARE`, `ZERO`, `PRINT`, `SI`, `*IDN?`, `@00RD0000000157*`).**
   - **⚖️ Live Numeric Measurement Extractor:** Automatically parses numeric values and units out of continuous streaming lines (e.g. `"ST,GS,+0024.50 kg\r\n"`), displays them on a large digital readout with `Min / Max` statistics, and plots them live on the **ScottPlot Trend Chart**.
3. **`🔍 RS-232 Auto-Baud Finder` Tab:**
   - **3 Scan Methods:**
     1. **`All (Try Passive Listening First, Then Active Query)` (Default):** Listens passively first for streaming devices, and if no bytes arrive, automatically sends the probe command (`READ?`, etc.) in the same step.
     2. **`Passive Listening (Streaming Scale / Barcode / Sensor)`**
     3. **`Active Query Probe (Command-Response Devices)`**
   - Individual checkboxes for Baud Rates (`1200..115200`), Data Bits (`8`/`7`), Parity (`None`/`Even`/`Odd`), and Stop Bits (`1`/`2`), ASCII confidence scoring (`%`), and one-click connection.

---

### 📧 İletişim / Contact
- **Geliştirici / Author:** Asri Akdeniz
- **E-Mail:** [asriakdeniz@gmail.com](mailto:asriakdeniz@gmail.com)
- **Web:** [www.asriakdeniz.com](https://www.asriakdeniz.com)

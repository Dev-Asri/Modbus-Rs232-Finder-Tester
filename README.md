# ⚡ Modbus RS232 Finder & Tester

**Endüstriyel Modbus (RS-485 / TCP) & RS-232 Seri Test, Otomatik Cihaz/Baud Bulucu, Akıllı Profil Oluşturucu, Protokol Analizörü ve Canlı İzleme Platformu**  
**Industrial Modbus (RS-485 / TCP) & RS-232 Serial Tester, Auto Device/Baud Finder, Smart Profile Builder, Protocol Analyzer & Live Telemetry Suite**

[![Platform](https://img.shields.io/badge/Platform-Windows%20x64%20(WPF%20%2F%20.NET%208)-0284C7)](#)
[![Dual Workspace](https://img.shields.io/badge/Modlar%20%2F%20Workspaces-⚡%20RS--485%20Modbus%20%7C%20🖥️%20RS--232%20Serial-EA580C)](#)
[![Built-in Profiles](https://img.shields.io/badge/Hazır%20Profiller%20%2F%20Profiles-20%20Endüstriyel%20Cihaz%20(VFD%2C%20PID%2C%20PLC%2C%20Loadcell)-059669)](#)
[![Language Support](https://img.shields.io/badge/Dil%20%2F%20Language-🇹🇷%20Türkçe%20%7C%20🇬🇧%20English-16A34A)](#)
[![Single File EXE](https://img.shields.io/badge/Dağıtım%20%2F%20Deployment-Tek%20Dosya%20Portable%20.EXE-7C3AED)](https://github.com/Dev-Asri/Modbus-Rs232-Finder-Tester/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-F59E0B)](LICENSE)

> **Geliştirici / Developer:** Asri Akdeniz  
> **İletişim / Contact:** `asriakdeniz@gmail.com` • [www.asriakdeniz.com](https://www.asriakdeniz.com)  
> **Dil Desteği / Language Support:** 🇹🇷 **Türkçe** & 🇬🇧 **English** (Arayüz, durum mesajları, Modbus PLC/HMI adres yorumlama ve RS-232 DB9 bağlantı kılavuzu anlık çift dilli / Instant bilingual UI, status messages, Modbus PLC/HMI address guide, and RS-232 DB9 wiring manual)

---

## 🆕 Son Güncelleme Notları / Latest Update & Release Notes (`v1.2.0`)

### 1. 💾 Tam ve Seçmeli Cihaz Yedekleme & Geri Yükleme (`💾 Backup / Restore` Sekmesi)
- **Hem `🧭 Cihaz Keşfi & Adres Tarama` hem de `📊 Canlı İzleme ve Kontrol`** sekmelerinden tek tuşla **`💾 Backup / Restore`** sayfasına aktarım yapılabilir (`🔄 Bağlı Cihazdan Güncel Değerleri Oku` ile anlık tazeleme destekli).
- **İsimli ve Kayıpsız Yedekleme (`Backup`):** Tüm alanları veya yalnızca işaretlediğiniz satırları ham register/coil verileriyle `backups\*.backup.json` olarak kaydeder.
- **Güvenli Geri Yükleme (`Restore`):** Aynı veya yedek cihaza bağlandığınızda kayıtlı yedeği seçip **tüm yazılabilir alanları** veya **sadece seçtiğiniz satırları** onay penceresi sonrası `FC 05 / FC 06 / FC 16` ile cihaza geri yükler (salt okunur alanlar otomatik güvenle atlanır).

### 2. 📊 Canlı İzleme Geliştirmeleri (`Üst Sırada`, `🔼 Değişenleri Üste Taşı`, `Eski Değeri`)
- **`Üst Sırada` (En Sol CheckBox Sütunu):** İşaretlediğiniz önemli parametreler her zaman canlı tablonun en üstünde sabit kalır.
- **`🔼 Değişenleri Üste Taşı`:** Seçili olduğunda değeri değişen parametreler otomatik olarak `Üst Sırada` işaretli satırların hemen altına (en son değişen üstte olacak şekilde) taşınır; tercih `user_settings.json` içinde hatırlanır.
- **`Eski Değeri` Sütunu:** Değer her değiştiğinde okuma öncesi değer otomatik olarak **`Eski Değeri`** sütununa taşınır, yeni okunan değer **`Değer`** sütununda gösterilir.

### 3. 🧭 Tek Tuşla 4 Bölge Keşif Taraması & Otomatik Ön Profil Oluşturma
- **`🧭 Cihaz Keşfi & Adres Tarama`** sekmesinde `Holding + Input + Coil + Discrete` bölgelerinin tamamı tek tuşla (`▶ Aralığı Tara` / `⚡ Tüm Yaygın Adresleri Tara`) taranır.
- **`☑ Sadece cevap alınanları listele`** seçeneği ile yalnızca aktif adresler filtrelenir ve **`💾 Cevap Alınanlardan Ön Profil Oluştur & Kaydet`** ile tanımsız cihazlar için anında profil üretilebilir.

### 4. 🗂️ Yenilenmiş Sekme Düzeni & Tek Sütunlu Çift Dilli (TR / EN) Yardım Kılavuzu
- **Güncel 10 RS-485/Modbus Sekmesi Sırası:** `🔌 Bağlantı` → `🔍 Otomatik Cihaz Bulma` → `📊 Canlı İzleme ve Kontrol` → `🧭 Cihaz Keşfi & Adres Tarama` → `🛠️ Profil Oluşturucu` → `📡 Hex Sniffer` → `📈 Trend ve Veri Kaydı` → `🔔 Alarmlar ve Günlük` → `💾 Backup / Restore` → `🎨 Tema-Dil-Yardım`.
- **Yenilenen Yardım Penceresi (`HelpWindow`) & Hızlı Kılavuz:** Tüm özellikler hem **Türkçe** hem **İngilizce** olarak ferah, tek sütunlu ve satır satır düzenli kart yapısıyla yeniden oluşturuldu.

---

### 📦 Önceki Sürüm Notları (`v1.1.0`)

### 1. 🛠️ Akıllı Manuel Profil Oluşturucu (`🛠️ Profil Oluşturucu` Sekmesi)
- **🪄 Yöntem 2 — PDF / Kılavuz Satırı Kopyala-Yapıştır & Otomatik Çözümle (`Parse Et`):**
  - Cihazın PDF kullanım kılavuzundaki tablodan kopyalanan ham bir satırı (örneğin: `40001(0000) CH1 SV Temperature Setting SV Low Limit~SV High Limit ℃/℉ 0` veya `31001(03E8) Present Value -199.9~999.9 °C`) en üstteki kutuya yapıştırıp **`🪄 Parse Et (Kutulara Doldur)`** butonuna bastığınızda program otomatik olarak:
    - `4xxxx` → `HoldingRegister (FC03, R/W)`, `3xxxx` → `InputRegister (FC04, RO)`, `0xxxx` → `Coil (FC01/05, Bool)`, `1xxxx` → `DiscreteInput (FC02, Bool)` veya `0xXXXX` Hex adresini ve **0-tabanlı protokol offsetini** çözer,
    - Tekrarlanan adresleri temizleyerek **Parametre Adını**, **Veri Tipini (`Int16`/`UInt16`/`Float32`/`Bool`)**, **Scale (`0.1`, `0.01`, `1`)** çarpanını, **Birimi (`°C`, `Hz`, `bar`, `%`, `kg`)**, varsa **Bit Etiketlerini (`0:Run, 1:Stop`)** ve **Açıklama Notunu** ilgili kutulara otomatik dağıtır.
- **⚡ Yöntem 1 — 4 Kutuluk Hızlı Parametre Girişi & Açılır `⚙️ Gelişmiş Ayarlar`:**
  - Karmaşık teknik kutular yerine ekranda yalnızca **1) Adres** (yazarken sağında canlı `Holding (FC03) • R/W • 0-Adr: 0 (0x0000)` önizlemesiyle), **2) Parametre Adı**, **3) Veri & Ondalık Seçimi** (`Tam Sayı`, `1 Ondalık 0.1`, `2 Ondalık 0.01`, `3 Ondalık 0.001`, `Float32`, `Int32`, `Dijital Bit 0/1`) ve **4) Birim / Not** yer alır.
  - `Modbus Bölgesi`, `Endian (ABCD/CDAB/BADC/DCBA)`, `Erişim (RO/RW/WO)`, `Boyut`, `Scale/Ofset`, `Alt/Üst Alarm`, `Bit Etiketleri` ve `Kısa Kod (ID)` alanları açılır/kapanır **`⚙️ Gelişmiş Ayarlar`** altında sunulur.
- **💡 Yuvarlak Mavi `(i)` Bilgi Rozetleri:**
  - Tüm alanların yanına mavi yuvarlak **`(i)`** sembolü eklendi; bilgi balonları (ToolTip) başlıkların veya kutuların üzerinde değil, **yalnızca `(i)` sembolünün üzerine fareyle gelindiğinde** 60 saniye süreyle detaylı ve örnekli olarak açılır (`Endian nedir?`, `Erişim nedir?`, `Scale/Ofset/Birim ne yazılmalı?` örnekleriyle).

### 2. 📋 Otomatik PLC & HMI Adres Yazılış Karşılıkları Sütunları (Schneider PLC vs. Fuji Monitouch HMI vs. Modicon)
- Hem **`📊 Canlı İzleme ve Kontrol`** hem de **`🛠️ Profil Oluşturucu`** tablolarında ve tüm `.json` cihaz profillerinde her kayıt için şu 5 adres sütunu otomatik hesaplanarak yan yana listelenir:
  - **`FC (Oku/Yaz)`**: Schneider/Codesys PLC bloklarında kullanılacak okuma/yazma fonksiyon kodları (`x03 / x06`, 32-bit için `x03 / x16`, Input Register için `x04 (RO)`, Coil için `x01 / x05`, Discrete Input için `x02 (RO)`).
  - **`Offset (0-Baz)`**: Schneider PLC / protokol 0-tabanlı offset adresi *(Örn: `150`)*.
  - **`Hex`**: Hexadecimal protokol adresi *(Örn: `0x0096`)*.
  - **`HMI (Monitouch)`**: Fuji Monitouch / 6-haneli HMI tablo gösterimi *(Örn: `4-00151`, `3-01001`, `0-00001`)*.
  - **`Modicon (1-Baz)`**: Klasik 1-tabanlı Modicon / Siemens TIA Portal `DATA_ADDR` gösterimi *(Örn: `40151`, `31001`, `00001`)*.
- Sağdaki **`📌 Seçili Parametre Detayı`** paneline **`📋 PLC & HMI Adres Yazılış Karşılıkları`** kutusu eklendi; ayrıca üstteki `🔍 Ara:` kutusundan `4-00151`, `400151`, `40151`, `150`, `0x0096` veya `x03 / x06` ile doğrudan arama yapılabilir.

### 3. 🏭 12 Yeni Endüstriyel Cihaz Profili Eklendi (Toplam 20 Hazır Gömülü Cihaz Profili!)
- Resmi üretici Modbus kılavuzlarından **AC Motor Sürücüler (VFD)**, **PID Isı/Sıcaklık Kontrol Modülleri**, **Modbus PLC'ler** ve **Loadcell Tartım İndikatörleri** için 12 yeni profil oluşturularak tek dosya `.exe` içine gömüldü:
  - **Sürücüler (VFD):** `Delta VFD Serisi (VFD-M / VFD-EL / VFD-E / MS300 / C2000)`, `Siemens SINAMICS V20`, `Schneider Electric Altivar (ATV310 / ATV320 / ATV12)`, `ABB ACS Serisi (ACS355 / ACS550 / ACS580)`.
  - **Isı / Sıcaklık Modülleri:** `Autonics TK4S / TK4M / TX4S`, `Delta DTA / DTB / DTC / DTK`, `ENDA ET4420 / ETC4420 / ET2011`.
  - **Modbus PLC'ler:** `Delta DVP Serisi PLC (X/Y/M/D/T/C Haritası)`, `Siemens S7-1200 / S7-1500 (MB_SERVER & MB_SLAVE Haritası)`, `Fatek FBs Serisi PLC (Y/X/M/R/D Haritası)`.
  - **Loadcell Tartım İndikatörleri:** `Laumas TLB / TLB485 / WTB Loadcell Vericisi`, `Baykon BX11 / BX21 & Esit Tartım Terminali`.

---

## 📸 Ekran Görüntüleri ve Tanıtım Videosu / Screenshots & Demo Video

### 🎬 Uygulama Tanıtım Videosu / Application Demo Video (`.MP4`)
- 🎥 **[▶️ ModbusRs232FinderTester.mp4 — Tanıtım Videosunu İzle / İndir (Watch / Download Demo Video)](https://raw.githubusercontent.com/Dev-Asri/Modbus-Rs232-Finder-Tester/main/ModbusRs232FinderTester.mp4)**

### 1️⃣ ⚡ RS-485 / Modbus & TCP Çalışma Alanı (`Rs485_ekran_goruntusu.jpg`)
![RS-485 / Modbus Workspace Screenshot](https://raw.githubusercontent.com/Dev-Asri/Modbus-Rs232-Finder-Tester/main/Rs485_ekran_goruntusu.jpg)

### 2️⃣ 🖥️ RS-232 / Seri Test Çalışma Alanı (`Rs232_ekran_goruntusu.jpg`)
![RS-232 / Serial Test Workspace Screenshot](https://raw.githubusercontent.com/Dev-Asri/Modbus-Rs232-Finder-Tester/main/Rs232_ekran_goruntusu.jpg)

---

# 🇹🇷 Türkçe — Genel Bakış ve Tüm Özellikler

**Modbus RS232 Finder & Tester**; endüstriyel otomasyon sahasında ihtiyaç duyulan **RS-485 / Modbus (RTU, ASCII, TCP, RTU-over-TCP)** ile **RS-232 Seri Haberleşme (Terazi, Barkod/RFID Okuyucu, Lazer Sensör, Özel ASCII/HEX Protokol)** araçlarını **birbirine hiç karıştırmadan** tek bir taşınabilir (`.EXE`) programda birleştiren kapsamlı bir mühendislik yazılımıdır.

### 🔀 İzole Çift Çalışma Alanı: RS-485/Modbus (Mavi) vs RS-232/Seri Test (Turuncu)

Sol üst köşedeki iki büyük mod geçiş butonu ile iki ayrı çalışma alanı arasında anında geçiş yapılır:
1. **`🟢 ⚡ RS-485 / MODBUS` (Canlı Elektrik Mavisi Mod):**
   - Seçildiğinde üst bar mavi vurgu şeridiyle aydınlanır, Modbus bağlantı özeti (`COM4, Rtu, 9600, 8, 1, E` veya `127.0.0.1:5502, Tcp`), Dahili Modbus TCP Simülatörü ve **10 Modbus sekmesi** (`🔌 Bağlantı`, `🔍 Otomatik Cihaz Bulma`, `📊 Canlı İzleme ve Kontrol`, `🧭 Cihaz Keşfi & Adres Tarama`, `🛠️ Profil Oluşturucu`, `📡 Hex Sniffer`, `📈 Trend ve Veri Kaydı`, `🔔 Alarmlar ve Günlük`, `💾 Backup / Restore`, `🎨 Tema-Dil-Yardım`) aktif olur.
2. **`🟢 🖥️ RS-232 / SERİ TEST` (Canlı Turuncu Mod):**
   - Seçildiğinde Modbus ekranı tamamen gizlenir, üst bar ve aktif sekme başlıkları **Turuncu (`#EA580C`)** renge dönüşür; RS-232 bağlantı özeti (`COM1, RS-232, 9600, 8, 1, N`), hızlı `▶ Portu Aç / ⏹ Kapat`, `🔍 Oto-Baud Bul`, `🔄 Loopback Test` butonları ve **3 özel RS-232 sekmesi** ekrana gelir.

---

## ⚡ Bölüm 1: RS-485 / Modbus & TCP Çalışma Alanı ve 20 Hazır Cihaz Profili

### 🏭 Gömülü 20 Hazır Endüstriyel Cihaz Profili (RS-485 Pin Şemaları + PLC/HMI Adres Karşılıklarıyla)

| Kategori | Cihaz Modeli & Profil Dosyası | Üretici | Kayıt | Varsayılan Haberleşme & Önemli Notlar |
| :--- | :--- | :--- | :---: | :--- |
| **Sürücü (VFD)** | **Delta VFD Serisi (VFD-M / EL / E / MS300 / C2000)** (`delta_vfd_series.json`) | Delta Electronics | **15** | `9600, 8-N-2 / 8-E-1, ID=1` • RJ45 Pin 4=SG-(B-), Pin 5=SG+(A+). `0x2000` Komut, `0x2001` Frekans Seti (`0.01 Hz`), `0x2103` Çıkış Hz, `0x2104` Akım. |
| **Sürücü (VFD)** | **Siemens SINAMICS V20** (`siemens_sinamics_v20.json`) | Siemens | **13** | `9600, 8-E-1, ID=1 (Cn011)` • Klemens P+(A+) / N-(B-). `40100 (99)` STW1 Kontrol, `40101 (100)` HSW Referans, `40110 (109)` ZSW1 Durum, `40024..40059` İzleme. |
| **Sürücü (VFD)** | **Schneider Electric Altivar (ATV310 / 320 / 312 / 12)** (`schneider_altivar_atv.json`) | Schneider Electric | **13** | `19200, 8-E-1, ID=1` • RJ45 Pin 4=D1(A+), Pin 5=D0(B-). `8501` CMD Kontrol, `8502` LFR Frekans Seti (`0.1 Hz`), `3201` ETA Durum, `3202` RFR Hz, `3204` LCR Akım. |
| **Sürücü (VFD)** | **ABB ACS Serisi (ACS355 / ACS550 / ACS580)** (`abb_acs_vfd.json`) | ABB | **13** | `9600 / 19200, 8-N-1 / 8-E-1, ID=1` • `40001 (0)` CW Kontrol, `40002 (1)` Ref1, `40004 (3)` SW Durum, `40102..40110` RPM/Hz/A/Tork/kW/°C, `40401` Son Arıza. |
| **Isı / PID** | **Autonics TK4S / TK4M / TK4H / TX4S** (`autonics_tk4s.json`) | Autonics | **15** | `9600, 8-N-2, ID=1` • `31001 (0x03E8, FC04)` Anlık PV (`0.1 °C`), `31004` Isıtma MV%, `40001 (0x0000, FC03/06)` SV Set Değeri, Coil `00001` RUN/STOP, `00002` AT. |
| **Isı / PID** | **Autonics TM4 (4 Kanallı Modüler Kontrolör)** (`autonics_tm4.json`) | Autonics | **234** | `9600, 8-N-2, ID=1` • Klemens 11=A(+), 12=B(-). 4 Kanal PV (`1000..1018`), SV (`0..3`), PID ve Alarm parametreleri. |
| **Isı / PID** | **Delta DTA / DTB / DTC1000 / DTK** (`delta_dtb_dtc_temp.json`) | Delta Electronics | **16** | `9600, 8-N-1 / 8-E-1, ID=1` • `0x1000 (4096)` PV (`0.1 °C`), `0x1001 (4097)` SV (`0.1 °C`), `0x1009..0x100B` PID, `0x1012` MV1%, Coil `0x0813` AT, `0x0814` RUN/STOP. |
| **Isı / PID** | **ENDA ET4420 / ETC4420 / ET2011** (`enda_et4420_pid.json`) | ENDA | **12** | `9600, 8-N-1, ID=1` • Input `30001 (0)` PV (`0.1 °C`), `30002` MV%, Holding `40001 (0)` SV1 (`H0`), `40002` SV2 (`H1`), `40003..40007` Alarm & PID. |
| **Isı / PID** | **Omron E5DC / E5□C Serisi** (`omron_e5dc.json`) | Omron | **217** | `9600, 8-E-1, ID=1` • Klemens 3=B(+), 4=A(-). `0x2000..0x3335` 2-Byte Mod tüm PV, SV, PID ve Alarm haritası. |
| **Isı / PID** | **Omron EJ1 Modüler Sıcaklık Kontrolörü** (`omron_ej1.json`) | Omron | **810** | `9600 / 38400, 8-E-1, ID=1` • Port B (EDU): B(+), A(-). `CH1..CH4` tam register haritası. |
| **Isı / PID** | **Fuji Electric PUM / PUMA-B** (`fuji_puma_pumb.json`) | Fuji Electric | **411** | `9600 / 19200, 8-N-1 / 8-E-1, ID=1` • Çok kanallı PID sıcaklık ve proses kontrol modülü. |
| **Modbus PLC** | **Delta DVP Serisi PLC (14SS2 / ES2 / SE / SV2)** (`delta_dvp_plc.json`) | Delta Electronics | **22** | `9600, 8-N-1 / 8-E-1, ID=1` • `X0..X3 (0x0400)`, `Y0..Y3 (0x0500)`, `M0..M3 (0x0800)`, `D0..D5 (0x1000)`, `D10-D11 Float32 (CDAB)`, `T0 (0x0600)`, `C0 (0x0E00)`. |
| **Modbus PLC** | **Siemens S7-1200 / S7-1500 (`MB_SERVER / MB_SLAVE`)** (`siemens_s7_1200_1500_plc.json`) | Siemens | **17** | `TCP Port 502 / RTU 9600 8-E-1, ID=1` • `%I0.0..%I0.3 (10001)`, `%Q0.0..%Q0.3 (00001)`, `%IW64..66 (30001)`, `MB_HOLD_REG` (`DBW0..DBW6 INT`, `DBD8..12 REAL ABCD`, `DBD16 DINT`). |
| **Modbus PLC** | **Fatek FBs Serisi PLC (20MA / 24MC / 40MC)** (`fatek_fbs_plc.json`) | Fatek | **18** | `9600, 8-E-1 / 8-N-1, ID=1` • `Y0..Y3 (00001 -> 0)`, `X0..X3 (01001 -> 1000)`, `M0..M3 (02001 -> 2000)`, `R0..R3 (40001 -> 0)`, `D0..D1 (46001 -> 6000)`. |
| **Loadcell** | **Laumas TLB / TLB485 / WTB Loadcell Vericisi** (`laumas_tlb_loadcell.json`) | Laumas | **10** | `9600 / 19200, 8-N-1, ID=1` • `40006 (5)` Komut (`7=Dara Al, 8=Sıfırla, 9=Brüt`), `40007 (6)` Denge/Durum Bitleri, `40008-40009` 32-Bit Brüt Ağırlık (`ABCD`), `40010-40011` Net Ağırlık. |
| **Loadcell** | **Baykon BX11 / BX21 & Esit Tartım Terminali** (`baykon_esit_loadcell.json`) | Baykon / Esit | **8** | `9600, 8-N-1, ID=1` • `40001-40002 (0)` 32-Bit Ekran Ağırlığı (`kg`), `40003 (2)` Stabil/Net/Sıfır Durum Bitleri, `40004-40005` Dara, `40006-40007` Brüt, `40009 (8)` Komut (`1=Zero, 2=Tare, 3=Clear`). |
| **Loadcell** | **Puls Elektronik HGX-1050 Loadcell İndikatör** (`puls_hgx1050.json`) | Puls Elektronik | **12** | `9600..57600, 8-N-1, ID=1` • DB9 Pin 2=RS485 A(+), Pin 3=RS485 B(-). Net Ağırlık, Dara/Sıfır Komutu, Reçete. |
| **Sensör / Chiller**| **STAUFF LPM-II-plus Partikül Sensörü** (`stauff_lpm2_plus.json`) | STAUFF | **75** | `Oto-Baud, ID=4 & 204` • ISO 4406 / SAE AS4059 / NAS 1638 temizlik kodları. |
| **Sensör / Chiller**| **Carel uChiller Soğutma Grubu** (`carel_uchiller.json`) | Carel | **3** | `19200, 8-N-2, ID=1` • `Float32 CDAB` (Word-Swap). |
| **Simülatör** | **Örnek Enerji Analizörü PM-100** (`sample_meter.json`) | SampleCorp | **4** | `TCP 127.0.0.1:5502, ID=1` • Dahili Modbus TCP Simülatörü test profili. |

---

## 🖥️ Bölüm 2: RS-232 / Seri Test Çalışma Alanı (Detaylı Özellikler)

Modbus kullanmayan **endüstriyel teraziler, loadcell indikatörleri, barkod/QR/RFID okuyucular, lazer mesafe sensörleri, kumpaslar, SCPI ölçüm cihazları ve özel ASCII/HEX protokolü kullanan PLC/cihazlar** için 3 özel sekmeden oluşur:

1. **`🔌 RS-232 Bağlantı & Pin Kontrol` Sekmesi:**
   - COM Port, Baud (`1200..115200`), Data Bit (`8`/`7`), Parity, Stop Biti, Akış Kontrolü (`None`, `XOnXOff`, `RtsCts`, `RtsCtsXOnXOff`), Satır Sonu (`CrLf`, `Cr`, `Lf`, `StxEtx`, `None`) ve Otomatik Sağlama (`None`, `Crc16Modbus`, `LrcAscii`, `XorBcc`, `Sum8`).
   - Canlı **`DTR (Pin 4)` & `RTS (Pin 7)`** `+12V` çıkış kontrolü, canlı **`CTS / DSR / CD / DTR / RTS`** DB9 LED göstergeleri, **`🔄 Loopback Donanım Testi (Pin 2 RX ↔ Pin 3 TX)`** ve sabit **DB9 Null-Modem Kablo Rehberi**.
2. **`🖥️ RS-232 Serbest Terminal & Canlı Veri` Sekmesi:**
   - Yeşil **`▶ Başlat`** ve Kırmızı **`⏹ Durdur`** butonları, ASCII/HEX komut gönderici, periyodik otomatik gönderim ve **⚖️ Terazi/Sensör Canlı Sayısal Değer Ayıklayıcı** (`"ST,GS,+0024.50 kg"` → `24.50 kg` + canlı Trend Grafiği).
3. **`🔍 RS-232 Otomatik Baud Bulucu` Sekmesi:**
   - **`Hepsi (Önce Pasif Dinleme, Yanıt Yoksa Aktif Sorgu)`**, **`Pasif Dinleme`** ve **`Aktif Sorgu`** yöntemleriyle bilinmeyen RS-232 cihazların Baud, Data Bit (`8`/`7`), Parity ve Stop bitini otomatik bulma.

---

### 🚀 Kurulumsuz Tek Dosya (.EXE) Kullanımı ve Derleme

1. [**GitHub Releases**](https://github.com/Dev-Asri/Modbus-Rs232-Finder-Tester/releases) sayfasından **`Modbus.RS232.Finder.Tester.exe`** dosyasını indirin ve doğrudan çalıştırın (kurulum gerektirmez).
2. Kaynak koddan derlemek için:
```bat
baslat.bat
```

---

### 📧 İletişim / Contact
- **Geliştirici / Author:** Asri Akdeniz
- **E-Mail:** [asriakdeniz@gmail.com](mailto:asriakdeniz@gmail.com)
- **Web:** [www.asriakdeniz.com](https://www.asriakdeniz.com)

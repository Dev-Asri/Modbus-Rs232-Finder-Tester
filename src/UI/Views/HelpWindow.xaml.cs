using System.Windows;
using System.Windows.Media;

namespace ModbusStudio.UI.Views;

public partial class HelpWindow : Window
{
    private string _lang = "tr";

    public event Action<string>? LanguageChanged;

    private const string AddressGuideClipboardTr =
@"MODBUS ADRES YORUMLAMA VE ENDIANNESS (BAYT SIRASI) ÖZET REHBERİ
==============================================================
1. MODICON 1-TABANLI -> 0-TABANLI PROTOKOL ADRESİ DÖNÜŞÜMÜ:
   - Coil (Çıkış Biti, R/W)     : 00001..09999 -> FC 01 / 05 / 15 -> Protokol Adresi = Adres - 1     (Örn: 00001 -> 0)
   - Discrete Input (Giriş, RO) : 10001..19999 -> FC 02           -> Protokol Adresi = Adres - 10001 (Örn: 10001 -> 0)
   - Input Register (16-Bit RO) : 30001..39999 -> FC 04           -> Protokol Adresi = Adres - 30001 (Örn: 30001 -> 0, 31001 -> 1000)
   - Holding Register (16-Bit)  : 40001..49999 -> FC 03 / 06 / 16 -> Protokol Adresi = Adres - 40001 (Örn: 40001 -> 0, 40101 -> 100)

2. HEXADECIMAL (0xXXXX / XXXXh) ADRESLER:
   - Kılavuzda Hex verilen adresler (örn. Omron 0x2000, Autonics 0x03E8) doğrudan 0-tabanlı protokol adresidir (40001 çıkarılmaz!).
   - Örnek: 0x2000 = 8192 (0-tabanlı), 0x2103 = 8451 (0-tabanlı), 0x03E8 = 1000 (0-tabanlı).

3. 32-BİT BAYT / KELİME SIRALAMASI (ENDIANNESS - 2 REGISTER: Reg[N], Reg[N+1]):
   - ABCD (Big-Endian / Standart) : Reg[N] = Üst Kelime (HI), Reg[N+1] = Alt Kelime (LO) -> 65536 * Reg[N] + Reg[N+1]
   - CDAB (Word-Swapped)          : Reg[N] = Alt Kelime (LO), Reg[N+1] = Üst Kelime (HI) -> 65536 * Reg[N+1] + Reg[N]
   - BADC (Byte-Swapped)          : Her 16-bit kelimenin içindeki üst ve alt baytlar yer değiştirir
   - DCBA (Little-Endian)         : Tam ters bayt sırası";

    private const string AddressGuideClipboardEn =
@"MODBUS ADDRESS INTERPRETATION & ENDIANNESS QUICK REFERENCE
==========================================================
1. MODICON 1-BASED -> 0-BASED WIRE ADDRESS CONVERSION:
   - Coil (Output Bit, R/W)     : 00001..09999 -> FC 01 / 05 / 15 -> Wire Address = Address - 1     (e.g. 00001 -> 0)
   - Discrete Input (Bit, RO)   : 10001..19999 -> FC 02           -> Wire Address = Address - 10001 (e.g. 10001 -> 0)
   - Input Register (16-Bit RO) : 30001..39999 -> FC 04           -> Wire Address = Address - 30001 (e.g. 30001 -> 0, 31001 -> 1000)
   - Holding Register (16-Bit)  : 40001..49999 -> FC 03 / 06 / 16 -> Wire Address = Address - 40001 (e.g. 40001 -> 0, 40101 -> 100)

2. HEXADECIMAL (0xXXXX / XXXXh) ADDRESSES:
   - Hex addresses in manuals (e.g. Omron 0x2000, Autonics 0x03E8) are already 0-based wire addresses (do NOT subtract 40001!).
   - Example: 0x2000 = 8192 (0-based), 0x2103 = 8451 (0-based), 0x03E8 = 1000 (0-based).

3. 32-BIT BYTE / WORD ORDER (ENDIANNESS - 2 REGISTERS: Reg[N], Reg[N+1]):
   - ABCD (Big-Endian / Standard) : Reg[N] = High Word (HI), Reg[N+1] = Low Word (LO) -> 65536 * Reg[N] + Reg[N+1]
   - CDAB (Word-Swapped)          : Reg[N] = Low Word (LO), Reg[N+1] = High Word (HI) -> 65536 * Reg[N+1] + Reg[N]
   - BADC (Byte-Swapped)          : High and low bytes swapped within each 16-bit word
   - DCBA (Little-Endian)         : Fully reversed byte order";

    public HelpWindow(string language = "tr", bool isDarkTheme = false)
    {
        InitializeComponent();
        ApplyTheme(isDarkTheme);
        SetLanguage(language, notifyParent: false);
    }

    public void ApplyTheme(bool isDark)
    {
        Background = isDark
            ? new SolidColorBrush(Color.FromRgb(0x0B, 0x0F, 0x19))
            : new SolidColorBrush(Color.FromRgb(0xF1, 0xF5, 0xF9));
    }

    public void SetLanguage(string language, bool notifyParent = false)
    {
        _lang = string.Equals(language, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
        bool isEn = _lang == "en";

        Title = isEn
            ? "Modbus RS232 Finder & Tester — Help, Modbus & RS-232 Reference Guide | asriakdeniz@gmail.com - www.asriakdeniz.com"
            : "Modbus RS232 Finder & Tester — Yardım, Modbus & RS-232 Kılavuzu | asriakdeniz@gmail.com - www.asriakdeniz.com";

        if (TxtHeaderTitle != null)
        {
            TxtHeaderTitle.Text = isEn
                ? "Modbus RS232 Finder & Tester — User Guide, Modbus & RS-232 Reference Manual"
                : "Modbus RS232 Finder & Tester — Kullanım Kılavuzu, Modbus & RS-232 Rehberi";
        }

        if (TxtHeaderSubtitle != null)
        {
            TxtHeaderSubtitle.Text = isEn
                ? "RS-485/Modbus (0-Based/40001, Hex, Endianness ABCD/CDAB) & RS-232 (DB9 Pinout, Null-Modem, DTR/RTS, Loopback, Auto-Baud) • asriakdeniz@gmail.com - www.asriakdeniz.com"
                : "RS-485/Modbus (0-Tabanlı/40001, Hex, Endianness ABCD/CDAB) & RS-232 (DB9 Pinleri, Null-Modem, DTR/RTS, Loopback, Oto-Baud) • asriakdeniz@gmail.com - www.asriakdeniz.com";
        }

        if (TxtFooterInfo != null)
        {
            TxtFooterInfo.Text = isEn
                ? "Modbus RS232 Finder & Tester • asriakdeniz@gmail.com - www.asriakdeniz.com • Industrial Modbus & RS-232 Diagnostics Suite"
                : "Modbus RS232 Finder & Tester • asriakdeniz@gmail.com - www.asriakdeniz.com • Endüstriyel Modbus & RS-232 Tanılama Merkezi";
        }

        if (BtnClose != null)
            BtnClose.Content = isEn ? "Close" : "Kapat";

        if (BtnLangTr != null)
            BtnLangTr.Background = new SolidColorBrush(!isEn ? Color.FromRgb(2, 132, 199) : Color.FromRgb(51, 65, 85));
        if (BtnLangEn != null)
            BtnLangEn.Background = new SolidColorBrush(isEn ? Color.FromRgb(2, 132, 199) : Color.FromRgb(51, 65, 85));

        if (PnlHelpContentTr != null)
            PnlHelpContentTr.Visibility = isEn ? Visibility.Collapsed : Visibility.Visible;
        if (PnlHelpContentEn != null)
            PnlHelpContentEn.Visibility = isEn ? Visibility.Visible : Visibility.Collapsed;

        if (notifyParent)
            LanguageChanged?.Invoke(_lang);
    }

    private void BtnLangTr_Click(object sender, RoutedEventArgs e) => SetLanguage("tr", notifyParent: true);
    private void BtnLangEn_Click(object sender, RoutedEventArgs e) => SetLanguage("en", notifyParent: true);
    private void BtnClose_Click(object sender, RoutedEventArgs e) => Close();

    private void BtnCopyAddressGuide_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            bool isEn = _lang == "en";
            Clipboard.SetText(isEn ? AddressGuideClipboardEn : AddressGuideClipboardTr);
            if (TxtCopyFeedbackTr != null)
            {
                TxtCopyFeedbackTr.Text = "✓ Modbus Adres Dönüşüm ve Endianness rehberi panoya kopyalandı!";
                TxtCopyFeedbackTr.Visibility = Visibility.Visible;
            }
            if (TxtCopyFeedbackEn != null)
            {
                TxtCopyFeedbackEn.Text = "✓ Modbus Address Conversion & Endianness guide copied to clipboard!";
                TxtCopyFeedbackEn.Visibility = Visibility.Visible;
            }
        }
        catch
        {
        }
    }
}

using System.Windows;
using System.Windows.Media;

namespace ModbusStudio.UI.Views;

public partial class HelpWindow : Window
{
    private string _lang = "tr";

    public event Action<string>? LanguageChanged;

    private const string AddressGuideClipboardTr =
@"MODBUS PLC / HMI ADRES DÖNÜŞÜM VE ENDIANNESS ÖZET REHBERİ
=========================================================
1. PLC (SCHNEIDER / CODESYS 0-TABANLI OFFSET + FC) vs HMI (FUJI MONITOUCH) vs MODICON:
   - Coil (Çıkış Biti, R/W)     : PLC Offset=150 (0x0096) | FC: x01 / x05 | Monitouch: 0-00151 | Modicon: 00151
   - Discrete Input (Giriş, RO) : PLC Offset=150 (0x0096) | FC: x02 (RO)  | Monitouch: 1-00151 | Modicon: 10151
   - Input Register (16-Bit RO) : PLC Offset=1000(0x03E8) | FC: x04 (RO)  | Monitouch: 3-01001 | Modicon: 31001
   - Holding Register (16-Bit)  : PLC Offset=150 (0x0096) | FC: x03 / x06 | Monitouch: 4-00151 | Modicon: 40151
   - 32-Bit Holding (2 Reg)     : PLC Offset=150 (0x0096) | FC: x03 / x16 | Monitouch: 4-00151 | Modicon: 40151

2. HEXADECIMAL (0xXXXX / XXXXh) ADRESLER:
   - Kılavuzda Hex verilen adresler (örn. Omron 0x2000, Autonics 0x03E8, Delta 0x1000) doğrudan 0-tabanlı Offset'tir (40001 çıkarılmaz!).
   - Örnek: 0x2000 = 8192 (0-tabanlı), 0x1000 = 4096 (0-tabanlı), 0x03E8 = 1000 (0-tabanlı).

3. 32-BİT BAYT / KELİME SIRALAMASI (ENDIANNESS - 2 REGISTER: Reg[N], Reg[N+1]):
   - ABCD (Big-Endian / Standart) : Reg[N] = Üst Kelime (HI), Reg[N+1] = Alt Kelime (LO) (Siemens, Omron, Autonics, STAUFF, Laumas, ABB)
   - CDAB (Word-Swapped)          : Reg[N] = Alt Kelime (LO), Reg[N+1] = Üst Kelime (HI) (Carel uChiller, Delta DVP, Fatek, Schneider)
   - BADC (Byte-Swapped)          : Her 16-bit kelimenin içindeki üst ve alt baytlar yer değiştirir
   - DCBA (Little-Endian)         : Tam ters bayt sırası";

    private const string AddressGuideClipboardEn =
@"MODBUS PLC / HMI ADDRESS CONVERSION & ENDIANNESS QUICK REFERENCE
================================================================
1. PLC (SCHNEIDER / CODESYS 0-BASED OFFSET + FC) vs HMI (FUJI MONITOUCH) vs MODICON:
   - Coil (Output Bit, R/W)     : PLC Offset=150 (0x0096) | FC: x01 / x05 | Monitouch: 0-00151 | Modicon: 00151
   - Discrete Input (Bit, RO)   : PLC Offset=150 (0x0096) | FC: x02 (RO)  | Monitouch: 1-00151 | Modicon: 10151
   - Input Register (16-Bit RO) : PLC Offset=1000(0x03E8) | FC: x04 (RO)  | Monitouch: 3-01001 | Modicon: 31001
   - Holding Register (16-Bit)  : PLC Offset=150 (0x0096) | FC: x03 / x06 | Monitouch: 4-00151 | Modicon: 40151
   - 32-Bit Holding (2 Regs)    : PLC Offset=150 (0x0096) | FC: x03 / x16 | Monitouch: 4-00151 | Modicon: 40151

2. HEXADECIMAL (0xXXXX / XXXXh) ADDRESSES:
   - Hex addresses in manuals (e.g. Omron 0x2000, Autonics 0x03E8, Delta 0x1000) are direct 0-based wire Offsets (do NOT subtract 40001!).
   - Example: 0x2000 = 8192 (0-based), 0x1000 = 4096 (0-based), 0x03E8 = 1000 (0-based).

3. 32-BIT BYTE / WORD ORDER (ENDIANNESS - 2 REGISTERS: Reg[N], Reg[N+1]):
   - ABCD (Big-Endian / Standard) : Reg[N] = High Word (HI), Reg[N+1] = Low Word (LO) (Siemens, Omron, Autonics, STAUFF, Laumas, ABB)
   - CDAB (Word-Swapped)          : Reg[N] = Low Word (LO), Reg[N+1] = High Word (HI) (Carel uChiller, Delta DVP, Fatek, Schneider)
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
                ? "All 10 Modbus Tabs, 20 Industrial Profiles, Smart PDF-Parse Profile Builder, Backup/Restore, PLC/HMI Addresses & RS-232 Mode • asriakdeniz@gmail.com"
                : "Tüm 10 Modbus Sekmesi, 20 Hazır Profil, Akıllı PDF-Parse Profil Oluşturucu, Backup/Restore, PLC/HMI Adresleri ve RS-232 Modu • asriakdeniz@gmail.com";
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

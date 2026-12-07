# SmartCalc

.NET MAUI ile geliştirilmiş, alt sekmelerle gezilen çok sayfalı bir hesaplama uygulaması.

## Sayfalar

- **Kredi Hesaplama:** Kredi türü, tutar, yıllık faiz ve vade (slider) girilir. Aylık taksit, eşit taksitli kredi (annuity) formülüyle hesaplanır.
- **VKİ Hesaplama:** Kilo ve boy slider ile seçilir. Vücut kitle indeksi anlık hesaplanır ve sınıfı gösterilir (zayıf, normal, fazla kilolu, obezite dereceleri).
- **Renk Seçici:** RGB slider'ları ile renk oluşturulur. Sayfa arka planı seçilen renge döner, HEX kodu gösterilir. Kod panoya kopyalanabilir ya da rastgele renk üretilebilir.

## Kullanılanlar

- Shell `TabBar` ile sekmeli gezinme
- XAML ile arayüz, olay tabanlı (code-behind) mantık
- `Slider`, `Picker`, `Entry` kontrolleri
- `Clipboard` API

## Çalıştırma

Visual Studio 2022'de `.NET Multi-platform App UI` iş yükü kurulu olmalı. `BSM352_ODEV2.sln` dosyasını açıp Windows Machine ya da Android emülatörü seçerek çalıştırın.

## Teknolojiler

C#, .NET MAUI, XAML

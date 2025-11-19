using Microsoft.Maui.Controls;

namespace BSM352_ODEV2
{
    public partial class BmiPage : ContentPage
    {
        public BmiPage()
        {
            InitializeComponent();
            UpdateBmi();
        }

        private void WeightSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            WeightLabel.Text = $"{(int)e.NewValue} kg";
            UpdateBmi();
        }

        private void HeightSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            HeightLabel.Text = $"{(int)e.NewValue} cm";
            UpdateBmi();
        }

        private void UpdateBmi()
        {
            double kilo = WeightSlider.Value;
            double boy = HeightSlider.Value / 100; // cm → metre

            double vki = kilo / (boy * boy);
            BmiLabel.Text = $"VKİ: {vki:F2}";

            string durum = "";

            if (vki < 16)
                durum = "İleri Düzeyde Zayıf";
            else if (vki >= 16 && vki <= 16.99)
                durum = "Orta Düzeyde Zayıf";
            else if (vki >= 17 && vki <= 18.49)
                durum = "Hafif Düzeyde Zayıf";
            else if (vki >= 18.50 && vki <= 24.99)
                durum = "Normal Kilolu";
            else if (vki >= 25 && vki <= 29.99)
                durum = "Hafif Şişman / Fazla Kilolu";
            else if (vki >= 30 && vki <= 34.99)
                durum = "1. Derecede Obez";
            else if (vki >= 35 && vki <= 39.99)
                durum = "2. Derecede Obez";
            else if (vki >= 40)
                durum = "3. Derecede Obez / Morbid Obez";

            BmiLabel.Text = $"VKİ: {vki:F2} - {durum}";
        }
    }
}

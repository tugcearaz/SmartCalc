using Microsoft.Maui.Controls;

namespace BSM352_ODEV2
{
    public partial class CreditPage : ContentPage
    {
        public CreditPage()
        {
            InitializeComponent();
        }

        private void TermSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            TermLabel.Text = $"Vade: {Math.Round(e.NewValue)} Ay";
        }

        private void CalculateButton_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(AmountEntry.Text) || string.IsNullOrEmpty(RateEntry.Text) || CreditTypePicker.SelectedIndex == -1)
            {
                DisplayAlert("Hata", "Lütfen tüm alanlarý doldurun.", "OK");
                return;
            }

            double amount = double.Parse(AmountEntry.Text);
            double rate = double.Parse(RateEntry.Text) / 100 / 12;
            int months = (int)Math.Round(TermSlider.Value);

            double monthly = amount * rate / (1 - Math.Pow(1 + rate, -months));
            ResultLabel.Text = $"Aylýk Ödeme: {monthly:F2} TL";
        }
    }
}

using Microsoft.Maui.Controls;

namespace BSM352_ODEV2
{
    public partial class ColorPickerPage : ContentPage
    {
        public ColorPickerPage()
        {
            InitializeComponent();
        }

        private void ColorSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            RedLabel.Text = ((int)RedSlider.Value).ToString();
            GreenLabel.Text = ((int)GreenSlider.Value).ToString();
            BlueLabel.Text = ((int)BlueSlider.Value).ToString();

            UpdateColor();
        }

        private void UpdateColor()
        {
            int r = (int)RedSlider.Value;
            int g = (int)GreenSlider.Value;
            int b = (int)BlueSlider.Value;

            HexLabel.Text = $"#{r:X2}{g:X2}{b:X2}";
            this.BackgroundColor = Color.FromRgb(r, g, b);
        }

        private async void CopyButton_Clicked(object sender, EventArgs e)
        {
            await Clipboard.SetTextAsync(HexLabel.Text);
            await DisplayAlert("Kopyalandý", HexLabel.Text, "OK");
        }

        private void RandomColorButton_Clicked(object sender, EventArgs e)
        {
            Random rnd = new Random();
            RedSlider.Value = rnd.Next(0, 256);
            GreenSlider.Value = rnd.Next(0, 256);
            BlueSlider.Value = rnd.Next(0, 256);
        }
    }
}

namespace egzaminacyjne2
{
    public partial class MainPage : ContentPage
    {

        int R = 0;
        int G = 0;
        int B = 0;
        public MainPage()
        {
            InitializeComponent();
        }
        // dlaczego slidery nie zmieniaja koloru po jednej zmianie
        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            if (colorR == null) return;
            R = (int)colorR.Value;
            ColorBox.BackgroundColor = Color.FromRgb(R,G,B);
        }

        private void Slider_ValueChanged_1(object sender, ValueChangedEventArgs e)
        {
            if (colorG == null) return;
            G = (int)colorG.Value;
            ColorBox.BackgroundColor = Color.FromRgb(R, G, B);
        }

        private void Slider_ValueChanged_2(object sender, ValueChangedEventArgs e)
        {
            if (colorB == null) return;
            B = (int)colorB.Value;
            ColorBox.BackgroundColor = Color.FromRgb( R, G, B);
        }

        private void Pobierz_Clicked(object sender, EventArgs e)
        {
            Zwrocona.Text = R.ToString() + "," + G.ToString() + "," + B.ToString();
        }
    }
}

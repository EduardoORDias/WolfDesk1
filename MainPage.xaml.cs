namespace WolfDesk1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            ImagemAnimada();
        }

        async void ImagemAnimada()
        {
            await Task.Delay(500);

            for (int i = 0; i < 3; i++)
            {
                await Task.WhenAll(
                    imgWolf.ScaleTo(1.15, 500, Easing.SinInOut),
                    imgEspada.ScaleTo(1.3, 500, Easing.SinInOut)
                );

                await Task.WhenAll(
                    imgWolf.ScaleTo(1.0, 500, Easing.SinInOut),
                    imgEspada.ScaleTo(1.0, 500, Easing.SinInOut)
                );
            }

            await Task.Delay(400);

            Application.Current.MainPage = new NavigationPage(new pgLogin());
        }
    }
}


namespace WolfDesk1;

public partial class pgPrincipal : ContentPage
{
    public pgPrincipal()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        this.Opacity = 0;
        this.FadeTo(1, 500);
    }

    async void AbrirChamado_Tapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new pgCadastroChamado());
    }
}
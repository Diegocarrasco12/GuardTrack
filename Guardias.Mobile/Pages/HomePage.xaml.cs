namespace Guardias.Mobile.Pages;

public partial class HomePage : ContentPage
{
    public HomePage(string username)
    {
        InitializeComponent();

        WelcomeLabel.Text = $"Usuario conectado: {username}";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        MainContent.Opacity = 0;
        MainContent.TranslationY = 30;
        
        ElectricLine.Opacity = 0;
        ElectricLine.TranslationY = -40;

        _ = AnimateElectricLine();

        await Task.WhenAll(
            MainContent.FadeTo(1, 500, Easing.CubicOut),
            MainContent.TranslateTo(0, 0, 500, Easing.CubicOut)
        );
    }

    private async Task AnimateElectricLine()
    {
        await ElectricLine.FadeTo(1, 70);
        await ElectricLine.FadeTo(0.35, 70);
        await ElectricLine.FadeTo(1, 70);
        await ElectricLine.FadeTo(0.55, 120);

        while (true)
        {
            ElectricLine.TranslationY = -40;
            ElectricLine.Opacity = 0.7;

            await ElectricLine.TranslateTo(0, 780, 3000, Easing.Linear);

            await ElectricLine.FadeTo(0.15, 180);
            await Task.Delay(300);
        }
    }

    private async void StartRouteButton_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RecorridoPage());
    }

    private void LogoutButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.MainPage = new NavigationPage(new LoginPage());
    }
}
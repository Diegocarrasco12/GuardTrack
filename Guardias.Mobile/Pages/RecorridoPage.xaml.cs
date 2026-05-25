namespace Guardias.Mobile.Pages;

public partial class RecorridoPage : ContentPage
{
    private readonly DateTime _startTime;
    private bool _isRunning = true;

    public RecorridoPage()
    {
        InitializeComponent();

        _startTime = DateTime.Now;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        MainContent.Opacity = 0;
        MainContent.TranslationY = 30;

        await Task.WhenAll(
            MainContent.FadeTo(1, 500, Easing.CubicOut),
            MainContent.TranslateTo(0, 0, 500, Easing.CubicOut)
        );

        StartTimer();
    }

    private void StartTimer()
    {
        Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
        {
            if (!_isRunning)
                return false;

            var elapsed = DateTime.Now - _startTime;
            TimerLabel.Text = elapsed.ToString(@"hh\:mm\:ss");

            return true;
        });
    }

    private async void ScanButton_Clicked(object sender, EventArgs e)
    {
        StatusLabel.Text = "Lector QR pendiente de implementar.";

        await DisplayAlert(
            "Escanear ubicación",
            "En el siguiente paso conectaremos el lector QR.",
            "OK");
    }

    private async void FinishButton_Clicked(object sender, EventArgs e)
    {
        bool confirmar = await DisplayAlert(
            "Terminar recorrido",
            "¿Deseas finalizar la ronda actual?",
            "Sí, terminar",
            "Cancelar");

        if (!confirmar)
            return;

        _isRunning = false;

        StatusLabel.Text = "Recorrido finalizado.";

        await DisplayAlert(
            "Recorrido finalizado",
            "La ronda fue finalizada correctamente.",
            "OK");

        await Navigation.PopAsync();
    }

    private async void BackButton_Clicked(object sender, EventArgs e)
    {
        _isRunning = false;
        await Navigation.PopAsync();
    }
}
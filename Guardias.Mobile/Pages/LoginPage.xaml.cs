using Guardias.Mobile.Services;
using Guardias.Shared.DTOs.Auth;

namespace Guardias.Mobile.Pages;

public partial class LoginPage : ContentPage
{
    private readonly AuthApiService _authApiService = new();

    public LoginPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        LoginContent.Opacity = 0;
        LoginContent.TranslationY = 35;

        ElectricLine.Opacity = 0;
        ElectricLine.TranslationY = -40;

        _ = AnimateElectricLine();

        await Task.WhenAll(
            LoginContent.FadeTo(1, 600, Easing.CubicOut),
            LoginContent.TranslateTo(0, 0, 600, Easing.CubicOut),
            GlowTop.RotateTo(360, 16000),
            GlowBottom.RotateTo(-360, 18000)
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
            ElectricLine.Opacity = 0.75;

            await ElectricLine.TranslateTo(0, 780, 2800, Easing.Linear);

            await ElectricLine.FadeTo(0.15, 180);
            await Task.Delay(250);
        }
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        MessageLabel.Text = string.Empty;

        var username = UsernameEntry.Text?.Trim() ?? string.Empty;
        var password = PasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageLabel.Text = "Ingresa usuario y contraseña.";
            return;
        }

        SetLoading(true);

        var response = await _authApiService.LoginAsync(new LoginRequestDto
        {
            Username = username,
            Password = password
        });

        SetLoading(false);

        if (response is null || !response.Success)
        {
            MessageLabel.Text = response?.Message ?? "No se pudo iniciar sesión.";
            return;
        }

        var displayName = response.User?.FullName ?? username;

        await Navigation.PushAsync(new HomePage(displayName));
    }

    private void SetLoading(bool isLoading)
    {
        LoadingIndicator.IsVisible = isLoading;
        LoadingIndicator.IsRunning = isLoading;
        LoginButton.IsEnabled = !isLoading;
    }
}
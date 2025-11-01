using System.Collections.Generic;

namespace TallerSemana3Gordon.Views;

public partial class Login : ContentPage
{
    private readonly Dictionary<string, string> _cred = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Carlos"] = "carlos123",
        ["Ana"] = "ana123",
        ["Jose"] = "jose123"
    };

    public Login()
    {
        InitializeComponent();
    }

    private async void BtnIngresar_Clicked(object sender, EventArgs e)
    {
        var u = txtUsuario.Text?.Trim() ?? "";
        var p = txtClave.Text ?? "";

        if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
        {
            await DisplayAlert("Alerta", "Ingrese usuario y contraseña", "OK");
            return;
        }

        if (_cred.TryGetValue(u, out var ok) && ok == p)
        {
            await DisplayAlert("Bienvenido", $"Hola {u}", "OK");
            await Navigation.PushAsync(new Principal());
        }
        else
        {
            await DisplayAlert("Error", "Usuario/Contraseña incorrectos", "Cerrar");
        }
    }

    private void BtnLimpiar_Clicked(object sender, EventArgs e)
    {
        txtUsuario.Text = "";
        txtClave.Text = "";
        txtUsuario.Focus();
    }
}

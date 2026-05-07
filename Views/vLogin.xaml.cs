using ccascoExamen.Models;

namespace ccascoExamen.Views;

public partial class vLogin : ContentPage
{
    private static readonly Dictionary<string, string> UsuariosValidos = new()
    {
        { "estudiante", "moviles" },
        { "uisrael", "2025" }
    };

    public vLogin()
    {
        InitializeComponent();
    }

    private async void OnIniciarSesionClicked(object sender, EventArgs e)
    {
        string usuario = EntryUsuario.Text?.Trim() ?? string.Empty;
        string contrasena = EntryContraseña.Text ?? string.Empty;

        if (UsuariosValidos.TryGetValue(usuario, out var password) && password == contrasena)
        {
            DatosGlobales.UsuarioConectado = usuario;
            await Navigation.PushAsync(new vRegistro());
        }
        else
        {
            await DisplayAlertAsync("Error", "Usuario o contraseña incorrectos", "OK");
            EntryContraseña.Text = string.Empty;
        }
    }
}
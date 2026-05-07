using ccascoExamen.Models;

namespace ccascoExamen.Views;

public partial class vRegistro : ContentPage
{
    private const decimal TASA_CALCULO = 0.04m;

    public vRegistro()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        LabelUsuarioConectado.Text = $"Usuario conectado: {DatosGlobales.UsuarioConectado}";
        DatePickerFecha.Date = DateTime.Now;

        var paises = new[] { "Ecuador", "Perú", "Colombia", "Venezuela", "Chile", "Argentina", "Brasil", "México" };
        PickerPais.ItemsSource = paises;
        PickerPais.SelectedIndexChanged += OnPaisSelectedChanged;
    }

    private void OnPaisSelectedChanged(object sender, EventArgs e)
    {
        if (PickerPais.SelectedIndex == -1)
        {
            PickerCiudad.ItemsSource = new[] { "" };
            return;
        }

        string paisSeleccionado = (string)PickerPais.SelectedItem;
        string[] ciudades = paisSeleccionado switch
        {
            "Ecuador" => new[] { "Quito", "Guayaquil", "Cuenca", "Ambato", "Loja" },
            "Perú" => new[] { "Lima", "Arequipa", "Cusco", "Trujillo", "Piura" },
            "Colombia" => new[] { "Bogotá", "Medellín", "Cali", "Barranquilla", "Cartagena" },
            "Venezuela" => new[] { "Caracas", "Valencia", "Maracaibo", "Barquisimeto", "Ciudad Guayana" },
            "Chile" => new[] { "Santiago", "Valparaíso", "Concepción", "Valdivia", "Punta Arenas" },
            "Argentina" => new[] { "Buenos Aires", "Córdoba", "Rosario", "Mendoza", "La Plata" },
            "Brasil" => new[] { "São Paulo", "Río de Janeiro", "Brasilia", "Salvador", "Fortaleza" },
            "México" => new[] { "Ciudad de México", "Guadalajara", "Monterrey", "Cancún", "Playa del Carmen" },
            _ => new[] { "" }
        };
        PickerCiudad.ItemsSource = ciudades;
    }

    private void OnCalcularPagoClicked(object sender, EventArgs e)
    {
        if (decimal.TryParse(EntryMontoInicial.Text, out decimal monto) && monto > 0)
        {
            decimal pagoMensual = monto * TASA_CALCULO;
            EntryPagoMensual.Text = pagoMensual.ToString("F2");
        }
        else
        {
            DisplayAlertAsync("Error", "Ingrese un monto válido", "OK");
        }
    }

    private async void OnVerResumenClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EntryNombre.Text) ||
            string.IsNullOrWhiteSpace(EntryApellido.Text) ||
            string.IsNullOrWhiteSpace(EntryEdad.Text) ||
            string.IsNullOrWhiteSpace(EntryMontoInicial.Text) ||
            string.IsNullOrWhiteSpace(EntryPagoMensual.Text) ||
            PickerPais.SelectedIndex == -1 ||
            PickerCiudad.SelectedIndex == -1)
        {
            await DisplayAlertAsync("Validación", "Por favor complete todos los campos", "OK");
            return;
        }

        DatosGlobales.Nombre = EntryNombre.Text;
        DatosGlobales.Apellido = EntryApellido.Text;
        DatosGlobales.Edad = EntryEdad.Text;
        DatosGlobales.Fecha = $"{DatePickerFecha.Date:dd/MM/yyyy}";
        DatosGlobales.Pais = PickerPais.SelectedItem?.ToString();
        DatosGlobales.Ciudad = PickerCiudad.SelectedItem?.ToString();
        DatosGlobales.MontoInicial = EntryMontoInicial.Text;
        DatosGlobales.PagoMensual = EntryPagoMensual.Text;

        Navigation.PushAsync(new vResumen());

    }
}
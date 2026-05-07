using ccascoExamen.Models;

namespace ccascoExamen.Views;

public partial class vResumen : ContentPage
{
    private const int CUOTAS = 4;

    public vResumen()
    {
        InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        LabelUsuarioConectado.Text = $"Usuario conectado: {DatosGlobales.UsuarioConectado}";

        LabelNombre.Text = DatosGlobales.Nombre ?? "-";
        LabelApellido.Text = DatosGlobales.Apellido ?? "-";
        LabelEdad.Text = DatosGlobales.Edad ?? "-";
        LabelFecha.Text = DatosGlobales.Fecha ?? "-";
        LabelCiudad.Text = DatosGlobales.Ciudad ?? "-";
        LabelPais.Text = DatosGlobales.Pais ?? "-";
        LabelMontoInicial.Text = DatosGlobales.MontoInicial ?? "-";
        LabelPagoMensual.Text = DatosGlobales.PagoMensual ?? "-";

        // Pago Total = Monto Inicial + (Pago Mensual * 4 cuotas)
        if (decimal.TryParse(DatosGlobales.MontoInicial, out decimal montoInicial) &&
            decimal.TryParse(DatosGlobales.PagoMensual, out decimal pagoMensual))
        {
            decimal pagoTotal = montoInicial + (pagoMensual * CUOTAS);
            LabelPagoTotal.Text = pagoTotal.ToString("F2");
        }
    }
}
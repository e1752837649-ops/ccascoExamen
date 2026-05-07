using ccascoExamen.Models;

namespace ccascoExamen.Views;

public partial class vResumen : ContentPage
{
    private const int MESES_PAGO = 4;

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

        if (decimal.TryParse(DatosGlobales.PagoMensual, out decimal pago))
        {
            decimal pagoTotal = pago * MESES_PAGO;
            LabelPagoTotal.Text = pagoTotal.ToString("F2");
        }
    }
}
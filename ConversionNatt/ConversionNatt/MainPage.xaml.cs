namespace ConversionNatt;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnConvertirClicked(object sender, EventArgs e)
    {
        // Validamos que los valores sean números reales y que la tasa sea mayor a cero
        if (double.TryParse(MontoEntry.Text, out double monto) &&
            double.TryParse(TasaEntry.Text, out double tasa) && tasa > 0)
        {
            double totalUSD = monto / tasa;
            ResultadoLabel.Text = $"Total USD: ${totalUSD:F2}";
        }
        else
        {
            ResultadoLabel.Text = "Ingrese valores válidos (la tasa debe ser mayor a 0).";
        }
    }
}
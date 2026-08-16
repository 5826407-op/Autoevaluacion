namespace RestaNatt;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalcularDiferenciaClicked(object sender, EventArgs e)
    {
        // Validamos que ambas entradas sean números enteros válidos
        if (int.TryParse(Edad1Entry.Text, out int edad1) &&
            int.TryParse(Edad2Entry.Text, out int edad2))
        {
            // Math.Abs nos asegura que la diferencia siempre sea un número positivo
            int diferencia = Math.Abs(edad1 - edad2);
            ResultadoLabel.Text = $"La diferencia es: {diferencia} años";
        }
        else
        {
            ResultadoLabel.Text = "Por favor, ingrese edades válidas en ambos campos.";
        }
    }
}
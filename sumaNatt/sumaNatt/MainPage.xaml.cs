namespace sumaNatt;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnSumarClicked(object sender, EventArgs e)
    {
        if (double.TryParse(Num1Entry.Text, out double numero1) &&
            double.TryParse(Num2Entry.Text, out double numero2))
        {
            double suma = numero1 + numero2;
            ResultadoLabel.Text = $"Resultado: {suma}";
        }
        else
        {
            ResultadoLabel.Text = "Por favor, ingrese números válidos en ambos campos.";
        }
    }
}
namespace QuizNatt;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnEvaluarQuizClicked(object sender, EventArgs e)
    {
        int puntaje = 0;

        // Validar Pregunta 1 (Respuesta correcta: B - 1821)
        if (P1_B.IsChecked)
        {
            puntaje++;
        }

        // Validar Pregunta 2 (Respuesta correcta: A - Septiembre)
        if (P2_A.IsChecked)
        {
            puntaje++;
        }

        // Validar Pregunta 3 (Respuesta correcta: A - José Matías Delgado)
        if (P3_A.IsChecked)
        {
            puntaje++;
        }

        // Mostrar resultado final
        ResultadoLabel.Text = $"Puntuación: {puntaje} de 3 correctas";
    }
}
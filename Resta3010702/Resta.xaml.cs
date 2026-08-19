namespace Resta3010702;

public partial class Resta : ContentPage
{
	public Resta()
	{
		InitializeComponent();
	}
    private void OnCalcularDiferenciaClicked(object sender, EventArgs e)
    {
        if (int.TryParse(TxtEdad1.Text, out int edad1) &&
            int.TryParse(TxtEdad2.Text, out int edad2) &&
            edad1 >= 0 && edad2 >= 0)
        {
            int diferencia = Math.Abs(edad1 - edad2);
            LblResultado.Text = $"La diferencia es de {diferencia} años.";
        }
        else
        {
            LblResultado.Text = "Por favor, ingrese edades válidas.";
        }
    }
}
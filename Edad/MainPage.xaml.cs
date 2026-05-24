namespace Edad
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();

        }
        private void OnVerificarEdad(object sender, EventArgs e)
        {
            int edad = 0;
            edad = Convert.ToInt32(entradaEdad.Text);
            
            if(edad>=18)
            {
                lblResult.Text = "Eres MAYOR de Edad";
            }
            else
                lblResult.Text = "NO Eres MAYOR de Edad";
        }

    }
}

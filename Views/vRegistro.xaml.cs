namespace lgavidiaS3.Views;

public partial class vRegistro : ContentPage
{
	public vRegistro()
	{
		InitializeComponent();
	}


    private void btnGuardar_Clicked(object sender, EventArgs e)
    {
		try
		{
			string usuario= txtUsuarioRegistro.Text;
			string contraseña=txtContraseñaRegistro.Text;
			Navigation.PushAsync(new vlogin(usuario, contraseña));
			DisplayAlert("Alerta", "Usuario registrado correctamente", "OK ");

		}
		catch (Exception ex)
		{

			Console.WriteLine(ex.Message);
		}

    }
}
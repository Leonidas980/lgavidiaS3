namespace lgavidiaS3.Views;

public partial class vlogin : ContentPage
{
    string usuario = " ";
    string contraseña = " ";

	public vlogin()
	{
		InitializeComponent();
	}

    public vlogin(string usuarioregistro, string contrasenaregistro)
    {
        InitializeComponent();
        usuario= usuarioregistro;       //se almacena los datos que envio
        contraseña= contrasenaregistro;
    }

    private void btnIniciarSesion_Clicked(object sender, EventArgs e)
    {
        try
        {
            string usuarioIngresado = txtUsuario.Text;
            string contraseñaIngresada = txtContraseña.Text;
            if (usuario == usuarioIngresado && contraseña == contraseñaIngresada)
            {

                Navigation.PushAsync(new vPrincipal(usuario, contraseña)); //abre principal
            }
            else
            {
                DisplayAlert("ERROR", "USUARIO Y/O CONTRASEÑA INCORRECTOS", "CERRA");

            }


        }
        catch (Exception ex)
        {

            Console.WriteLine("ERROR " + ex.Message);
        }
        

    }

    private void btnRegistro_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new vRegistro()); // abre registro

    }
}
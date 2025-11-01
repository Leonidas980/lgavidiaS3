namespace lgavidiaS3.Views;

public partial class vPrincipal : ContentPage
{
	public vPrincipal(string usuario, string contrasena)
	{
		InitializeComponent();
		txtUsuario.Text = "El usuario es " + usuario;
		txtContraseña.Text= "La contraseña es " +contrasena;
	}
}
using ServiceShopMobile.Data;

namespace ServiceShopMobile;

public partial class LoginPage : ContentPage
{
	RestService _restService = new RestService();
	public LoginPage()
	{
		InitializeComponent();
	}

	async void OnLoginClicked(object sender, EventArgs e)
	{
		bool response = await _restService.LoginAsync(EmailEntry.Text, PasswordEntry.Text);

		if (response)
		{
			await Shell.Current.GoToAsync("///TicketsPage");
		}
		else
		{
			ErrorLabel.Text = "Login failed.";
			ErrorLabel.IsVisible = true;
		}
	}
}
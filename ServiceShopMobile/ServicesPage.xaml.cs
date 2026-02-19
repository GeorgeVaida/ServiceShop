using ServiceShopMobile.Data;
using ServiceShopMobile.Models;
using System.Threading.Tasks;


namespace ServiceShopMobile;

public partial class ServicesPage : ContentPage
{
	RestService _service = new RestService();
	public ServicesPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
		var services = await _service.GetServicesAsync();
		ServicesListView.ItemsSource = services;
    }

	public void OnCreateClicked(object sender, EventArgs e)
	{
		Navigation.PushAsync(new ServiceDetailPage());
    }

	public async void OnDetailsClicked(object sender, EventArgs e)
	{
		var button = sender as Button;
		if (button?.BindingContext is Service service)
		{
			await Navigation.PushAsync(new ServiceDetailPage(service));
        }
    }
}
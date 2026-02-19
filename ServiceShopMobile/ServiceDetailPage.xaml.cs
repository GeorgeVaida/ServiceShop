using ServiceShopMobile.Models;
using ServiceShopMobile.Data;

namespace ServiceShopMobile;

public partial class ServiceDetailPage : ContentPage
{
	RestService restService = new RestService();
	Service _serviceItem;
	bool _create;


    public ServiceDetailPage()
	{
		InitializeComponent();
		_serviceItem = new Service();
		_create = true;
		Title = "Create Service";
       
	}

	public ServiceDetailPage(Service service)
	{
		InitializeComponent();
		_serviceItem = service;
		_create = false;
		
		ServiceNameEntry.Text = _serviceItem.Name;
		PriceEntry.Text = _serviceItem.Price.ToString();

        Title = "Edit Service";
		
	}
	private async void OnSaveClicked(object sender, EventArgs e)
	{
		_serviceItem.Name = ServiceNameEntry.Text;
		if (decimal.TryParse(PriceEntry.Text, out decimal price))
		{
			_serviceItem.Price = price;
			await restService.SaveServiceAsync(_serviceItem, _create);
			await Navigation.PopAsync();
		}
		else
		{
			await DisplayAlert("Invalid Input", "Please enter a valid price.", "OK");
		}
    }

	public async void OnDeleteClicked(object sender, EventArgs e)
	{
		bool confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this service?", "Yes", "No");
		if (confirm)
		{
			await restService.DeleteServiceAsync(_serviceItem.ID);
			await Navigation.PopAsync();
		}
    }	
}
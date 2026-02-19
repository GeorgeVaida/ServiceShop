using ServiceShopMobile.Data;
using ServiceShopMobile.Models;
using Device = ServiceShopMobile.Models.Device;


namespace ServiceShopMobile;

public partial class DeviceListPage : ContentPage
{
    RestService _service = new RestService();
    public DeviceListPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        List<Device> devices = await _service.GetDevicesAsync();
        DevicesList.ItemsSource = devices;
    }

    public void OnCreateDeviceClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new DeviceDetailPage());
    }

    protected void OnDetailsClicked(object sender, EventArgs e)
    {
        if (sender is Button button && button.BindingContext is Device device)
        {
            Navigation.PushAsync(new DeviceDetailPage(device));
        }
    }
}
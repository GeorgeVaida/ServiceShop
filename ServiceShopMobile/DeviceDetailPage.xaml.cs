using ServiceShopMobile.Data;
using ServiceShopMobile.Models;
using System.Threading.Tasks;
using Device = ServiceShopMobile.Models.Device;

namespace ServiceShopMobile;

public partial class DeviceDetailPage : ContentPage
{
	RestService _service = new RestService();
	Device _device;
	bool _create;

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await LoadCategoriesAndCustomers();
    }


	// For loading drop down lists
	public async Task LoadCategoriesAndCustomers()
	{
		

        var categories = await _service.GetCategoriesAsync();
        CategoryPicker.ItemsSource = categories;

		if (!_create)
		{
            var selectedCategory = categories.FirstOrDefault(c => c.ID == _device.CategoryID);
			if (selectedCategory != null)
			{
                CategoryPicker.SelectedItem = selectedCategory;
            }
        }
		else
		{
			var customers = await _service.GetCustomersAsync();

			CustomerPicker.ItemsSource = customers;
			CustomerLabel.IsVisible = true;
			CustomerPicker.IsVisible = true;
        }

    }



    public DeviceDetailPage()
	{
		InitializeComponent();
		_device = new Device();
		_create = true;
		Title = "Create Device";
    }

	public DeviceDetailPage(Device device)
	{
		InitializeComponent();
		_device = device;
		_create = false;
		Title = "Edit Device";
		ModelEntry.Text = _device.ModelName;
		SerialNumberEntry.Text = _device.SerialNumber;
		DeleteBtn.IsVisible = true;
    }

	public async void OnSaveClicked(object sender, EventArgs e)
	{
		_device.ModelName = ModelEntry.Text;
		_device.SerialNumber = SerialNumberEntry.Text;


		var selectedCategory = CategoryPicker.SelectedItem as Category;
        if (selectedCategory == null)
        {
            await DisplayAlert("Error", "You must select a Category", "OK");
            return;
        }
        _device.CategoryID = selectedCategory.ID;

		if (_create)
		{
			var selectedCustomer = CustomerPicker.SelectedItem as Customer;
			if (selectedCustomer == null)
			{
				await DisplayAlert("Error", "You must select a Customer", "OK");
				return;
			}
			_device.CustomerID = selectedCustomer.ID;
        }

        await _service.SaveDeviceAsync(_device, _create);
		await Navigation.PopAsync();
    }

    async void OnDeleteClicked(object sender, EventArgs e)
    {
        await _service.DeleteDeviceAsync(_device.ID);
        await Navigation.PopAsync();
    }
}
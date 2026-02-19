using ServiceShopMobile.Models;
using ServiceShopMobile.Data;
using Device = ServiceShopMobile.Models.Device;

namespace ServiceShopMobile;

public partial class TicketDetailPage : ContentPage
{
	RestService restService = new RestService();
	Ticket _ticket = new Ticket();
    bool _create = false;
	List<SelectedServices> _SelectedServices = new List<SelectedServices>();
    public TicketDetailPage()
	{
		InitializeComponent();
		_ticket = new Ticket();
		_create = true;

		DevicePicker.IsVisible = true;

		StatusPicker.SelectedItem = "Open";
    }

	public TicketDetailPage(Ticket ticket)
	{
		InitializeComponent();
		_ticket = ticket;
		_create = false;

		DevicePicker.IsVisible = false;
		DeleteBtn.IsVisible = true;

        DateLabel.Text = $"Created: {_ticket.CreatedAt}";
		StatusPicker.SelectedItem = _ticket.Status;
    }
	
	protected override async void OnAppearing()
	{
		base.OnAppearing();
        
        await LoadDevices();
		await LoadServices();
    }

	async Task LoadDevices()
	{
		var devices = await restService.GetDevicesAsync();
		if (_create)
		{
			DevicePicker.ItemsSource = devices;
        }
		else
		{
			var device = devices.FirstOrDefault(d => d.ID == _ticket.DeviceID);
			DeviceNameLabel.Text = $"Device: {device.ModelName} | Serial: {device.SerialNumber}";
        }
    }

	async Task LoadServices()
	{
		var serviceList = await restService.GetServicesAsync();
		_SelectedServices.Clear();

		foreach(var service in serviceList)
		{
			bool isChecked = false;

			if (!_create && _ticket.TicketDatas != null)
			{
				isChecked = _ticket.TicketDatas.Any(td => td.ServiceID == service.ID);
            }

			_SelectedServices.Add(new SelectedServices
			{
				ServiceID = service.ID,
				Name = service.Name,
				Price = service.Price,
				IsSelected = isChecked
			});
        }
        ServicesCollection.ItemsSource = null;
        ServicesCollection.ItemsSource = _SelectedServices;
    }

    async void OnSaveClicked(object sender, EventArgs e)
	{
		if (_create)
		{
			var selectedDevice = DevicePicker.SelectedItem as Device;
			if (selectedDevice == null)
			{
				await DisplayAlert("Error", "Please select a device.", "OK");
				return;
			}
			_ticket.DeviceID = selectedDevice.ID;
		}

		_ticket.Status = StatusPicker.SelectedItem.ToString();


        _ticket.TicketDatas.Clear();
        var selectedServiceIDs = _SelectedServices.Where(s => s.IsSelected).ToList();
		foreach(var service in selectedServiceIDs)
		{
			_ticket.TicketDatas.Add(new TicketData
			{
				ServiceID = service.ServiceID,
			});
        }

        await restService.SaveTicketAsync(_ticket, _create);
        await Navigation.PopAsync();
    }

	async void OnDeleteClicked(object sender, EventArgs e)
	{
		var confirm = await DisplayAlert("Confirm Delete", "Are you sure you want to delete this ticket?", "Yes", "No");
		if (confirm)
		{
			await restService.DeleteTicketAsync(_ticket.ID);
			await Shell.Current.GoToAsync("..");
		}
    }
}
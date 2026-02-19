using ServiceShopMobile.Data;
using ServiceShopMobile.Models;

namespace ServiceShopMobile;

public partial class TicketListPage : ContentPage
{
    RestService _service = new RestService();
    

    public TicketListPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        List<Ticket> tickets = await _service.GetTicketsAsync();
        TicketList.ItemsSource = tickets;
    }

    public void OnCreatetClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new TicketDetailPage());
    }

    public void OnDetailsClicked(object sender, EventArgs e)
    {
        var ticket = (sender as Button).BindingContext as Ticket;
        Navigation.PushAsync(new TicketDetailPage(ticket));
    }
}
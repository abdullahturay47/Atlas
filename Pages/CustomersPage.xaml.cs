using Atlas.Models;
using Atlas.Services;

namespace Atlas.Pages;

public partial class CustomersPage : ContentPage
{
    private readonly CustomerService _customerService;


    public CustomersPage(CustomerService customerService)
    {
        InitializeComponent();

        _customerService = customerService;
    }


    protected override void OnAppearing()
    {
        base.OnAppearing();

        LoadCustomers();
    }


    private void LoadCustomers()
    {
        var customers = _customerService.GetAll();

        CustomersList.ItemsSource = customers;
    }


    private async void AddCustomer_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(
            new AddCustomerPage(_customerService)
        );
    }


    private async void CustomersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;


        var customer = e.CurrentSelection[0] as Customer;


        if (customer != null)
        {
            await DisplayAlert(
                "Test",
                $"Ad: {customer.FullName}\nTelefon: {customer.Phone}\nAdres: {customer.Address}\nNot: {customer.Notes}",
                "Tamam"
            );


            await Navigation.PushAsync(
                new CustomerDetailPage(
                    customer,
                    _customerService
                )
            );
        }


        CustomersList.SelectedItem = null;
    }
}
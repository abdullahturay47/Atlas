using Atlas.Models;
using Atlas.Services;

namespace Atlas.Pages;

public partial class CustomerDetailPage : ContentPage
{
    private readonly CustomerService _customerService;
    private readonly Customer _customer;


    public CustomerDetailPage(Customer customer, CustomerService customerService)
    {
        InitializeComponent();

        _customer = customer;
        _customerService = customerService;

        NameLabel.Text = customer.FullName;

        PhoneLabel.Text = $"?? Telefon: {customer.Phone}";

        AddressLabel.Text = $"?? Adres: {customer.Address}";

        NotesLabel.Text = $"?? Not: {customer.Notes}";

        DateLabel.Text = $"?? Tarih: {customer.CreatedAt}";
    }


    private async void Delete_Clicked(object sender, EventArgs e)
    {
        bool result = await DisplayAlert(
            "Sil",
            "Müþteri silinsin mi?",
            "Evet",
            "Hayýr");


        if (result)
        {
            _customerService.Delete(_customer);

            await Navigation.PopAsync();
        }
    }
}
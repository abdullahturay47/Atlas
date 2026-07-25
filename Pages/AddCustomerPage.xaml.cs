using Atlas.Models;
using Atlas.Services;

namespace Atlas.Pages;

public partial class AddCustomerPage : ContentPage
{
    private readonly CustomerService _customerService;

    public AddCustomerPage(CustomerService customerService)
    {
        InitializeComponent();

        _customerService = customerService;

        SaveButton.Clicked += SaveButton_Clicked;
    }


    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FullNameEntry.Text))
        {
            await DisplayAlert("Uyarý", "Ad Soyad giriniz.", "Tamam");
            return;
        }


        Customer customer = new Customer
        {
            FullName = FullNameEntry.Text,
            Phone = PhoneEntry.Text ?? "",
            Address = AddressEntry.Text ?? "",
            Notes = NotesEditor.Text ?? "",
            CreatedAt = DateTime.Now
        };


        _customerService.Add(customer);


        await DisplayAlert(
            "Baþarýlý",
            "Müþteri kaydedildi.",
            "Tamam"
        );


        FullNameEntry.Text = "";
        PhoneEntry.Text = "";
        AddressEntry.Text = "";
        NotesEditor.Text = "";
    }
}
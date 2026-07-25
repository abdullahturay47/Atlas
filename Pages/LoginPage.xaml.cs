namespace Atlas.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void LoginButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text))
        {
            await DisplayAlert("Uyarý", "E-posta alanýný doldurun.", "Tamam");
            return;
        }

        if (string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Uyarý", "Þifre alanýný doldurun.", "Tamam");
            return;
        }

        await Navigation.PushAsync(new DashboardPage());
    }
}
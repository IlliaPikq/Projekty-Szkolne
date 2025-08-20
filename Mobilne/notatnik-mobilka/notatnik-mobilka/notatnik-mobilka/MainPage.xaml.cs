using Microsoft.Maui.Controls;

namespace notatnik_mobilka;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnNowyPlikClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EdytorPage());
    }

    private async void OnListaPlikowClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ListaPlikowPage());
    }
}

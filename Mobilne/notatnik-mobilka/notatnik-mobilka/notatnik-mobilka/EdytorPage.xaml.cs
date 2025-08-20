using System;
using System.IO;
using Microsoft.Maui.Controls;

namespace notatnik_mobilka;

public partial class EdytorPage : ContentPage
{
    private string folderSciezka = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Moje notatki");

    private async void Wroc(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    public EdytorPage()
    {
        InitializeComponent();
        if (!Directory.Exists(folderSciezka))
        {
            Directory.CreateDirectory(folderSciezka);
        }
    }

    private async void OnZapiszClicked(object sender, EventArgs e)
    {
        string nazwaPliku = NazwaNotatki.Text;
        string tresc = TrescNotatki.Text;

        if (string.IsNullOrWhiteSpace(nazwaPliku))
        {
            Komunikat.Text = "Brak nazwy pliku.";
            return;
        }

        try
        {
            string sciezka = Path.Combine(folderSciezka, $"{nazwaPliku}.txt");
            File.WriteAllText(sciezka, tresc);
            Komunikat.Text = "Notatka zapisana!";
            Komunikat.TextColor = Colors.Green;
        }
        catch (Exception ex)
        {
            Komunikat.Text = "B³¹d: " + ex.Message;
        }
    }
}

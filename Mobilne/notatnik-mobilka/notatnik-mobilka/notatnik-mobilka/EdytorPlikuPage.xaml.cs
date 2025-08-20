using System;
using System.IO;
using Microsoft.Maui.Controls;

namespace notatnik_mobilka;

public partial class EdytorPlikuPage : ContentPage
{
    private string _sciezkaPliku;

    private async void Wroc(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    public EdytorPlikuPage(string nazwaPliku)
    {
        InitializeComponent();
        NazwaNotatki.Text = nazwaPliku;
        _sciezkaPliku = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Moje notatki", $"{nazwaPliku}.txt");

        if (File.Exists(_sciezkaPliku))
        {
            TrescNotatki.Text = File.ReadAllText(_sciezkaPliku);
        }
    }

    private async void ZapiszNotatke(object sender, EventArgs e)
    {
        try
        {
            File.WriteAllText(_sciezkaPliku, TrescNotatki.Text);
            Komunikat.Text = "Notatka zapisana!";
            Komunikat.TextColor = Colors.Green;
        }
        catch (Exception ex)
        {
            Komunikat.Text = "B³¹d: " + ex.Message;
            Komunikat.TextColor = Colors.Red;
        }
        Komunikat.IsVisible = true;
    }
}

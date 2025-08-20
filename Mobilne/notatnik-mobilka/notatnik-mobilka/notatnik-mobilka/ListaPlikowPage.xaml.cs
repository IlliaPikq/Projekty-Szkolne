using System;
using System.IO;
using Microsoft.Maui.Controls;

namespace notatnik_mobilka;

public partial class ListaPlikowPage : ContentPage
{
    private string folderSciezka = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Moje notatki");

    private async void Wroc(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    public ListaPlikowPage()
    {
        InitializeComponent();
        WczytajPliki();
    }

    private void WczytajPliki()
    {
        ListaPlikow.Children.Clear();

        if (!Directory.Exists(folderSciezka))
        {
            Directory.CreateDirectory(folderSciezka);
        }

        string[] pliki = Directory.GetFiles(folderSciezka, "*.txt");
        foreach (var plik in pliki)
        {
            string nazwaPliku = Path.GetFileNameWithoutExtension(plik);
            Button przyciskPliku = new Button { Text = nazwaPliku };
            przyciskPliku.Clicked += (s, e) => OtworzNotatke(nazwaPliku);
            ListaPlikow.Children.Add(przyciskPliku);
        }
    }

    private async void OtworzNotatke(string nazwaPliku)
    {
        await Navigation.PushAsync(new EdytorPlikuPage(nazwaPliku));
    }
}

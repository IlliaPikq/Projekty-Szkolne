using System;
using System.Collections.ObjectModel;
using Android.Widget;
using Microsoft.Maui.Controls;

namespace ShoppingList
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<ShoppingItem> ShoppingList { get; set; }

        public MainPage()
        {
            InitializeComponent();
            ShoppingList = new ObservableCollection<ShoppingItem>();
            shoppingListView.ItemsSource = ShoppingList;
        }

        private void OnAddButtonClicked(object sender, EventArgs e)
        {
            string name = nameEntry.Text;
            string quantityText = quantityEntry.Text;

            if (IsValidInput(name, quantityText, out int quantity))
            {
                ShoppingList.Add(new ShoppingItem { Name = name, Quantity = quantity });
                ClearInputFields();
            }
            else
            {
                DisplayAlert("Błąd", "Proszę podać poprawne dane.", "OK");
            }
        }

        private bool IsValidInput(string name, string quantityText, out int quantity)
        {
            return !string.IsNullOrWhiteSpace(name) && int.TryParse(quantityText, out quantity);
        }

        private void ClearInputFields()
        {
            nameEntry.Text = string.Empty;
            quantityEntry.Text = string.Empty;
        }

        private void OnQuantityChanged(object sender, EventArgs e, bool increase)
        {
            var item = GetShoppingItemFromSender(sender);
            if (item != null)
            {
                if (increase)
                {
                    item.Quantity++;
                }
                else
                {
                    item.Quantity--;
                    if (item.Quantity <= 0)
                    {
                        ShoppingList.Remove(item);
                    }
                }
            }
        }

        private ShoppingItem GetShoppingItemFromSender(object sender)
        {
            var button = sender as Button;
            return button?.BindingContext as ShoppingItem;
        }
    }

    public class ShoppingItem
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
    }
}

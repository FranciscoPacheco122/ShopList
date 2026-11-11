using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Models;
using ShopList.Maui.Views;

namespace ShopList.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListitem> _items;

        public MainViewModel()
        {
            Items = new ObservableCollection<ShopListitem>();
            LoadItems();
        }
        private void LoadItems()
        {
            Items.Add(new ShopListitem
            {

                Nombre = "Leche",
                Cantidad = 2,
                Comprado = false
            });

            Items.Add(new ShopListitem
            {

                Nombre = "Pan",
                Cantidad = 1,
                Comprado = true
            });

            Items.Add(new ShopListitem
            {

                Nombre = "Harina",
                Cantidad = 3,
                Comprado = false
            });
        }

        [RelayCommand]
        private async Task ShowNewItemForm()
        {
            await Shell.Current.GoToAsync(nameof(EditShopListItemPage));
        }
    }    
}

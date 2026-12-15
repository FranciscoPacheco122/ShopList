using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;
using ShopList.Maui.Views;
using System.Collections.ObjectModel;

namespace ShopList.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListitem> _items;
        public MainViewModel()
        {
            LoadItems();
        }
        public async Task LoadItems()
        {
            var allItems = await AppSQLiteDataBase.GetAllAsync();
            Items = new ObservableCollection<ShopListitem>(allItems);
        }
        [RelayCommand]
        private async Task ShowItemDetailFormAsync(ShopListitem item)
        {
            await Shell.Current.GoToAsync(
                nameof(ItemDetailPage),
                new Dictionary<string, object>
                {
                    {"Item", item }
                });
        }

        [RelayCommand]
        private async Task ShowNewItemFormAsync()
        {
            await Shell.Current.GoToAsync(
                nameof(EditShopListItemPage),
                new Dictionary<string, object>
                {
                    {"Item", new ShopListitem()},
                    {"ParentRefreshAction", RefreshAddedAsync }
                }
             );

        }

        public async Task RefreshAddedAsync(ShopListitem addedItem)
        {
            if (addedItem is not null)
            {
                Items.Add(addedItem);
            }
        }
    }
}
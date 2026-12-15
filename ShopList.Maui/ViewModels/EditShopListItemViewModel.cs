using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Models;
using ShopList.Maui.Data;

namespace ShopList.Maui.ViewModels
{
    public partial class EditShopListItemViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListitem _item;
        protected Func<ShopListitem, Task> ParentRefreshAction { get; set; }



        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListitem) item;
            }
            if (query.TryGetValue("ParentRefreshAction", out var parentRefreshAction))
            {
                ParentRefreshAction = (Func<ShopListitem, Task>)parentRefreshAction;
            }
        }
        [RelayCommand]
        public async Task SaveAsync()
        {
            await AppSQLiteDataBase.AddAsync(Item);

            await ParentRefreshAction(Item);

            await Shell.Current.GoToAsync("..");
        }
    }
}
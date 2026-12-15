using CommunityToolkit.Mvvm.ComponentModel;
using ShopList.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopList.Maui.ViewModels
{
    public partial class ItemDetailViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private ShopListitem _item;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Item", out var item))
            {
                Item = (ShopListitem)item;
            }
        }
    }
}
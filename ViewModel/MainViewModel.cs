using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager.ViewModel
{
    public partial class MainViewModel:ObservableObject
    {
        [ObservableProperty]
        string text;
        [ObservableProperty]
        ObservableCollection<string> items;
        IConnectivity connectivity;
        public MainViewModel(IConnectivity connectivity)
        {
            this.connectivity = connectivity;
            Items = new ObservableCollection<string>();
        }

        [RelayCommand]
        private async void Add()
        {
            if(string.IsNullOrWhiteSpace(Text))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Task cannot be empty", "OK");
                return;
            }
            if(connectivity.NetworkAccess != NetworkAccess.Internet)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "No internet connection", "OK");
                return;
            }
            Items.Add(Text);
            Text = string.Empty;
        }

        [RelayCommand]
        private void Delete(string item)
        {
            if (Items.Contains(item))
                Items.Remove(item);
        }

        [RelayCommand]

        async Task Tap(string s)
        {
            await Shell.Current.GoToAsync($"{nameof(DetailPage)}?Text={s}");
        }

    }
}

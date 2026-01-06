using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Qomicex.Launcher.ViewModels
{
    public partial class HomePageViewModel : ViewModelBase
    {
        [ObservableProperty]
        private bool _isShowProgress;

        [RelayCommand]
        public async Task Launch() 
        {
            IsShowProgress = true;
            try
            {
               await Task.Delay(3000);
            }
            finally
            {
                IsShowProgress = false;
            }
        }


    }
}

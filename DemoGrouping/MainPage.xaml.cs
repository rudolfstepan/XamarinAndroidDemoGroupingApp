using DemoGrouping.Data;
using DemoGrouping.ViewModels;

using Xamarin.Forms;

namespace DemoGrouping
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // BindingContext im Code setzen (keine Reactive/DI nötig)
            BindingContext = new MainViewModel(new MockRepository());
        }
    }
}

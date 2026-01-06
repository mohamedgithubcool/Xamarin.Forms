using System.Linq;
using BackButtonHomePage.ViewModels;
using Xamarin.Forms;

namespace BackButtonHomePage.Views
{
    public partial class AMasterDetailPage : MasterDetailPage
    {
        private AMasterDetailPageViewModel _vm;

        public AMasterDetailPage()
        {
            InitializeComponent();

            _vm = (AMasterDetailPageViewModel) BindingContext;
        }

        protected override bool OnBackButtonPressed()
        {
            var navStack = Detail.Navigation.NavigationStack;
            var lastNavigated = navStack.Last();

            if (lastNavigated.BindingContext is IBackButtonAware viewModel)
            {
                var shouldGoHome = viewModel.OnBackButtonPressed();
                if (shouldGoHome)
                {
                    _vm.NavigateHome();
                    return true; // Suppress default navigation
                }

                return false; // Allow default navigation
            }

            return base.OnBackButtonPressed();
        }
    }
}
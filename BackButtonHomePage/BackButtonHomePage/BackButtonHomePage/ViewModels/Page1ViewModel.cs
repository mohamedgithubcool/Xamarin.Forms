using Prism.Commands;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BackButtonHomePage.ViewModels
{
	public class Page1ViewModel : BindableBase, IBackButtonAware
    {
        public bool OnBackButtonPressed()
        {
            // Returning true indicates to the MasterDetailPage that we want to navigate home.
            return true;
        }
    }
}

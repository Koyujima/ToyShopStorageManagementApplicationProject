using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Data;
using ToyShopStorageManagementApplication.Data;
using System.Collections.ObjectModel;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ToyShopStorageManagementApplication.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class UserLoginPage : Page
    {
        public UserLoginPage()
        {
            InitializeComponent();
            Loaded += UserLoginPage_Loaded;
        }

        private void UserLoginPage_Loaded(object sender, RoutedEventArgs e)
        {
            // throw new NotImplementedException();
        }
        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(HomePage));
            Frame.BackStack.Clear();
        }

        private async void SignUpButton_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(UserSignUpPage));
        }
    }
}

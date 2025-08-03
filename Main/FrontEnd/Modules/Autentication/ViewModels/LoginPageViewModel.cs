using BioApp.Main.FrontEnd.Modules.About.Pages;
using BioApp.Main.FrontEnd.Modules.Autentication.Login.Models;
using BioApp.Main.FrontEnd.Modules.Autentication.Pages;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BioApp.Main.FrontEnd.Modules.Autentication.Login.ViewModels
{
    /// <summary>
    /// Represents the view model for the login page, providing properties and commands to manage user login data.
    /// </summary>
    public partial class LoginPageViewModel : ObservableObject
    {
        public UserLoginDataModel UserLoginData { get; set; } = new UserLoginDataModel();


        public LoginPageViewModel()
        {
 
        }

        /// <summary>
        /// This method is used to handle the login action.
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        private async Task Login()
        {
            string email = UserLoginData.Email;
            string password = UserLoginData.Password;

            await Shell.Current.GoToAsync($"//{nameof(AboutPage)}");

        }

        /// <summary>
        /// This method navigates to the Register Page.
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        private async Task GoToRegisterPage()
        {
            await Shell.Current.GoToAsync($"{nameof(RegisterPage)}");

        }
    }
}

using BioApp.Main.FrontEnd.Modules.About.Pages;
using BioApp.Main.FrontEnd.Modules.Autentication.Login.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BioApp.Main.FrontEnd.Modules.Autentication.Login.ViewModels
{
    public partial class RegisterPageViewModel : ObservableObject
    {
        public UserLoginDataModel UserLoginData { get; set; } = new UserLoginDataModel();


        public RegisterPageViewModel()
        {
 
        }


    }
}

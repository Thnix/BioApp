using BioApp.Main.FrontEnd.Utilities.CustomValidations;
using System.ComponentModel.DataAnnotations;

namespace BioApp.Main.FrontEnd.Modules.Autentication.Models
{
    public class RegisterDataModel
    {
        [Display(Name = "Correo electrónico")]
        [EmailValidation]
        public string Email { get; set; } = null!;

        
        [Display(Name = "Contraseña")]
        [MinLength(8, ErrorMessage = "Mínimo 8 caracteres.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }
}

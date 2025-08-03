using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BioApp.Main.FrontEnd.Utilities.CustomValidations
{
    /// <summary>
    /// Validates that a string is a valid email format.
    /// </summary>
    public partial class EmailValidationAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is not string email) return SetErrorMessage("El valor ingresado es incorrecto.");

            if (string.IsNullOrWhiteSpace(email)) return SetErrorMessage("El correo no puede estar vacío.");

            if (!EmailRegex().IsMatch(email)) return SetErrorMessage("Formato de correo no válido.");

            return true;
        }

        //Sets the error message and returns false
        public bool SetErrorMessage(string message)
        {
            ErrorMessage = message;
            return false;
        }

        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase, "en-US")]
        private static partial Regex EmailRegex();
    }
}


using System.ComponentModel.DataAnnotations;

namespace AlMaximo.Web.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string s_Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        public string s_Password { get; set; }
    }
}
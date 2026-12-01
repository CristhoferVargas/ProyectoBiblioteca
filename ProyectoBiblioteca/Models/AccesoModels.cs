using System.ComponentModel.DataAnnotations;

namespace ProyectoBiblioteca.Models
{
    // Modelos de formularios de acceso. No forman parte del esquema de EF.
    public class LoginModel
    {
        [Required(ErrorMessage = "Ingrese su usuario o cédula")]
        [Display(Name = "Cédula o usuario")]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "Ingrese la contraseña")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class CrearAdminModel
    {
        [Required(ErrorMessage = "Ingrese un nombre de usuario")]
        [StringLength(80, MinimumLength = 3)]
        [Display(Name = "Usuario administrador")]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Use al menos 8 caracteres")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirme la contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; }
    }

    public class CrearCuentaUsuarioModel
    {
        [Required(ErrorMessage = "Ingrese su nombre completo")]
        [StringLength(80)]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Ingrese su cédula")]
        [StringLength(30)]
        [Display(Name = "Cédula")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "Ingrese su correo electrónico")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
        [StringLength(100)]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de usuario")]
        [RegularExpression("^(Estudiante|Profesor)$", ErrorMessage = "Seleccione Estudiante o Profesor")]
        [Display(Name = "Tipo de usuario")]
        public string TipoUsuario { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Use al menos 8 caracteres")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirme la contraseña")]
        [Compare("Password", ErrorMessage = "Las contraseñas no coinciden")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; }
    }
}

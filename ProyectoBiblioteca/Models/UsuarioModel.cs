using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoBiblioteca.Models
{
    public class UsuarioModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre completo")]
        [StringLength(80)]
        [Display(Name = "Nombre Completo")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Ingrese el número de cédula")]
        [StringLength(30)]
        [Index("IX_Usuarios_Cedula", IsUnique = true)]
        [Display(Name = "Cédula")]
        public string Cedula { get; set; }

        [Required(ErrorMessage = "Ingrese el correo electrónico")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
        [StringLength(100)]
        [Display(Name = "Correo Electrónico")]
        public string Correo { get; set; }

        [Required(ErrorMessage = "Seleccione el tipo de usuario")]
        [RegularExpression("^(Estudiante|Profesor)$", ErrorMessage = "Seleccione Estudiante o Profesor")]
        [Display(Name = "Tipo de Usuario")]
        public string TipoUsuario { get; set; }

        // No se llena desde el formulario: lo asigna el repositorio
        public string Estado { get; set; }
    }
}

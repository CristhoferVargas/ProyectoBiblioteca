using System.ComponentModel.DataAnnotations;

namespace ProyectoBiblioteca.Models
{
    public class UsuarioModel
    {
        [Required(ErrorMessage = "Ingrese el nombre completo")]
        [StringLength(80)]
        [Display(Name = "Nombre Completo")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "Ingrese el número de tarjeta o carné")]
        [StringLength(30)]
        [Display(Name = "Número de Tarjeta / Carné")]
        public string NumeroTarjeta { get; set; }

        [Required(ErrorMessage = "Ingrese el correo electrónico")]
        [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
        [StringLength(100)]
        [Display(Name = "Correo Electrónico")]
        public string Correo { get; set; }

        // No se llena desde el formulario: lo asigna el repositorio
        public string Estado { get; set; }
    }
}

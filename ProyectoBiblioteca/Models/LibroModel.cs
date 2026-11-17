using System.ComponentModel.DataAnnotations;

namespace ProyectoBiblioteca.Models
{
    public class LibroModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese el título del libro")]
        [StringLength(100)]
        [Display(Name = "Título del Libro")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "Ingrese el autor")]
        [StringLength(80)]
        public string Autor { get; set; }

        [Required(ErrorMessage = "Ingrese la cantidad de copias")]
        [Range(0, 10000, ErrorMessage = "Las copias deben estar entre 0 y 10000")]
        [Display(Name = "Copias Iniciales en Stock")]
        public int Stock { get; set; }
    }
}

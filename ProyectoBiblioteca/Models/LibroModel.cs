using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace ProyectoBiblioteca.Models
{
    [Table("Libros", Schema = "dbo")]
    public class LibroModel
    {
        [Column("IdLibro")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese el título del libro")]
        [StringLength(100)]
        [Display(Name = "Título del Libro")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "Ingrese el autor")]
        [StringLength(80)]
        public string Autor { get; set; }

        [Required(ErrorMessage = "Ingrese el ISBN")]
        [StringLength(20, ErrorMessage = "El ISBN no puede superar 20 caracteres")]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Seleccione o escriba la categoría")]
        [StringLength(60)]
        [Display(Name = "Categoría")]
        public string Categoria { get; set; }

        [Required(ErrorMessage = "Ingrese la cantidad de copias")]
        [Range(0, 10000, ErrorMessage = "Las copias deben estar entre 0 y 10000")]
        [Display(Name = "Copias Iniciales en Stock")]
        [Column("CantidadDisponible")]
        public int Stock { get; set; }
    }

    public class LibroCatalogoItemModel
    {
        public LibroModel Libro { get; set; }
        public int VecesPrestado { get; set; }
    }

    public class CatalogoLibrosModel
    {
        public List<LibroCatalogoItemModel> Libros { get; set; }
        public List<string> Autores { get; set; }
        public List<string> Categorias { get; set; }
        public string Buscar { get; set; }
        public string Autor { get; set; }
        public string Categoria { get; set; }
        public string Orden { get; set; }
    }
}

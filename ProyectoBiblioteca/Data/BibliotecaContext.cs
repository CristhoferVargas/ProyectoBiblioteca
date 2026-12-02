using System.Data.Entity;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Data
{
    // Contexto de Entity Framework para la base de datos de la biblioteca.
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext() : base("name=BibliotecaContext")
        {
        }

        public DbSet<LibroModel> Libros { get; set; }
        public DbSet<UsuarioModel> Usuarios { get; set; }
    }

}

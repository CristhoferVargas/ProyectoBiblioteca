using System.Data.Entity;
using ProyectoBiblioteca.Models;

namespace ProyectoBiblioteca.Data
{
    // Código elaborado con apoyo de IA generativa (ChatGPT/OpenAI) y adaptado
    // a las entidades y a la cadena LocalDB de este proyecto.
    // Contexto de Entity Framework para la base de datos de la biblioteca.
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext() : base("name=BibliotecaContext")
        {
        }

        public DbSet<LibroModel> Libros { get; set; }
        public DbSet<UsuarioModel> Usuarios { get; set; }
    }

    // Crea las tablas al iniciar la aplicación y agrega datos de ejemplo
    // únicamente cuando la base de datos todavía no contiene registros.
    public class BibliotecaInitializer : CreateDatabaseIfNotExists<BibliotecaContext>
    {
        protected override void Seed(BibliotecaContext context)
        {
            context.Libros.Add(new LibroModel { Titulo = "El Principito", Autor = "Antoine de Saint-Exupéry", Stock = 5 });
            context.Libros.Add(new LibroModel { Titulo = "Cuentos Mágicos", Autor = "Sanrio Team", Stock = 3 });

            context.Usuarios.Add(new UsuarioModel
            {
                Cedula = "101110111",
                Nombre = "María Gómez",
                Correo = "maria@mail.com",
                TipoUsuario = "Estudiante",
                Estado = "Nuevo Usuario"
            });
            context.Usuarios.Add(new UsuarioModel
            {
                Cedula = "202220222",
                Nombre = "Carlos Pérez",
                Correo = "carlos@mail.com",
                TipoUsuario = "Profesor",
                Estado = "Regular"
            });

            base.Seed(context);
        }
    }
}

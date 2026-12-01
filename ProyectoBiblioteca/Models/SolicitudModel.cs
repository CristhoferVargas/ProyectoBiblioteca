using System;
using System.ComponentModel.DataAnnotations;

namespace ProyectoBiblioteca.Models
{
    // Esta entidad se guarda en una tabla auxiliar mediante ADO.NET para no
    // alterar el modelo de Entity Framework existente en una base ya creada.
    public class SolicitudModel
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; }

        [Required]
        public string Autor { get; set; }

        public string ISBN { get; set; }
        public string Categoria { get; set; }

        public int StockSolicitado { get; set; }
        public string Solicitante { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }
    }
}

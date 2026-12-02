using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProyectoBiblioteca.Models
{
    public class RegistrarPrestamoModel
    {
        [Range(1, 30, ErrorMessage = "Seleccione un plazo válido")]
        [Display(Name = "Plazo de devolución")]
        public int DuracionDias { get; set; }

        public List<ItemCarritoPrestamoModel> Libros { get; set; }
        public List<LibroDisponiblePrestamoModel> LibrosDisponibles { get; set; }
    }

    public class LibroDisponiblePrestamoModel
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Stock { get; set; }
    }

    public class ItemCarritoPrestamoModel
    {
        public int LibroId { get; set; }
        public int Cantidad { get; set; }
    }

    // Modelo de consulta para la pantalla administrativa de préstamos actuales.
    public class PrestamoActualModel
    {
        public int Id { get; set; }
        public int LibroId { get; set; }
        public string TituloLibro { get; set; }
        public string Autor { get; set; }
        public string Usuario { get; set; }
        public int Cantidad { get; set; }
        public DateTime FechaHoraPrestamo { get; set; }
        public DateTime FechaHoraDevolucionEsperada { get; set; }
        public DateTime? FechaHoraDevolucion { get; set; }
        public string Estado { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace GestionPeliculas.Models
{
    public class Pelicula
    {
        [Key]
        public int pelicula_id { get; set; }

        [Required]
        public string titulo { get; set; }

        public string genero { get; set; }

        public int año { get; set; }

        public string director { get; set; }

        public List<Actor> Actores { get; set; } = new List<Actor>();
    }
}
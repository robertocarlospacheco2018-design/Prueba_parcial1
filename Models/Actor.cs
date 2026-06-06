using System.ComponentModel.DataAnnotations;

namespace GestionPeliculas.Models
{
    public class Actor
    {
        [Key]
        public int actor_id { get; set; }

        [Required]
        public string nombre { get; set; }

        [Required]
        public string apellido { get; set; }

        public DateTime fecha_nacimiento { get; set; }

        public string nacionalidad { get; set; }

        public List<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
    }
}
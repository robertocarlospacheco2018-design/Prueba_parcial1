using Microsoft.EntityFrameworkCore;

namespace GestionPeliculas.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Aquí definimos las tablas de la base de datos
        public DbSet<Models.Pelicula> Peliculas { get; set; }
        public DbSet<Models.Actor> Actores { get; set; }
    }
}
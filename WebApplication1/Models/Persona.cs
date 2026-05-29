using System.Data.Entity;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Persona : DbContext
    {
        public Persona() : base("DefaultConnection")
        {

        }

        public DbSet<Persona> Personas { get; set; }
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Range(0, 120)]
        public int Edad { get; set; }

        [Required]
        public string Sexo { get; set; }

        [Required]
        [StringLength(18)]
        public string CURP { get; set; }
    }
}

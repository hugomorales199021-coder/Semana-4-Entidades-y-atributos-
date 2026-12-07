using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestion.Models
{
    public class Rol
    {
        [Key]
        public int RolId { get; set; } // Atributo 1

        [Required(ErrorMessage = "El nombre del rol es obligatorio")]
        [StringLength(50)]
        public string Nombre { get; set; } // Atributo 2

        [StringLength(150)]
        public string Descripcion { get; set; } // Atributo 3

        [Range(1, 5)]
        public int NivelAcceso { get; set; } // Atributo 4

        public bool Activo { get; set; } // Atributo 5

        // Propiedad de navegación (Relación 1 a muchos con Usuario)
        public virtual ICollection<Usuario>? Usuarios { get; set; }
    }
}

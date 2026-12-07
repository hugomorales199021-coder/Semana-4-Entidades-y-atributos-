using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestion.Models
{
    public class Usuario
    {
        [Key]
        public int UsuarioId { get; set; } // Atributo 1

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string NombreCompleto { get; set; } // Atributo 2

        [Required]
        [EmailAddress]
        public string Correo { get; set; } // Atributo 3

        [Required]
        [DataType(DataType.Password)]
        public string Clave { get; set; } // Atributo 4

        [Display(Name = "Rol Asignado")]
        public int RolId { get; set; } // Atributo 5 (Llave Foránea)

        // Propiedades de navegación
        [ForeignKey("RolId")]
        public virtual Rol? Rol { get; set; }
        public virtual ICollection<Proyecto>? Proyectos { get; set; }
    }
}

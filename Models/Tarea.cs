using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestion.Models
{
    public class Tarea
    {
        [Key]
        public int TareaId { get; set; } // Atributo 1

        [Required]
        [StringLength(100)]
        public string NombreTarea { get; set; } // Atributo 2

        [StringLength(20)]
        public string Prioridad { get; set; } // Atributo 3 (Alta, Media, Baja)

        public bool Completada { get; set; } // Atributo 4

        [Display(Name = "Proyecto")]
        public int ProyectoId { get; set; } // Atributo 5 (Llave Foránea)

        // Propiedades de navegación
        [ForeignKey("ProyectoId")]
        public virtual Proyecto? Proyecto { get; set; }
        public virtual ICollection<Comentario>? Comentarios { get; set; }
    }
}

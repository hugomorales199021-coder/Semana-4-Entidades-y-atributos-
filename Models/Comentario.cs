using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestion.Models
{
    public class Comentario
    {
        [Key]
        public int ComentarioId { get; set; } // Atributo 1

        [Required]
        [StringLength(250)]
        public string Contenido { get; set; } // Atributo 2

        [DataType(DataType.DateTime)]
        public DateTime FechaPublicacion { get; set; } // Atributo 3

        [StringLength(80)]
        public string AutorNombre { get; set; } // Atributo 4

        [Display(Name = "Tarea Asociada")]
        public int TareaId { get; set; } // Atributo 5 (Llave Foránea)

        // Propiedad de navegación
        [ForeignKey("TareaId")]
        public virtual Tarea? Tarea { get; set; }
    }
}

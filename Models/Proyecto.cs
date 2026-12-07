using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaGestion.Models
{
    public class Proyecto
    {
        [Key]
        public int ProyectoId { get; set; } // Atributo 1

        [Required]
        [StringLength(100)]
        public string Titulo { get; set; } // Atributo 2

        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; } // Atributo 3

        [Column(TypeName = "decimal(18,2)")]
        public decimal Presupuesto { get; set; } // Atributo 4

        [Display(Name = "Líder de Proyecto")]
        public int UsuarioId { get; set; } // Atributo 5 (Llave Foránea)

        // Propiedades de navegación
        [ForeignKey("UsuarioId")]
        public virtual Usuario? Usuario { get; set; }
        public virtual ICollection<Tarea>? Tareas { get; set; }
    }
}

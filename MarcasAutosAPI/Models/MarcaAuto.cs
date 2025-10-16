using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MarcasAutosAPI.Models
{
    /// <summary>
    /// Representa una marca de automóvil en el sistema
    /// </summary>
    [Table("MarcasAutos")]
    public class MarcaAuto
    {
        /// <summary>
        /// Identificador único de la marca
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// Nombre de la marca de automóvil
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// País de origen de la marca
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string PaisOrigen { get; set; } = string.Empty;

        /// <summary>
        /// Año de fundación de la marca
        /// </summary>
        [Required]
        public int AnioFundacion { get; set; }

        /// <summary>
        /// Indica si la marca está activa en el mercado
        /// </summary>
        public bool Activa { get; set; } = true;

        /// <summary>
        /// Fecha de creación del registro
        /// </summary>
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionInscriptions.Models
{
    [Table("annees_scolaires")]
    public class AnneeScolaire
    {
        [Key]
        [Column("code")]
        [MaxLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [Column("libelle")]
        [MaxLength(100)]
        public string Libelle { get; set; } = string.Empty;

        public virtual ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}

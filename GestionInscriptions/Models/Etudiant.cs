using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionInscriptions.Models
{
    [Table("etudiants")]
    public class Etudiant
    {
        [Key]
        [Column("matricule")]
        [MaxLength(20)]
        public string Matricule { get; set; } = string.Empty;

        [Required]
        [Column("nom")]
        [MaxLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [Column("prenom")]
        [MaxLength(100)]
        public string Prenom { get; set; } = string.Empty;

        public virtual ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}

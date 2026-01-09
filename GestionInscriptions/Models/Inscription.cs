using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionInscriptions.Models
{
    [Table("inscriptions")]
    public class Inscription
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("matricule_etudiant")]
        [MaxLength(20)]
        public string MatriculeEtudiant { get; set; } = string.Empty;

        [Required]
        [Column("code_classe")]
        [MaxLength(20)]
        public string CodeClasse { get; set; } = string.Empty;

        [Required]
        [Column("code_annee_scolaire")]
        [MaxLength(20)]
        public string CodeAnneeScolaire { get; set; } = string.Empty;

        [Required]
        [Column("date_inscription")]
        public DateTime DateInscription { get; set; }

        [Required]
        [Column("montant", TypeName = "decimal(10,2)")]
        public decimal Montant { get; set; }

        [ForeignKey("MatriculeEtudiant")]
        public virtual Etudiant? Etudiant { get; set; }

        [ForeignKey("CodeClasse")]
        public virtual Classe? Classe { get; set; }

        [ForeignKey("CodeAnneeScolaire")]
        public virtual AnneeScolaire? AnneeScolaire { get; set; }
    }
}

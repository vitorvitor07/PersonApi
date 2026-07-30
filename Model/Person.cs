using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// O schema abaixo foi criado pelo banco utilizando cl
namespace PersonApi.Model
{

    public class Person
    {
        [Key] // indica que é chave primária
        [Column("id")] // nome da coluna
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // auto incremental
        public int Id { get; set; }

        [Required] // indica que não pode ser nulo
        [Column("first_name", TypeName = "varchar(80)")]
        [MaxLength(80)] // indica a quantidade máxima de caracteres
        public string FirstName { get; set; }

        [Required]
        [Column("last_name", TypeName = "varchar(80)")]
        [MaxLength(80)]
        public string LastName { get; set; }

        [Required]
        [Column("address", TypeName = "varchar(100)")]
        [MaxLength(100)]
        public string Address { get; set; }

        [Required]
        [Column("gender", TypeName = "varchar(6)")]
        [MaxLength(6)]
        public string Gender { get; set; }
    }
}

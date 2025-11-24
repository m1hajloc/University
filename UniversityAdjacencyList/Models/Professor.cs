using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UniversityAdjacencyList.Models
{
    [Table("Professor")]
    public class Professor
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("FirstName")]
        public string FirstName { get; set; }

        [Column("LastName")]
        public string LastName { get; set; }

        [ForeignKey(nameof(ParentUniversityEntity))]
        [Column("ParentEntityId")]
        public int ParentUniversityEntityId { get; set; }

        [JsonIgnore]
        public virtual UniversityEntity ParentUniversityEntity { get; set; }
    }
}

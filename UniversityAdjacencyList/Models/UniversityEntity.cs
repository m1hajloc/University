using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UniversityAdjacencyList.Models
{
    [Table("UniversityEntity")]
    public class UniversityEntity
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        [ForeignKey(nameof(Manager))]
        [Column("ManagerId")]
        public int? ManagerId { get; set; }

        [JsonIgnore]
        public virtual Professor? Manager { get; set; }

        [Column("ParentId")]
        public int? ParentEntityId { get; set; }

        [ForeignKey(nameof(ParentEntityId))]
        [JsonIgnore]
        public virtual UniversityEntity? ParentEntity { get; set; }

        public virtual ICollection<UniversityEntity> Children { get; set; } =
            new List<UniversityEntity>();

        [JsonIgnore]
        public virtual ICollection<Professor> Professors { get; set; } = new List<Professor>();
    }
}

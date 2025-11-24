using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UniversityPathTables.Models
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

        [Column("FullPath")]
        public string FullPath { get; set; }

        [JsonIgnore]
        public virtual ICollection<Professor> Professors { get; set; } = new List<Professor>();
    }
}

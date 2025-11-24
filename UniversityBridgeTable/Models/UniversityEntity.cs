using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UniversityBridgeTable.Models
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

        [JsonIgnore]
        public virtual ICollection<Professor> Professors { get; set; } = new List<Professor>();

        [JsonIgnore]
        public virtual ICollection<UniversityEntityBridge> AncestorsBridge { get; set; } =
            new List<UniversityEntityBridge>();

        [JsonIgnore]
        public virtual ICollection<UniversityEntityBridge> DescendentsBridge { get; set; } =
            new List<UniversityEntityBridge>();
    }
}

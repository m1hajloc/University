using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace UniversityBridgeTable.Models
{
    [Table("UniversityEntityBridge")]
    public class UniversityEntityBridge
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("numLevels")]
        public int NumLevels { get; set; }

        [ForeignKey(nameof(Ancestor))]
        [Column("ancestor")]
        public int AncestorId { get; set; }

        [JsonIgnore]
        public virtual UniversityEntity Ancestor { get; set; }

        [ForeignKey(nameof(Descendent))]
        [Column("descendent")]
        public int DescendentId { get; set; }

        [JsonIgnore]
        public virtual UniversityEntity Descendent { get; set; }
    }
}

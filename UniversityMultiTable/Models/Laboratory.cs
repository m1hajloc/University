using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UniversityMultiTable.Models
{
    [Table("Laboratory")]
    public class Laboratory
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }

        [Column("Name")]
        public string Name { get; set; }

        [Column("ManagerId")]
        public int? ManagerId { get; set; }

        [JsonIgnore]
        public virtual Professor? Manager { get; set; }

        [ForeignKey(nameof(Department))]
        [Column("ParentId")]
        public int DepartmentId { get; set; }

        [JsonIgnore]
        public virtual Department Department { get; set; }
    }
}

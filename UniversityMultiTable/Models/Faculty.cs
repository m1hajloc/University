using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UniversityMultiTable.Models
{
    [Table("Faculty")]
    public class Faculty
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

        [ForeignKey(nameof(University))]
        [Column("ParentId")]
        public int UniversityId { get; set; }

        [JsonIgnore]
        public virtual University University { get; set; }

        public virtual ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UniversityMultiTable.Models
{
    [Table("Department")]
    public class Department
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

        [ForeignKey(nameof(Faculty))]
        [Column("ParentId")]
        public int FacultyId { get; set; }

        [JsonIgnore]
        public virtual Faculty Faculty { get; set; }

        public virtual ICollection<Laboratory> Laboratories { get; set; } = new List<Laboratory>();
    }
}

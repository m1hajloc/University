using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace UniversityMultiTable.Models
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

        [ForeignKey(nameof(University))]
        [Column("UniversityId")]
        public int UniversityId { get; set; }

        [JsonIgnore]
        public virtual University University { get; set; }

        [ForeignKey(nameof(Faculty))]
        [Column("FacultyId")]
        public int FacultyId { get; set; }

        [JsonIgnore]
        public virtual Faculty Faculty { get; set; }

        [ForeignKey(nameof(Department))]
        [Column("DepartmentId")]
        public int DepartmentId { get; set; }

        [JsonIgnore]
        public virtual Department Department { get; set; }

        [ForeignKey(nameof(Laboratory))]
        [Column("LaboratoryId")]
        public int LaboratoryId { get; set; }

        [JsonIgnore]
        public virtual Laboratory Laboratory { get; set; }
    }
}

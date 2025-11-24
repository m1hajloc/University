namespace UniversityMultiTable.Models
{
    public class CreateDTO
    {
        public string Name { get; set; }
        public int ParentId { get; set; }
    }

    public class UpdateDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ManagerId { get; set; }
    }

    public class ProfessorCreateDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int UniversityId { get; set; }
        public int FacultyId { get; set; }
        public int DepartmentId { get; set; }
        public int LaboratoryId { get; set; }
    }

    public class ProfessorUpdateDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int UniversityId { get; set; }
        public int FacultyId { get; set; }
        public int DepartmentId { get; set; }
        public int LaboratoryId { get; set; }
    }
}

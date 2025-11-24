namespace UniversityAdjacencyList.Models
{
    public class CreateUniversityEntityDTO
    {
        public string Name { get; set; }
        public int? ParentEntityId { get; set; }
    }

    public class UpdateUniversityEntityDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int? ManagerId { get; set; }
    }

    public class ProfessorCreateDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int ParentUniversityEntityId { get; set; }
    }

    public class ProfessorUpdateDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int ParentUniversityEntityId { get; set; }
    }
}

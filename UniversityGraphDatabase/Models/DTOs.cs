namespace UniversityGraphDatabase.Models
{
    public class CreateUniversityEntityDTO
    {
        public string Name { get; set; }
        public long? ParentEntityId { get; set; }
    }

    public class UpdateUniversityEntityDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public long? ManagerId { get; set; }
    }

    public class ProfessorCreateDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long ParentUniversityEntityId { get; set; }
    }

    public class ProfessorUpdateDTO
    {
        public long Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long ParentUniversityEntityId { get; set; }
    }
}

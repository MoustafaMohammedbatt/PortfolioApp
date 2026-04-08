namespace Portfolio.Core
{
    public class Skill : BaseEntity
    {
        public string Name { get; set; } = string.Empty; 
        public int Level { get; set; } 
        public string Category { get; set; } = string.Empty; 
    }
}

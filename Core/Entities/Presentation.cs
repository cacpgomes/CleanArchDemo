namespace CleanArchDemo.Core.Entities
{
    public record Presentation
    {
        public int Id { get; init; }
        public required string Name { get; init; } 
        public DateTime StartDateTime { get; init; }
        private Presentation() { } // Private parameterless constructor for EF Core
        public Presentation(int id, string name, DateTime startDateTime)
        {
            if(string.IsNullOrEmpty(name))
                throw new ArgumentException($"{nameof(Presentation)} {nameof(name)} cannot be null or empty.");
            Id = id;
            Name = name;
            StartDateTime = startDateTime;
            
        }
    }
}

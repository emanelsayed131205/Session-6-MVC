namespace MVCdemo1.Entities
{
    public class BaseEntity //helper class
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

    }
}

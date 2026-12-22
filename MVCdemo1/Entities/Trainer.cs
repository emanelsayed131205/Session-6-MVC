namespace MVCdemo1.Entities
{
    public class Trainer:GymUser
    {
        public Speciality Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}

namespace MVCdemo1.Entities
{
    public class Member:GymUser
    {
        public string? Photo { get; set; } //modification in future
        public ICollection<Membership> MemberSubscription { get; set; } = default!; //connection m:n
    }
}

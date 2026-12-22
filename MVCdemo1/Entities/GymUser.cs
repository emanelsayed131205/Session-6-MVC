using System.ComponentModel.DataAnnotations.Schema;

namespace MVCdemo1.Entities
{
    public class GymUser:BaseEntity //helper class
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; }
        public DateOnly DOB { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; } = default!;




    }
}

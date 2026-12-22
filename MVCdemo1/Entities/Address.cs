using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCdemo1.Entities
{
    
    public class Address
    {
        public string Street { get; set; } = default!;
        public string Country { get; set; }=default!;
        public string BuildingNumber { get; set; }


    }
}

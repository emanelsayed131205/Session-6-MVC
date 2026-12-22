using System.ComponentModel.DataAnnotations;

namespace MVCdemo1.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        public string Name { get; set; }
        [Required (ErrorMessage ="Desription is required")] //client side validation 
        public string Description { get; set; }
        [Display(Name ="Price (EGP)")]
        public decimal Price { get; set; }
        [Range (1,365, ErrorMessage ="Duration Must be between 1 and 365 days")]
        public int DurationDays { get; set; }

    }
}

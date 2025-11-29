namespace PetAdopt.Models
{
    public class AdoptionApplication
    {
        required
        public int AdoptionApplicationId { get; set; }
        required
        public string FullName { get; set; }
        required
        public string PhoneNumber { get; set; }
        required
        public string Email { get; set; }
        required
        public string FullAddress { get; set; }
        required
        public string ReasonToAdopt { get; set; }
        required
        public string HouseholdInfo { get; set; }
        public bool AgreeToTerms { get; set; }

    }
}

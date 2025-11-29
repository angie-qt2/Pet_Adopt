namespace PetAdopt.Models
{
    public class Contact
    {
        required
        public int ContactId { get; set; }
        required
        public string FullName { get; set; }
        required
        public string Email { get; set; }
        required
        public string PhoneNumber { get; set; }
        required
        public string Message { get; set; }

    }
}

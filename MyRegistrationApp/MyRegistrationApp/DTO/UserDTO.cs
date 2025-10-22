namespace MyRegistrationApp.DTO
{
    public class UserDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string userName {  get; set; }   
        public string password { get; set; }
        public string email { get; set; }

        public DateOnly dob {  get; set; }
    }
}

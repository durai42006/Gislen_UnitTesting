namespace NewsletterApp.DTO
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public bool IsOptedIn { get; set; }
        public bool PriorityOnly { get; set; }

        public bool WeekendOptIn { get; set; }
    }
}

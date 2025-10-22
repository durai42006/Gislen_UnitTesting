namespace NewsletterApp.DTO
{
    public class NewsletterDTO
    {
        public int Id { get; set; }
        
        public string Title { get; set; }

        public bool IsPriority { get; set; }

        public bool IsWeekendEligible { get; set; }

        public bool IsActive { get; set; }
    }
}

namespace NewsletterApp.DTO
{
    public class UserNewsletterScheduleDTO
    {
        public int UserId { get; set; }
        public int NewsletterId {  get; set; }
        public DateOnly SendDate {  get; set; }
    }
}

using NewsletterApp.DTO;

namespace NewsletterApp.Services
{
    public interface INewsLetterService
    {
        Task<List<NewsletterDTO>> GetNewslettersForUserToday(UserDTO user, DateOnly inputDate);
    }
}

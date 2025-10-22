using NewsletterApp.DTO;

namespace NewsletterApp.Repositories
{
    public interface IGlobalRespository
    {
        Task<List<NewsletterDTO>> GetAllNewsLetters();

        Task<List<UserNewsletterScheduleDTO>> GetAllSchedules();

        Task<List<HolidayDTO>> GetAllHolidays();
    }
}

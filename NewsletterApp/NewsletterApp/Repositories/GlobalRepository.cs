using NewsletterApp.DTO;

namespace NewsletterApp.Repositories
{
    public class GlobalRepository : IGlobalRespository
    {
        public async Task<List<NewsletterDTO>> GetAllNewsLetters()
        {
            return new List<NewsletterDTO>();
        }

        public async Task<List<UserNewsletterScheduleDTO>> GetAllSchedules()
        {
            return new List<UserNewsletterScheduleDTO>();
        }

        public async Task<List<HolidayDTO>> GetAllHolidays()
        {
            return new List<HolidayDTO>();
        }
    }
}

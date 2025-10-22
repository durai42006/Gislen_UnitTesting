using NewsletterApp.DTO;
using NewsletterApp.Repositories;

namespace NewsletterApp.Services
{
    public class NewsLetterService : INewsLetterService
    {
        private readonly IGlobalRespository _globalRespository;

        public NewsLetterService(IGlobalRespository globalRespository) 
        {
            _globalRespository = globalRespository;
        }  

        public async Task<List<NewsletterDTO>> GetNewslettersForUserToday(UserDTO user, DateOnly inputDate)
        {

            List<NewsletterDTO> allNewsLetters = await _globalRespository.GetAllNewsLetters();

            List<UserNewsletterScheduleDTO> allSchedules = await _globalRespository.GetAllSchedules();

            List<HolidayDTO> allHolidays = await _globalRespository.GetAllHolidays();

            List<NewsletterDTO> response = new List<NewsletterDTO>();
            List<NewsletterDTO> filtered = new List<NewsletterDTO>();

            List<int> matchedNewsLetters = allSchedules.Where(x => x.UserId == user.UserId && x.SendDate == inputDate).Select(x => x.NewsletterId).ToList<int>();

            HolidayDTO holiday = allHolidays.Find(x => x.Holiday == inputDate);

            foreach (var item in allNewsLetters)
            {
                foreach (var letterid in matchedNewsLetters)
                {
                    if (item.Id == letterid)
                    {
                        filtered.Add(item);
                    }
                }
            }

            // if user input is holiday
            if (holiday != null) 
            {
                return response;
            }

            // if user isOptedIn is in false
            else if (user.IsOptedIn == false)
            {
                return response;
            }

            // If no shedule
            else if (matchedNewsLetters == null)
            {
                return response;
            }

           
            else
            {
                if (user.PriorityOnly == true)
                {
                    if (user.WeekendOptIn == true)
                    {

                        response = filtered.Where(x => x.IsWeekendEligible && x.IsPriority).Select(x => x).ToList<NewsletterDTO>();

                        return response;

                    }
                    else
                    {
                        if (user.WeekendOptIn == false && (inputDate.DayOfWeek == DayOfWeek.Sunday || inputDate.DayOfWeek == DayOfWeek.Saturday))
                        {
                            return response;
                        }

                        response = filtered.Where(x => !x.IsWeekendEligible && x.IsPriority).Select(x => x).ToList<NewsletterDTO>();

                        return response;
                    }
                }
                else
                {
                    if (user.WeekendOptIn == true)
                    {

                        response = filtered.Where(x => x.IsWeekendEligible && !x.IsPriority).Select(x => x).ToList<NewsletterDTO>();

                        return response;

                    }
                    else
                    {
                        if (user.WeekendOptIn == false && (inputDate.DayOfWeek == DayOfWeek.Sunday || inputDate.DayOfWeek == DayOfWeek.Saturday))
                        {
                            return response;
                        }

                        response = filtered.Where(x => !x.IsWeekendEligible && !x.IsPriority).Select(x => x).ToList<NewsletterDTO>();

                        return response;
                    }
                }

            }

                
        }
    }
}

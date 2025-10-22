using Bogus;
using FluentAssertions;
using Moq;
using NewsletterApp.DTO;
using NewsletterApp.Repositories;
using NewsletterApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewsletterApp.Tests
{
    public class NewsletterTest
    {
        private readonly Mock<IGlobalRespository> _mockRepo;
        private readonly Faker<HolidayDTO> _holidayFaker;
        private readonly Faker<NewsletterDTO> _newsletterFaker;
        private readonly Faker<UserDTO> _userFaker;
        private readonly Faker<UserNewsletterScheduleDTO> _scheduleFaker;

        private readonly INewsLetterService _newsLetterService;
        public NewsletterTest()
        {
            _mockRepo = new Mock<IGlobalRespository>();

            //_holidayFaker = new Faker<HolidayDTO>()
            //    .RuleFor(x=>x.Holiday, f=> f.Date);

            _userFaker = new Faker<UserDTO>()
                .RuleFor(x => x.UserId, f => f.IndexFaker++)
                .RuleFor(x => x.Email, f => f.Internet.Email())
                .RuleFor(x => x.IsOptedIn, f => f.Random.Bool())
                .RuleFor(x => x.PriorityOnly, f => f.Random.Bool())
                .RuleFor(x => x.WeekendOptIn, f => f.Random.Bool());

            //_newsletterFaker = new Faker<NewsletterDTO>()
            //    .RuleFor(x=>x.Id,f=>f.IndexFaker++)
            //    .RuleFor(x=>x.,f=>f.)
            //    .RuleFor(x=>x,f=>f)
            //    .RuleFor(x=>x,f=>f)
            //    .RuleFor(x=>x,f=>f)

            //_scheduleFaker = new Faker<UserNewsletterScheduleDTO>();

            _newsLetterService = new NewsLetterService(_mockRepo.Object);
        }


        // When user input is as holiday
        [Fact]
        public async Task GetNewslettersForUserToday_WhenHoliday_ExpectEmptyList()
        {
            // Arrange
            List<HolidayDTO> holidays = new List<HolidayDTO>
            {
                new HolidayDTO { Holiday = DateOnly.FromDateTime(new DateTime(2025,08,20)) },
                new HolidayDTO { Holiday = DateOnly.FromDateTime(new DateTime(2025,10,02)) }
            };
            var user = _userFaker.Generate();
            var inputDate = DateOnly.FromDateTime(new DateTime(2025, 08, 20));

            _mockRepo.Setup(x => x.GetAllHolidays()).ReturnsAsync(holidays);
            _mockRepo.Setup(x => x.GetAllNewsLetters()).ReturnsAsync(new List<NewsletterDTO>() { });
            _mockRepo.Setup(x => x.GetAllSchedules()).ReturnsAsync(new List<UserNewsletterScheduleDTO>() { });

            //Act
            List<NewsletterDTO> result = await _newsLetterService.GetNewslettersForUserToday(user,inputDate);

            //Assert
            result.Should().HaveCount(0);

            
        }


        // When user has isopt = falser
        [Fact]
        public async Task GetNewslettersForUserToday_WhenIsOptFalse_ExpectEmptyList()
        {
            // Arrange
            List<HolidayDTO> holidays = new List<HolidayDTO>
            {
                new HolidayDTO { Holiday = DateOnly.FromDateTime(new DateTime(2025,08,20)) },
                new HolidayDTO { Holiday = DateOnly.FromDateTime(new DateTime(2025,10,02)) }
            };


            UserDTO user = new UserDTO()
            {
                UserId = 1,
                Email = "durai@gmail.com",
                IsOptedIn = false,
                PriorityOnly = true,
                WeekendOptIn = false,
            };

            var inputDate = DateOnly.FromDateTime(new DateTime(2025, 08, 10));

            _mockRepo.Setup(x => x.GetAllHolidays()).ReturnsAsync(holidays);
            _mockRepo.Setup(x => x.GetAllNewsLetters()).ReturnsAsync(new List<NewsletterDTO>() { });
            _mockRepo.Setup(x => x.GetAllSchedules()).ReturnsAsync(new List<UserNewsletterScheduleDTO>() { });

            //Act
            List<NewsletterDTO> result = await _newsLetterService.GetNewslettersForUserToday(user, inputDate);

            //Assert
            result.Should().HaveCount(0);
        }

       
    }
}

using Xunit;
using coif.Service;
using coif.Dtos;
using coif.Entities;
using AutoMapper;
using System.Threading.Tasks;
using System.Linq;

namespace coif.Tests.UnitTests
{
    public class ServiceCoiffeursTests
    {
        private readonly ServiceCoiffeurs _service;

        public ServiceCoiffeursTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<CoiffeurProfile>());
            var mapper = config.CreateMapper();
            _service = new ServiceCoiffeurs(mapper);
        }

        [Fact]
        public async Task GetAllCoiffeurs_ShouldReturnList()
        {
            var result = await _service.GetAllCoiffeursAsync();
            Assert.NotNull(result);
            Assert.True(result.Count > 0);
        }

        [Fact]
        public async Task GetCoiffeurById_ShouldReturnValidCoiffeur()
        {
            var result = await _service.GetCoiffeurByIdAsync(1);
            Assert.Equal("Alice", result.Name);
        }

        [Fact]
        public async Task CreateCoiffeur_ShouldAddCoiffeur()
        {
            var dto = new CreateCoiffeurDto { Name = "Eve", Specialty = "Brushing", ContactNumber = "000-000" };
            var created = await _service.CreateCoiffeurAsync(dto);
            Assert.Equal("Eve", created.Name);
        }
    }
}

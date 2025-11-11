using Xunit;
using Microsoft.AspNetCore.Mvc;
using coif.Controller;
using coif.Service;
using coif.Dtos;
using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace coif.Tests.IntegrationTests
{
    public class CoiffeursControllerTests
    {
        private readonly CoiffeursController _controller;

        public CoiffeursControllerTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<CoiffeurProfile>());
            var mapper = config.CreateMapper();
            var service = new ServiceCoiffeurs(mapper);
            _controller = new CoiffeursController(service);
        }

        [Fact]
public async Task GetAllCoiffeurs_ReturnsOk()
{
    // Act
    var result = await _controller.GetAllCoiffeurs();

    // Assert
    var ok = Assert.IsType<OkObjectResult>(result.Result);
    var coiffeurs = Assert.IsAssignableFrom<List<CoiffeurDto>>(ok.Value);
    Assert.True(coiffeurs.Count > 0);
}

[Fact]
public async Task GetCoiffeurById_ReturnsOk_WhenExists()
{
    // Act
    var result = await _controller.GetCoiffeurById(1);

    // Assert
    var ok = Assert.IsType<OkObjectResult>(result.Result);
    var coiffeur = Assert.IsType<CoiffeurDto>(ok.Value);
    Assert.Equal("Alice", coiffeur.Name);
}

    }
}

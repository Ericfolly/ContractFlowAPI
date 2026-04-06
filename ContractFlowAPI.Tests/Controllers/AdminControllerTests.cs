using ContractFlowAPI.Controllers;
using ContractFlowAPI.FrontServices.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ContractFlowAPI.Tests.Controllers
{
    public class AdminControllerTests
    {
        private readonly Mock<IBatchService> _batchServiceMock;
        private readonly Mock<ILogger<AdminController>> _loggerMock;
        private readonly AdminController _controller;

        public AdminControllerTests()
        {
            _batchServiceMock = new Mock<IBatchService>();
            _loggerMock = new Mock<ILogger<AdminController>>();
            _controller = new AdminController(_batchServiceMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task ExecuterBatchEcheances_ExecuteBatch()
        {
            // Act
            var result = await _controller.ExecuterBatchEcheances();

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            _batchServiceMock.Verify(x => x.TraiterEcheancesAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuterBatchRelances_ExecuteBatch()
        {
            // Act
            var result = await _controller.ExecuterBatchRelances();

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            _batchServiceMock.Verify(x => x.EnvoyerRelancesAsync(), Times.Once);
        }

        [Fact]
        public void Health_RetourneStatusHealthy()
        {
            // Act
            var result = _controller.Health();

            // Assert
            var okResult = result as OkObjectResult;
            okResult.Should().NotBeNull();
            okResult!.StatusCode.Should().Be(StatusCodes.Status200OK);

            var response = okResult.Value as dynamic;
            response!.status.Should().Be("healthy");
            response.version.Should().Be("1.0.0");
        }
    }
}

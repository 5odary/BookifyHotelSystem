using Bookify.PL.Controllers;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace Bookify.Tests.Controllers
{
    public class HomeControllerTests
    {
        [Fact]
        public void Index_ReturnsViewResult()
        {
            // Arrange
            var logger = new Microsoft.Extensions.Logging.LoggerFactory().CreateLogger<HomeController>();
            var controller = new HomeController(logger);

            // Act
            var result = controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.NotNull(viewResult);
        }

        [Fact]
        public void About_ReturnsViewResult()
        {
            // Arrange
            var logger = new Microsoft.Extensions.Logging.LoggerFactory().CreateLogger<HomeController>();
            var controller = new HomeController(logger);

            // Act
            var result = controller.About();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.NotNull(viewResult);
        }
    }
}


using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using ShopKartCapstoneMVC.Controllers;
using ShopKartCapstoneMVC.Areas.Identity.Data;
using ShopKartCapstoneMVC.Models;
using ShopKartCapstoneMVC.Models.ViewModels;
using System.Security.Claims;
using System;
using Newtonsoft.Json;
using System.Net;
using Moq.Protected;
using Microsoft.Extensions.Logging;

namespace TestProject1
{
    public class UnitTest1
    {

        //Unit test for Daily Needs Category Consumption
        [Fact]
        public async Task DailyNeeds_ReturnsViewWithSortedProducts()
        {
            // Arrange
            var controller = new ProductCategoriesController(MockHttpClientFactory()); 
            var sortOrder = "PriceAsc";

            // Act
            var result = await controller.DailyNeeds(sortOrder);

            // Assert
            Assert.NotNull(result); //Testing to see if result is null
            Assert.IsType<ViewResult>(result); //Testingg to see the type of result
            var viewResult = Assert.IsAssignableFrom<IEnumerable<Product>>((result as ViewResult).Model);
            Assert.True(viewResult.SequenceEqual(viewResult.OrderBy(p => p.Price))); //Checking the order of products
        }

        //Unit test for Grocery Category Consumption
        [Fact]
        public async Task Grocery_ReturnsViewWithSortedProducts()
        {
            // Arrange
            var controller = new ProductCategoriesController(MockHttpClientFactory());
            var sortOrder = "PriceDesc";

            // Act
            var result = await controller.Grocery(sortOrder);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ViewResult>(result);
            var viewResult = Assert.IsAssignableFrom<IEnumerable<Product>>((result as ViewResult).Model);
            Assert.True(viewResult.SequenceEqual(viewResult.OrderByDescending(p => p.Price)));
        }

        //Unit test for Fashion Category Consumption
        [Fact]
        public async Task Fashion_ReturnsViewWithSortedProducts()
        {
            // Arrange
            var controller = new ProductCategoriesController(MockHttpClientFactory());
            var sortOrder = "PriceAsc";

            // Act
            var result = await controller.Fashion(sortOrder);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ViewResult>(result);
            var viewResult = Assert.IsAssignableFrom<IEnumerable<Product>>((result as ViewResult).Model);
            Assert.True(viewResult.SequenceEqual(viewResult.OrderBy(p => p.Price)));
        }

        //Unit test for Sports Category Consumption
        [Fact]
        public async Task Sports_ReturnsViewWithSortedProducts()
        {
            // Arrange
            var controller = new ProductCategoriesController(MockHttpClientFactory());
            var sortOrder = "PriceDesc";

            // Act
            var result = await controller.Sports(sortOrder);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<ViewResult>(result);
            var viewResult = Assert.IsAssignableFrom<IEnumerable<Product>>((result as ViewResult).Model);
            Assert.True(viewResult.SequenceEqual(viewResult.OrderByDescending(p => p.Price)));
        }



        //Setup for Mock
        // Inside ProductCategoriesControllerTests class
        private IHttpClientFactory MockHttpClientFactory()
        {
            var mockFactory = new Mock<IHttpClientFactory>();
            var mockHttpClient = new Mock<HttpClient>();

            // Mock the response from HttpClient
            var expectedProducts = new List<Product>(); // Add expected products here
            var responseContent = new StringContent(JsonConvert.SerializeObject(expectedProducts));
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = responseContent };
            mockHttpClient.Setup(c => c.SendAsync(It.IsAny<HttpRequestMessage>(), CancellationToken.None))
                          .ReturnsAsync(response);

            mockFactory.Setup(factory => factory.CreateClient(It.IsAny<string>()))
                       .Returns(mockHttpClient.Object);

            return mockFactory.Object;
        }

        //Unit test for consumption of locations
        [Fact]
        public async Task Index_ReturnsAViewResult_WithAListOfLocations()
        {
            // Arrange
            var mockHttpClientFactory = new Mock<IHttpClientFactory>();
            var mockHttpMessageHandler = new Mock<HttpMessageHandler>();

            var expectedLocations = new List<Location>
            {
                new Location { LocationName = "Ahmedabad", Address = "25, Ashram Road", PhoneNumber = "079-55557777" },
                new Location { LocationName = "Bangalore", Address = "30, MG Road", PhoneNumber = "080-23456789" },
                new Location { LocationName = "Delhi", Address = "15, Connaught Place", PhoneNumber = "011-55556666" },
                new Location { LocationName = "Hyderabad", Address = "10, Banjara Hills", PhoneNumber = "040-11112222" },
                new Location { LocationName = "Jaipur", Address = "18, MI Road", PhoneNumber = "0141-88889999" },
                new Location { LocationName = "Kolkata", Address = "8, Park Street", PhoneNumber = "033-78901234" },
                new Location { LocationName = "Lucknow", Address = "7, Hazratganj", PhoneNumber = "0522-99990000" },
                new Location { LocationName = "Mumbai", Address = "20, Bandra Kurla Complex", PhoneNumber = "022-98765432" },
                new Location { LocationName = "Pune", Address = "5, Koregaon Park", PhoneNumber = "020-33334444" }
            };
            var json = JsonConvert.SerializeObject(expectedLocations);
            var content = new StringContent(json);

            mockHttpMessageHandler.Protected()
                .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = content
                });

            var httpClient = new HttpClient(mockHttpMessageHandler.Object);
            mockHttpClientFactory.Setup(_ => _.CreateClient(It.IsAny<string>())).Returns(httpClient);

            var controller = new LocationsController();

            // Inject the mock HttpClientFactory into the controller using a method or property
            controller.HttpClientFactoryForTesting = mockHttpClientFactory.Object;

            // Act
            var result = await controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result); //Checking for type of result
            var model = Assert.IsAssignableFrom<List<Location>>(viewResult.ViewData.Model); 
            Assert.Equal(expectedLocations.Count, model.Count); //Checking count of locations
            Assert.Equal(expectedLocations[0].LocationName, model[0].LocationName); //Checking Location Names
            Assert.Equal(expectedLocations[0].Address, model[0].Address); //Checking Location Addresses
            Assert.Equal(expectedLocations[0].PhoneNumber, model[0].PhoneNumber); //Checking Phonenumbers
        }

        //Unit test for Home page
        [Fact]
        public void Index_ReturnsViewResult()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<HomeController>>();
            var controller = new HomeController(loggerMock.Object);

            // Act
            var result = controller.Index();

            // Assert
            Assert.IsType<ViewResult>(result);
        }

        //Unit test for privacy page
        [Fact]
        public void Privacy_ReturnsViewResult()
        {
            // Arrange
            var loggerMock = new Mock<ILogger<HomeController>>();
            var controller = new HomeController(loggerMock.Object);

            // Act
            var result = controller.Privacy();

            // Assert
            Assert.IsType<ViewResult>(result);
        }

       
    }
}
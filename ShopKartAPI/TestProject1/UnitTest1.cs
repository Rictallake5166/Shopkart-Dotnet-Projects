using Microsoft.AspNetCore.Mvc;
using ShopKartCapstoneAPI.Controllers;
using ShopKartCapstoneAPI.Models;
using ShopKartCapstoneAPI.Repositories.Implementations;
using Moq;
using ShopKartCapstoneAPI.Repositories.Interfaces;
using System.Security.Policy;
using Microsoft.EntityFrameworkCore;
using ShopKartCapstoneAPI.DBCONTEXT;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Xunit;


namespace TestProject1
{
    public class UnitTest1
    {
        //Unit test for returning products based on Category ID
        [Fact]
        public void GetProductsbyCategoryId_ReturnsOkResultWithProducts()
        {
            // Arrange
            var categoryId = 1;
            var productRepositoryMock = new Mock<IProductRepository>();
            var expectedProducts = new List<Product>(); // Add expected products here
            productRepositoryMock.Setup(repo => repo.GetProductsByCategoryId(categoryId)).Returns(expectedProducts);
            var controller = new ProductCategoriesController(productRepositoryMock.Object);

            // Act
            var result = controller.GetProductsbyCategoryId(categoryId);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<OkObjectResult>(result.Result);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var products = Assert.IsAssignableFrom<IEnumerable<Product>>(okResult.Value);
            // Assert additional conditions based on expectedProducts
        }
            
        //Unit test for Search of products 
        [Fact]
        public void GetProductsBySearch_ReturnsNotFoundResult()
        {
            // Arrange
            var searchTerm = "term";
            var productRepositoryMock = new Mock<IProductRepository>();
            productRepositoryMock.Setup(repo => repo.GetProductsBySearch(searchTerm)).Returns((IEnumerable<Product>)null);
            var controller = new ProductCategoriesController(productRepositoryMock.Object);

            // Act
            var result = controller.GetProductsBySearch(searchTerm);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<NotFoundResult>(result.Result);
        }

        //Unit test for returning products based on Category ID, when Category ID doesn't match
        [Fact]
        public void GetProductsByCategoryId_ReturnsEmptyList()
        {
            // Arrange
            int categoryId = 1;
            var mockRepository = new Mock<IProductRepository>();
            mockRepository.Setup(repo => repo.GetProductsByCategoryId(categoryId))
                .Returns(new List<Product>());

            var controller = new ProductCategoriesController(mockRepository.Object);

            // Act
            var result = controller.GetProductsbyCategoryId(categoryId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var products = Assert.IsAssignableFrom<IEnumerable<Product>>(okResult.Value);
            Assert.Empty(products);
        }



    }
}
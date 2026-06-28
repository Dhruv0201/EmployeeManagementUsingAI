using EmployeeManagement.API.Controllers;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace EmployeeManagement.API.Tests.Controllers
{
    public class EmployeeControllerTests
    {
        [Fact]
        public async Task GetById_ExistingId_ReturnsOk()
        {
            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(new Employee { EmployeeId = 1, FirstName = "John", LastName = "Doe", Email = "john@test.com" });
            var controller = new EmployeeController(mockRepo.Object);

            var result = await controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var employee = Assert.IsType<Employee>(okResult.Value);
            Assert.Equal("John", employee.FirstName);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Employee?)null);
            var controller = new EmployeeController(mockRepo.Object);

            var result = await controller.GetById(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ValidDto_ReturnsCreatedAtAction()
        {
            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.AddAsync(It.IsAny<Employee>()))
                .ReturnsAsync((Employee e) => { e.EmployeeId = 1; return e; });
            var controller = new EmployeeController(mockRepo.Object);
            var dto = new EmployeeDto { FirstName = "John", LastName = "Doe", Email = "john@test.com" };

            var result = await controller.Create(dto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(EmployeeController.GetById), createdResult.ActionName);
        }

        [Fact]
        public async Task Update_ExistingId_ReturnsNoContent()
        {
            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Employee>())).ReturnsAsync(true);
            var controller = new EmployeeController(mockRepo.Object);
            var dto = new EmployeeDto { FirstName = "John", LastName = "Doe", Email = "john@test.com" };

            var result = await controller.Update(1, dto);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Update_NonExistingId_ReturnsNotFound()
        {
            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.UpdateAsync(It.IsAny<Employee>())).ReturnsAsync(false);
            var controller = new EmployeeController(mockRepo.Object);
            var dto = new EmployeeDto { FirstName = "John", LastName = "Doe", Email = "john@test.com" };

            var result = await controller.Update(999, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_ExistingId_ReturnsNoContent()
        {
            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            var controller = new EmployeeController(mockRepo.Object);

            var result = await controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_NonExistingId_ReturnsNotFound()
        {
            var mockRepo = new Mock<IEmployeeRepository>();
            mockRepo.Setup(r => r.DeleteAsync(999)).ReturnsAsync(false);
            var controller = new EmployeeController(mockRepo.Object);

            var result = await controller.Delete(999);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
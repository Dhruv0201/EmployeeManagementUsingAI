using EmployeeManagement.API.Data;
using EmployeeManagement.API.Models;
using EmployeeManagement.API.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EmployeeManagement.API.Tests.Repositories
{
    public class EmployeeRepositoryTests
    {
        private AppDbContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAsync_AddsEmployee_AndReturnsItWithId()
        {
            var context = GetInMemoryContext();
            var repo = new EmployeeRepository(context);
            var employee = new Employee { FirstName = "John", LastName = "Doe", Email = "john@test.com" };

            var result = await repo.AddAsync(employee);

            Assert.True(result.EmployeeId > 0);
            Assert.Equal(1, await context.Employees.CountAsync());
        }

        [Fact]
        public async Task GetAllAsync_NoSearch_ReturnsAllEmployees()
        {
            var context = GetInMemoryContext();
            context.Employees.AddRange(
                new Employee { FirstName = "John", LastName = "Doe", Email = "john@test.com" },
                new Employee { FirstName = "Jane", LastName = "Smith", Email = "jane@test.com" }
            );
            await context.SaveChangesAsync();
            var repo = new EmployeeRepository(context);

            var result = await repo.GetAllAsync(null);

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetAllAsync_WithSearch_FiltersByFirstOrLastName()
        {
            var context = GetInMemoryContext();
            context.Employees.AddRange(
                new Employee { FirstName = "John", LastName = "Doe", Email = "john@test.com" },
                new Employee { FirstName = "Jane", LastName = "Smith", Email = "jane@test.com" }
            );
            await context.SaveChangesAsync();
            var repo = new EmployeeRepository(context);

            var result = await repo.GetAllAsync("Smith");

            Assert.Single(result);
            Assert.Equal("Jane", result[0].FirstName);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsEmployee()
        {
            var context = GetInMemoryContext();
            var employee = new Employee { FirstName = "John", LastName = "Doe", Email = "john@test.com" };
            context.Employees.Add(employee);
            await context.SaveChangesAsync();
            var repo = new EmployeeRepository(context);

            var result = await repo.GetByIdAsync(employee.EmployeeId);

            Assert.NotNull(result);
            Assert.Equal("John", result!.FirstName);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            var context = GetInMemoryContext();
            var repo = new EmployeeRepository(context);

            var result = await repo.GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_ExistingEmployee_UpdatesFieldsAndReturnsTrue()
        {
            var context = GetInMemoryContext();
            var employee = new Employee { FirstName = "John", LastName = "Doe", Email = "john@test.com" };
            context.Employees.Add(employee);
            await context.SaveChangesAsync();
            var repo = new EmployeeRepository(context);

            var updated = new Employee
            {
                EmployeeId = employee.EmployeeId,
                FirstName = "Johnny",
                LastName = "Doe",
                Email = "johnny@test.com",
                Department = "IT"
            };
            var success = await repo.UpdateAsync(updated);

            Assert.True(success);
            var fromDb = await context.Employees.FindAsync(employee.EmployeeId);
            Assert.Equal("Johnny", fromDb!.FirstName);
            Assert.Equal("IT", fromDb.Department);
        }

        [Fact]
        public async Task UpdateAsync_NonExistingEmployee_ReturnsFalse()
        {
            var context = GetInMemoryContext();
            var repo = new EmployeeRepository(context);

            var success = await repo.UpdateAsync(new Employee { EmployeeId = 999, FirstName = "X", LastName = "Y", Email = "x@y.com" });

            Assert.False(success);
        }

        [Fact]
        public async Task DeleteAsync_ExistingEmployee_RemovesItAndReturnsTrue()
        {
            var context = GetInMemoryContext();
            var employee = new Employee { FirstName = "John", LastName = "Doe", Email = "john@test.com" };
            context.Employees.Add(employee);
            await context.SaveChangesAsync();
            var repo = new EmployeeRepository(context);

            var success = await repo.DeleteAsync(employee.EmployeeId);

            Assert.True(success);
            Assert.Equal(0, await context.Employees.CountAsync());
        }

        [Fact]
        public async Task DeleteAsync_NonExistingEmployee_ReturnsFalse()
        {
            var context = GetInMemoryContext();
            var repo = new EmployeeRepository(context);

            var success = await repo.DeleteAsync(999);

            Assert.False(success);
        }
    }
}
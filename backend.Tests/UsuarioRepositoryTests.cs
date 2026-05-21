using Xunit;
using Moq;
using backend.Repositories;
using backend.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace backend.Tests
{
    public class UsuarioRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_DeveRetornarNull_QuandoUsuarioNaoExiste()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            using var context = new AppDbContext(options);
            var repository = new UsuarioRepository(context);

            // Act
            var result = await repository.GetByIdAsync(Guid.NewGuid());

            // Assert
            Assert.Null(result);
        }
    }
}

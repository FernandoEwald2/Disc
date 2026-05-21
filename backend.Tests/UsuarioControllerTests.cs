using Xunit;
using Moq;
using backend.Controllers;
using backend.Services;
using backend.Models.Requests;
using backend.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Tests
{
    public class UsuarioControllerTests
    {
        [Fact]
        public async Task GetById_DeveRetornarNotFound_QuandoUsuarioNaoExiste()
        {
            // Arrange
            var serviceMock = new Mock<IUsuarioService>();
            serviceMock.Setup(s => s.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((UsuarioResponse?)null);
            var controller = new UsuarioController(serviceMock.Object);

            // Act
            var result = await controller.GetById(Guid.NewGuid());

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetAll_DeveRetornarOkComUsuarios()
        {
            // Arrange
            var usuarios = new List<UsuarioResponse> { new UsuarioResponse { Id = Guid.NewGuid(), Nome = "Teste" } };
            var serviceMock = new Mock<IUsuarioService>();
            serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(usuarios);
            var controller = new UsuarioController(serviceMock.Object);

            // Act
            var result = await controller.GetAll();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }
    }
}

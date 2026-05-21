using backend.Controllers;
using backend.Models;
using backend.Repositories;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using backend.Utils;

namespace backend.Tests
{
    public class AuthControllerTests
    {
        [Fact]
        public async Task Login_DeveRetornarUnauthorized_QuandoUsuarioNaoExiste()
        {
            // Arrange
            var usuarioServiceMock = new Mock<IUsuarioService>();
            var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
            var passwordVerifierMock = new Mock<IPasswordVerifier>();
            usuarioRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Usuario>());
            var controller = new AuthController(null, usuarioServiceMock.Object, usuarioRepositoryMock.Object, passwordVerifierMock.Object);
            var request = new LoginRequest { Username = "naoexiste", Password = "senha" };

            // Act
            var result = await controller.Login(request);

            // Assert
            Assert.IsType<UnauthorizedResult>(result);
        }
    }
}

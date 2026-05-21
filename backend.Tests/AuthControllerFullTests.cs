using backend.Controllers;
using backend.Models;
using backend.Repositories;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace backend.Tests
{
    public class AuthControllerFullTests
    {
        [Fact]
        public async Task Login_DeveRetornarOk_QuandoCredenciaisValidas()
        {
            var usuario = new Usuario { Id = Guid.NewGuid(), Login = "user", SenhaHash = new byte[1], SenhaSalt = new byte[1] };
            var usuarioServiceMock = new Mock<IUsuarioService>();
            var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
            usuarioRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Usuario> { usuario });
            var passwordVerifierMock = new Mock<backend.Utils.IPasswordVerifier>();
            passwordVerifierMock.Setup(p => p.VerifyPassword(It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<byte[]>())).Returns(true);

            var controller = new AuthController(null, usuarioServiceMock.Object, usuarioRepositoryMock.Object, passwordVerifierMock.Object);
            var request = new LoginRequest { Username = "user", Password = "senha" };
            var result = await controller.Login(request);
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(ok.Value);
        }

        [Fact]
        public async Task Login_DeveRetornarUnauthorized_QuandoSenhaInvalida()
        {
            var usuario = new Usuario { Id = Guid.NewGuid(), Login = "user", SenhaHash = new byte[1], SenhaSalt = new byte[1] };
            var usuarioServiceMock = new Mock<IUsuarioService>();
            var usuarioRepositoryMock = new Mock<IUsuarioRepository>();
            usuarioRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Usuario> { usuario });
            var passwordVerifierMock = new Mock<backend.Utils.IPasswordVerifier>();
            passwordVerifierMock.Setup(p => p.VerifyPassword(It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<byte[]>())).Returns(false);

            var controller = new AuthController(null, usuarioServiceMock.Object, usuarioRepositoryMock.Object, passwordVerifierMock.Object);
            var request = new LoginRequest { Username = "user", Password = "errada" };
            var result = await controller.Login(request);
            Assert.IsType<UnauthorizedResult>(result);
        }
    }

}

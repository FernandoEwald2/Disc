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
    public class UsuarioPerfilControllerFullTests
    {
        [Fact]
        public async Task Create_DeveRetornarCreated_QuandoVinculoValido()
        {
            var vinculo = new UsuarioPerfilResponse { Id = Guid.NewGuid(), UsuarioId = Guid.NewGuid(), PerfilId = Guid.NewGuid() };
            var serviceMock = new Mock<IUsuarioPerfilService>();
            serviceMock.Setup(s => s.CreateAsync(It.IsAny<UsuarioPerfilCreateRequest>())).ReturnsAsync(vinculo);
            var controller = new UsuarioPerfilController(serviceMock.Object);
            var result = await controller.Create(new UsuarioPerfilCreateRequest { UsuarioId = vinculo.UsuarioId, PerfilId = vinculo.PerfilId });
            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(vinculo, created.Value);
        }

        [Fact]
        public async Task Inativar_DeveRetornarNoContent_QuandoSucesso()
        {
            var serviceMock = new Mock<IUsuarioPerfilService>();
            serviceMock.Setup(s => s.InativarAsync(It.IsAny<Guid>())).ReturnsAsync(true);
            var controller = new UsuarioPerfilController(serviceMock.Object);
            var result = await controller.Inativar(Guid.NewGuid());
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Inativar_DeveRetornarNotFound_QuandoNaoEncontrado()
        {
            var serviceMock = new Mock<IUsuarioPerfilService>();
            serviceMock.Setup(s => s.InativarAsync(It.IsAny<Guid>())).ReturnsAsync(false);
            var controller = new UsuarioPerfilController(serviceMock.Object);
            var result = await controller.Inativar(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result);
        }
    }
}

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
    public class PerfilControllerFullTests
    {
        [Fact]
        public async Task Create_DeveRetornarCreated_QuandoPerfilValido()
        {
            var perfil = new PerfilResponse { Id = Guid.NewGuid(), Nome = "NovoPerfil" };
            var serviceMock = new Mock<IPerfilService>();
            serviceMock.Setup(s => s.CreateAsync(It.IsAny<PerfilCreateRequest>())).ReturnsAsync(perfil);
            var controller = new PerfilController(serviceMock.Object);
            var result = await controller.Create(new PerfilCreateRequest { Nome = "NovoPerfil" });
            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(perfil, created.Value);
        }

        [Fact]
        public async Task Update_DeveRetornarOk_QuandoPerfilAtualizado()
        {
            var perfil = new PerfilResponse { Id = Guid.NewGuid(), Nome = "Atualizado" };
            var serviceMock = new Mock<IPerfilService>();
            serviceMock.Setup(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<PerfilUpdateRequest>())).ReturnsAsync(perfil);
            var controller = new PerfilController(serviceMock.Object);
            var result = await controller.Update(perfil.Id, new PerfilUpdateRequest { Nome = "Atualizado" });
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(perfil, ok.Value);
        }

        [Fact]
        public async Task Update_DeveRetornarBadRequest_QuandoNomeDuplicadoOuNaoEncontrado()
        {
            var serviceMock = new Mock<IPerfilService>();
            serviceMock.Setup(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<PerfilUpdateRequest>())).ReturnsAsync((PerfilResponse?)null);
            var controller = new PerfilController(serviceMock.Object);
            var result = await controller.Update(Guid.NewGuid(), new PerfilUpdateRequest { Nome = "Duplicado" });
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Nome de perfil já existe ou perfil não encontrado.", badRequest.Value);
        }

        [Fact]
        public async Task Inativar_DeveRetornarNoContent_QuandoSucesso()
        {
            var serviceMock = new Mock<IPerfilService>();
            serviceMock.Setup(s => s.InativarAsync(It.IsAny<Guid>())).ReturnsAsync(true);
            var controller = new PerfilController(serviceMock.Object);
            var result = await controller.Inativar(Guid.NewGuid());
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Inativar_DeveRetornarNotFound_QuandoNaoEncontrado()
        {
            var serviceMock = new Mock<IPerfilService>();
            serviceMock.Setup(s => s.InativarAsync(It.IsAny<Guid>())).ReturnsAsync(false);
            var controller = new PerfilController(serviceMock.Object);
            var result = await controller.Inativar(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result);
        }
    }
}

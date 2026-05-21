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
    public class UsuarioControllerFullTests
    {
        [Fact]
        public async Task Create_DeveRetornarCreated_QuandoUsuarioValido()
        {
            var usuario = new UsuarioResponse { Id = Guid.NewGuid(), Nome = "NovoUsuario" };
            var serviceMock = new Mock<IUsuarioService>();
            serviceMock.Setup(s => s.CreateAsync(It.IsAny<UsuarioCreateRequest>())).ReturnsAsync(usuario);
            var controller = new UsuarioController(serviceMock.Object);
            var result = await controller.Create(new UsuarioCreateRequest { Nome = "NovoUsuario" });
            var created = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(usuario, created.Value);
        }

        [Fact]
        public async Task Update_DeveRetornarOk_QuandoUsuarioAtualizado()
        {
            var usuario = new UsuarioResponse { Id = Guid.NewGuid(), Nome = "Atualizado" };
            var serviceMock = new Mock<IUsuarioService>();
            serviceMock.Setup(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<UsuarioUpdateRequest>())).ReturnsAsync(usuario);
            var controller = new UsuarioController(serviceMock.Object);
            var result = await controller.Update(usuario.Id, new UsuarioUpdateRequest { Nome = "Atualizado" });
            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(usuario, ok.Value);
        }

        [Fact]
        public async Task Update_DeveRetornarNotFound_QuandoUsuarioNaoExiste()
        {
            var serviceMock = new Mock<IUsuarioService>();
            serviceMock.Setup(s => s.UpdateAsync(It.IsAny<Guid>(), It.IsAny<UsuarioUpdateRequest>())).ReturnsAsync((UsuarioResponse?)null);
            var controller = new UsuarioController(serviceMock.Object);
            var result = await controller.Update(Guid.NewGuid(), new UsuarioUpdateRequest { Nome = "Inexistente" });
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Delete_DeveRetornarNoContent()
        {
            var serviceMock = new Mock<IUsuarioService>();
            serviceMock.Setup(s => s.DeleteAsync(It.IsAny<Guid>())).Returns(Task.CompletedTask);
            var controller = new UsuarioController(serviceMock.Object);
            var result = await controller.Delete(Guid.NewGuid());
            Assert.IsType<NoContentResult>(result);
        }
    }
}

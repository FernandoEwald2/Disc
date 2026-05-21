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
    public class UsuarioPerfilControllerTests
    {
        [Fact]
        public async Task GetAll_DeveRetornarOkComVinculos()
        {
            var vinculos = new List<UsuarioPerfilResponse> { new UsuarioPerfilResponse { Id = Guid.NewGuid(), UsuarioId = Guid.NewGuid(), PerfilId = Guid.NewGuid() } };
            var serviceMock = new Mock<IUsuarioPerfilService>();
            serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(vinculos);
            var controller = new UsuarioPerfilController(serviceMock.Object);
            var result = await controller.GetAll();
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetById_DeveRetornarNotFound_QuandoVinculoNaoExiste()
        {
            var serviceMock = new Mock<IUsuarioPerfilService>();
            serviceMock.Setup(s => s.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((UsuarioPerfilResponse?)null);
            var controller = new UsuarioPerfilController(serviceMock.Object);
            var result = await controller.GetById(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_DeveRetornarBadRequest_QuandoVinculoDuplicado()
        {
            var serviceMock = new Mock<IUsuarioPerfilService>();
            serviceMock.Setup(s => s.CreateAsync(It.IsAny<UsuarioPerfilCreateRequest>())).ReturnsAsync((UsuarioPerfilResponse?)null);
            var controller = new UsuarioPerfilController(serviceMock.Object);
            var result = await controller.Create(new UsuarioPerfilCreateRequest { UsuarioId = Guid.NewGuid(), PerfilId = Guid.NewGuid() });
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Vínculo já existe.", badRequest.Value);
        }
    }
}

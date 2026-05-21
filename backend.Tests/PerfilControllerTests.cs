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
    public class PerfilControllerTests
    {
        [Fact]
        public async Task GetAll_DeveRetornarOkComPerfis()
        {
            var perfis = new List<PerfilResponse> { new PerfilResponse { Id = Guid.NewGuid(), Nome = "Admin" } };
            var serviceMock = new Mock<IPerfilService>();
            serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(perfis);
            var controller = new PerfilController(serviceMock.Object);
            var result = await controller.GetAll();
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetById_DeveRetornarNotFound_QuandoPerfilNaoExiste()
        {
            var serviceMock = new Mock<IPerfilService>();
            serviceMock.Setup(s => s.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((PerfilResponse?)null);
            var controller = new PerfilController(serviceMock.Object);
            var result = await controller.GetById(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_DeveRetornarBadRequest_QuandoNomeDuplicado()
        {
            var serviceMock = new Mock<IPerfilService>();
            serviceMock.Setup(s => s.CreateAsync(It.IsAny<PerfilCreateRequest>())).ReturnsAsync((PerfilResponse?)null);
            var controller = new PerfilController(serviceMock.Object);
            var result = await controller.Create(new PerfilCreateRequest { Nome = "Admin" });
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Nome de perfil já existe.", badRequest.Value);
        }
    }
}

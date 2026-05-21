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
    public class EmpresaControllerTests
    {
        [Fact]
        public async Task GetAll_DeveRetornarOkComEmpresas()
        {
            var empresas = new List<EmpresaResponse> { new EmpresaResponse { Id = Guid.NewGuid(), Nome = "Empresa X", Ativo = true } };
            var serviceMock = new Mock<IEmpresaService>();
            serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(empresas);
            var controller = new EmpresaController(serviceMock.Object);
            var result = await controller.GetAll();
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task GetById_DeveRetornarNotFound_QuandoEmpresaNaoExiste()
        {
            var serviceMock = new Mock<IEmpresaService>();
            serviceMock.Setup(s => s.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((EmpresaResponse?)null);
            var controller = new EmpresaController(serviceMock.Object);
            var result = await controller.GetById(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
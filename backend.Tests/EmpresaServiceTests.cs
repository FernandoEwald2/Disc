using Xunit;
using Moq;
using backend.Services;
using backend.Repositories;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace backend.Tests
{
    public class EmpresaServiceTests
    {
        [Fact]
        public async Task CreateAsync_DeveRetornarEmpresaResponse()
        {
            var repoMock = new Mock<IEmpresaRepository>();
            repoMock.Setup(r => r.AddAsync(It.IsAny<Empresa>())).Returns(Task.CompletedTask);
            var mapperMock = new Mock<IMapper>();
            var empresa = new Empresa { Id = Guid.NewGuid(), Nome = "Empresa X", Ativo = true };
            var response = new EmpresaResponse { Id = empresa.Id, Nome = empresa.Nome, Ativo = true };
            mapperMock.Setup(m => m.Map<Empresa>(It.IsAny<EmpresaCreateRequest>())).Returns(empresa);
            mapperMock.Setup(m => m.Map<EmpresaResponse>(empresa)).Returns(response);
            var service = new EmpresaService(repoMock.Object, mapperMock.Object);
            var request = new EmpresaCreateRequest { Nome = "Empresa X" };

            var result = await service.CreateAsync(request);

            Assert.NotNull(result);
            Assert.Equal(empresa.Nome, result.Nome);
        }

        [Fact]
        public async Task GetByIdAsync_DeveRetornarNull_QuandoNaoExiste()
        {
            var repoMock = new Mock<IEmpresaRepository>();
            repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Empresa?)null);
            var mapperMock = new Mock<IMapper>();
            var service = new EmpresaService(repoMock.Object, mapperMock.Object);

            var result = await service.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }
    }
}
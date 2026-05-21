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
    public class UsuarioPerfilServiceTests
    {
        [Fact]
        public async Task CreateAsync_DeveRetornarResponse_QuandoVinculoNaoExiste()
        {
            var repoMock = new Mock<IUsuarioPerfilRepository>();
            repoMock.Setup(r => r.GetByUsuarioPerfilAsync(It.IsAny<Guid>(), It.IsAny<Guid>())).ReturnsAsync((UsuarioPerfil?)null);
            repoMock.Setup(r => r.AddAsync(It.IsAny<UsuarioPerfil>())).Returns(Task.CompletedTask);
            var mapperMock = new Mock<IMapper>();
            var vinculo = new UsuarioPerfil { Id = Guid.NewGuid(), UsuarioId = Guid.NewGuid(), PerfilId = Guid.NewGuid(), CriadoEm = DateTime.UtcNow };
            var response = new UsuarioPerfilResponse { Id = vinculo.Id, UsuarioId = vinculo.UsuarioId, PerfilId = vinculo.PerfilId, CriadoEm = vinculo.CriadoEm };
            mapperMock.Setup(m => m.Map<UsuarioPerfil>(It.IsAny<UsuarioPerfilCreateRequest>())).Returns(vinculo);
            mapperMock.Setup(m => m.Map<UsuarioPerfilResponse>(vinculo)).Returns(response);
            var service = new UsuarioPerfilService(repoMock.Object, mapperMock.Object);
            var request = new UsuarioPerfilCreateRequest { UsuarioId = vinculo.UsuarioId, PerfilId = vinculo.PerfilId };

            var result = await service.CreateAsync(request);

            Assert.NotNull(result);
            Assert.Equal(vinculo.UsuarioId, result.UsuarioId);
            Assert.Equal(vinculo.PerfilId, result.PerfilId);
        }

        [Fact]
        public async Task CreateAsync_DeveRetornarNull_QuandoVinculoJaExiste()
        {
            var repoMock = new Mock<IUsuarioPerfilRepository>();
            var vinculoExistente = new UsuarioPerfil { Id = Guid.NewGuid(), UsuarioId = Guid.NewGuid(), PerfilId = Guid.NewGuid(), CriadoEm = DateTime.UtcNow };
            repoMock.Setup(r => r.GetByUsuarioPerfilAsync(It.IsAny<Guid>(), It.IsAny<Guid>())).ReturnsAsync(vinculoExistente);
            var mapperMock = new Mock<IMapper>();
            var service = new UsuarioPerfilService(repoMock.Object, mapperMock.Object);
            var request = new UsuarioPerfilCreateRequest { UsuarioId = vinculoExistente.UsuarioId, PerfilId = vinculoExistente.PerfilId };

            var result = await service.CreateAsync(request);

            Assert.Null(result);
        }
    }
}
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
    public class UsuarioServiceTests
    {
        [Fact]
        public async Task GetByIdAsync_DeveRetornarNull_QuandoUsuarioNaoExiste()
        {
            var repoMock = new Mock<IUsuarioRepository>();
            repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Usuario?)null);
            var mapperMock = new Mock<IMapper>();
            var service = new UsuarioService(repoMock.Object, mapperMock.Object);

            var result = await service.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_DeveRetornarListaDeUsuarios()
        {
            var usuarios = new List<Usuario> { new Usuario { Id = Guid.NewGuid(), Nome = "Teste" } };
            var repoMock = new Mock<IUsuarioRepository>();
            repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(usuarios);
            var mapperMock = new Mock<IMapper>();
            mapperMock.Setup(m => m.Map<IEnumerable<UsuarioResponse>>(usuarios)).Returns(new List<UsuarioResponse> { new UsuarioResponse { Id = usuarios[0].Id, Nome = "Teste" } });
            var service = new UsuarioService(repoMock.Object, mapperMock.Object);

            var result = await service.GetAllAsync();

            Assert.NotNull(result);
        }

        [Fact]
        public async Task CreateAsync_DeveRetornarUsuarioResponse_QuandoRequestValido()
        {
            var repoMock = new Mock<IUsuarioRepository>();
            repoMock.Setup(r => r.AddAsync(It.IsAny<Usuario>())).Returns(Task.CompletedTask);
            var mapperMock = new Mock<IMapper>();
            var usuario = new Usuario { Id = Guid.NewGuid(), Nome = "Novo" };
            var usuarioResponse = new UsuarioResponse { Id = usuario.Id, Nome = "Novo" };
            mapperMock.Setup(m => m.Map<Usuario>(It.IsAny<UsuarioCreateRequest>())).Returns(usuario);
            mapperMock.Setup(m => m.Map<UsuarioResponse>(usuario)).Returns(usuarioResponse);
            var service = new UsuarioService(repoMock.Object, mapperMock.Object);
            // Gerar senha em formato MD5 hexadecimal (32 caracteres)
            string senhaTexto = "senha";
            using var md5 = System.Security.Cryptography.MD5.Create();
            var hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(senhaTexto));
            var senhaMd5Hex = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            var request = new UsuarioCreateRequest { Nome = "Novo", Senha = senhaMd5Hex };

            var result = await service.CreateAsync(request);

            Assert.NotNull(result);
            Assert.Equal("Novo", result.Nome);
        }

        [Fact]
        public async Task UpdateAsync_DeveRetornarNull_QuandoUsuarioNaoExiste()
        {
            var repoMock = new Mock<IUsuarioRepository>();
            repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Usuario?)null);
            var mapperMock = new Mock<IMapper>();
            var service = new UsuarioService(repoMock.Object, mapperMock.Object);
            var request = new UsuarioUpdateRequest { Nome = "Update" };

            var result = await service.UpdateAsync(Guid.NewGuid(), request);

            Assert.Null(result);
        }
    }
}


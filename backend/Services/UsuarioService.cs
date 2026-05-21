using AutoMapper;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using backend.Repositories;

namespace backend.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        private readonly IMapper _mapper;
        public UsuarioService(IUsuarioRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<UsuarioResponse?> GetByIdAsync(Guid id)
        {
            Usuario usuario = await _repository.GetByIdAsync(id);
            return usuario == null ? null : _mapper.Map<UsuarioResponse>(usuario);
        }

        public async Task<UsuarioResponse?> GetByEmailAsync(string email)
        {
            var usuario = await _repository.GetByEmailAsync(email);
            return usuario == null ? null : _mapper.Map<UsuarioResponse>(usuario);
        }

        public async Task<IEnumerable<UsuarioResponse>> GetAllAsync()
        {
            var usuarios = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<UsuarioResponse>>(usuarios);
        }

        public async Task<UsuarioResponse?> CreateAsync(UsuarioCreateRequest request)
        {
            var usuario = _mapper.Map<Usuario>(request);
            usuario.Id = Guid.NewGuid();
            usuario.Ativo = true;
            usuario.CriadoEm = DateTime.UtcNow;
            var (hash, salt) = Utils.PasswordHelper.HashPassword(request.Senha);
            usuario.SenhaHash = hash;
            usuario.SenhaSalt = salt;
            await _repository.AddAsync(usuario);
            return _mapper.Map<UsuarioResponse>(usuario);
        }

        public async Task<UsuarioResponse?> UpdateAsync(Guid id, UsuarioUpdateRequest request)
        {
            var usuario = await _repository.GetByIdAsync(id);
            if (usuario == null) return null;
            _mapper.Map(request, usuario);
            if (!string.IsNullOrEmpty(request.Senha))
            {
                var (hash, salt) = Utils.PasswordHelper.HashPassword(request.Senha);
                usuario.SenhaSalt = salt;
                usuario.SenhaHash = hash;
            }
            await _repository.UpdateAsync(usuario);
            return _mapper.Map<UsuarioResponse>(usuario);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}

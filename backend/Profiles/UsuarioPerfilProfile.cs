using AutoMapper;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Profiles
{
    public class UsuarioPerfilProfile : Profile
    {
        public UsuarioPerfilProfile()
        {
            CreateMap<UsuarioPerfil, UsuarioPerfilResponse>();
            CreateMap<UsuarioPerfilCreateRequest, UsuarioPerfil>();
        }
    }
}
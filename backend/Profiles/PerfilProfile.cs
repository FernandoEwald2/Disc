using AutoMapper;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Profiles
{
    public class PerfilProfile : Profile
    {
        public PerfilProfile()
        {
            CreateMap<Perfil, PerfilResponse>();
            CreateMap<PerfilCreateRequest, Perfil>();
            CreateMap<PerfilUpdateRequest, Perfil>();
        }
    }
}
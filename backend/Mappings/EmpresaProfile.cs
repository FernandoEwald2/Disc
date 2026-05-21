using AutoMapper;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Mappings
{
    public class EmpresaProfile : Profile
    {
        public EmpresaProfile()
        {
            CreateMap<Empresa, EmpresaResponse>();
            CreateMap<EmpresaCreateRequest, Empresa>();
            CreateMap<EmpresaUpdateRequest, Empresa>();
        }
    }
}
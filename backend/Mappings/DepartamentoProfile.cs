using AutoMapper;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Mappings
{
    public class DepartamentoProfile : Profile
    {
        public DepartamentoProfile()
        {
            CreateMap<Departamento, DepartamentoResponse>();
            CreateMap<DepartamentoCreateRequest, Departamento>();
            CreateMap<DepartamentoUpdateRequest, Departamento>();
        }
    }
}
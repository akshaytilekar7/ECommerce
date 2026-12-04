using AutoMapper;
using EC.Application.Case.Get;
using EC.Application.Customer.Get;
using EC.Application.Dto;

namespace EC.Application;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<Domain.Address, AddressDto>().ReverseMap();
        CreateMap<Domain.Customer, CreateCustomerDto>().ReverseMap();
        CreateMap<Domain.Customer, GetCustomerQueryResponse>().ReverseMap();
        CreateMap<Domain.Case, CreateCaseDto>().ReverseMap();

    }
}

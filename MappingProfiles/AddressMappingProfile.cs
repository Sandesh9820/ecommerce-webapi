using AutoMapper;
using ECommerceWebApplication.Models;
using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.AddressDTOs;

namespace ECommerceWebApplication.MappingProfiles
{
    public class AddressMappingProfile :Profile
    {
        public AddressMappingProfile()
        {
            //CreateMap<Address, AddressCreateDTO>();

            CreateMap<Address, AddressResponseDTO>()
                .ReverseMap()
                .ForMember(dest => dest.Customer, opt => opt.Ignore());

            CreateMap<AddressCreateDTO, Address>()
                .ForMember(dest => dest.PostalCode, opt => opt.MapFrom(src => src.PostalCode.ToString()))
                .ForMember(dest => dest.Customer, opt => opt.Ignore());

            CreateMap<AddressUpdateDTO, Address>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
        
    }
}

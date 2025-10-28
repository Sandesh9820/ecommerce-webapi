using AutoMapper;
using ECommerceWebApplication.DTOs.CancellationDTOs;
using ECommerceWebApplication.Models;

namespace ECommerceWebApplication.MappingProfiles
{
    public class CancellationProfile:Profile
    {
        public CancellationProfile()
        {
            CreateMap<Cancellation, CancellationRequestDTO>().ReverseMap();
            CreateMap<Cancellation, CancellationResponseDTO>().ReverseMap();

        }
    }
}

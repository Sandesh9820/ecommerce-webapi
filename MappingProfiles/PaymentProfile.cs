using AutoMapper;
using ECommerceWebApplication.DTOs.PaymentDTOs;
using ECommerceWebApplication.Models;

namespace ECommerceWebApplication.MappingProfiles
{
    public class PaymentProfile:Profile
    {
        public PaymentProfile()
        {
            CreateMap<Payment, PaymentResponseDTO>().ReverseMap();
            CreateMap<Payment, PaymentRequestDTO>().ReverseMap();
        }
    }
}

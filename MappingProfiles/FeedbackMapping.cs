using AutoMapper;
using ECommerceWebApplication.DTOs.FeedbackDTOs;
using ECommerceWebApplication.Models;

namespace ECommerceWebApplication.MappingProfiles
{
    public class FeedbackMapping:Profile
    {
        public FeedbackMapping()
        {
            CreateMap<Feedback, FeedbackResponseDTO>().ReverseMap();
            CreateMap<Feedback, CreateFeedbackDTO>().ReverseMap();
            CreateMap<Feedback, FeedbackUpdateDTO>().ReverseMap();
        }
    }
}

using AutoMapper;
using ECommerceWebApplication.Data;
using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.FeedbackDTOs;
using ECommerceWebApplication.Models;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWebApplication.Services
{
    public class FeedbackService: IFeedbackService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public FeedbackService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<FeedbackResponseDTO>> CreateFeedbackAsync(CreateFeedbackDTO crtFdDto)
        {
            try
            {
                var customer = await _context.Customers
                                            .AsNoTracking()
                                            .FirstOrDefaultAsync(c => c.Id == crtFdDto.CustomerId);
                if (customer == null)
                {
                    return new ApiResponse<FeedbackResponseDTO>(StatusCodes.Status404NotFound, "Customer not found.");
                }

                var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ID == crtFdDto.ProductId);
                if (product == null)
                {
                    return new ApiResponse<FeedbackResponseDTO>(StatusCodes.Status404NotFound, "Product not found.");
                }

                var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .AsNoTracking()
                .FirstOrDefaultAsync(oi =>
                oi.ProductId == crtFdDto.ProductId &&
                oi.Order.CustomerId == crtFdDto.CustomerId &&
                oi.Order.OrderStatus == OrderStatus.Delivered);
                if (orderItem == null)
                {
                    return new ApiResponse<FeedbackResponseDTO>(StatusCodes.Status400BadRequest, "Invalid OrderItemId. Customer must have purchased the product.");
                }

                if (await _context.Feedbacks.AnyAsync(fed => fed.CustomerId == crtFdDto.CustomerId && fed.ProductId == crtFdDto.ProductId))
                {
                    return new ApiResponse<FeedbackResponseDTO>(StatusCodes.Status400BadRequest, "Feedback for this product and order item already exists.");
                }

                var feedback = _mapper.Map<Feedback>(crtFdDto);
                await _context.Feedbacks.AddAsync(feedback);
                await _context.SaveChangesAsync();

                return new ApiResponse<FeedbackResponseDTO>(StatusCodes.Status200OK, _mapper.Map<FeedbackResponseDTO>(feedback));
            }
            catch (Exception ex)
            {
                return new ApiResponse<FeedbackResponseDTO>(StatusCodes.Status500InternalServerError, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductFeedbackResponseDTO>> GetFeedbackForProductAsync(int prdid)
        {
            try
            {
                var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ID == prdid);
                if (product == null)
                {
                    return new ApiResponse<ProductFeedbackResponseDTO>(404, "Product not found.");
                }
                var feedbacks = await _context.Feedbacks
                .Where(f => f.ProductId == prdid)
                .Include(f => f.Customer)
                .AsNoTracking()
                .ToListAsync();

                double averageRating = 0;
                List<CustomerFeedback> customerFeedbacks = new List<CustomerFeedback>();
                if (feedbacks.Any())
                {
                    averageRating = feedbacks.Average(f => f.Rating);
                    customerFeedbacks = feedbacks.Select(f => new CustomerFeedback
                    {
                        Id = f.Id,
                        CustomerId = f.CustomerId,
                        CustomerName = $"{f.Customer.FirstName} {f.Customer.LastName}",
                        Rating = f.Rating,
                        Comment = f.Comment,
                        CreatedAt = f.CreatedAt,
                        UpdatedAt = f.UpdatedAt
                    }).ToList();
                }
                var productFeedbackResponse = new ProductFeedbackResponseDTO
                {
                    ProductId = product.ID,
                    ProductName = product.Name,
                    AverageRating = Math.Round(averageRating, 2),
                    Feedbacks = customerFeedbacks
                };
                return new ApiResponse<ProductFeedbackResponseDTO>(StatusCodes.Status200OK, productFeedbackResponse);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductFeedbackResponseDTO>(StatusCodes.Status500InternalServerError, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<List<FeedbackResponseDTO>>> GetAllFeedbackAsync()
        {
            try
            {
                var feedbacks = await _context.Feedbacks
                .Include(f => f.Customer)
                .Include(f => f.Product)
                .AsNoTracking()
                .ToListAsync();
                var feedbackResponseList = _mapper.Map < List<FeedbackResponseDTO>>(feedbacks);
                return new ApiResponse<List<FeedbackResponseDTO>>(StatusCodes.Status200OK, feedbackResponseList);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<FeedbackResponseDTO>>(StatusCodes.Status500InternalServerError, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }
        public async Task<ApiResponse<FeedbackResponseDTO>> UpdateFeedbackAsync(FeedbackUpdateDTO feedbackUpdateDTO)
        {
            try
            {
                var feedback = await _context.Feedbacks
                .Include(f => f.Customer)
                .Include(f => f.Product)
                .FirstOrDefaultAsync(f => f.Id == feedbackUpdateDTO.FeedbackId
                && f.CustomerId == feedbackUpdateDTO.CustomerId);
                if (feedback == null)
                {
                    return new ApiResponse<FeedbackResponseDTO>(StatusCodes.Status404NotFound, "Either Feedback or Customer not found.");
                }
                feedback.Rating = feedbackUpdateDTO.Rating;
                feedback.Comment = feedbackUpdateDTO.Comment;
                feedback.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                var feedbackResponse = _mapper.Map<FeedbackResponseDTO>(feedback);
                return new ApiResponse<FeedbackResponseDTO>(StatusCodes.Status200OK, feedbackResponse);
            }
            catch (Exception ex)
            {
                return new ApiResponse<FeedbackResponseDTO>(StatusCodes.Status500InternalServerError, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfimationDTO>> DeleteFeedbackAsync(FeedbackDeleteDTO feedbackDeleteDTO)
        {
            try
            {
                var feedback = await _context.Feedbacks.FindAsync(feedbackDeleteDTO.FeedbackId);
                if (feedback == null)
                {
                    return new ApiResponse<ConfimationDTO>(StatusCodes.Status404NotFound, "Feedback not found.");
                }
                if (feedback.CustomerId != feedbackDeleteDTO.CustomerId)
                {
                    return new ApiResponse<ConfimationDTO>(StatusCodes.Status401Unauthorized, "You are not authorized to delete this feedback.");
                }
                _context.Feedbacks.Remove(feedback);
                await _context.SaveChangesAsync();
                var confirmation = new ConfimationDTO
                {
                    Message = $"Feedback with Id {feedbackDeleteDTO.FeedbackId} deleted successfully."
                };
                return new ApiResponse<ConfimationDTO>(StatusCodes.Status200OK, confirmation);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfimationDTO>(StatusCodes.Status500InternalServerError, $"An unexpected error occurred while processing your request, Error: {ex.Message}");
            }

        }

    }
}

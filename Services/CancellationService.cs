using AutoMapper;
using ECommerceWebApplication.Data;
using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CancellationDTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.OrderDTO;
using ECommerceWebApplication.Models;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWebApplication.Services
{
    public class CancellationService: ICancellationService
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailser;
        private readonly IMapper _mapper;
        public CancellationService(ApplicationDbContext context, EmailService emailser, IMapper mapper)
        {
            _context = context;
            _emailser = emailser;
            _mapper = mapper;
        }

        public async Task<ApiResponse<CancellationResponseDTO>> RequestCancellationAsync( CancellationRequestDTO cancellationRequestDTO)
        {
            try
            {
                var order = await _context.Orders.AsNoTracking()
                    .FirstOrDefaultAsync(o => o.Id == cancellationRequestDTO.OrderId && o.CustomerId == cancellationRequestDTO.CustomerId);
                if (order == null)
                {
                    return new ApiResponse<CancellationResponseDTO>(404, "Order not found.");
                }
                if(order.OrderStatus != OrderStatus.Processing)
                {
                    return new ApiResponse<CancellationResponseDTO>(400, "Order is not eligible for cancellation."); 
                }
                var existingCancellation = await _context.Cancellations
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.OrderId == cancellationRequestDTO.OrderId);
                if (existingCancellation != null)
                {
                    return new ApiResponse<CancellationResponseDTO>(400, "A cancellation request for this order already exists.");
                }

                var cnacel = _mapper.Map<Cancellation>(cancellationRequestDTO);
                await _context.Cancellations.AddAsync(cnacel);
                await _context.SaveChangesAsync();

                return new ApiResponse<CancellationResponseDTO>(StatusCodes.Status200OK, _mapper.Map<CancellationResponseDTO>(cnacel));
            }
            catch(Exception ex)
            {
                return new ApiResponse<CancellationResponseDTO>(500, $"An unexpected error occurred: {ex.Message}");
            }
        }

        public async Task<ApiResponse<CancellationResponseDTO>> GetCancellationByID(int id)
        {
            try
            {
                var cancellation = await _context.Cancellations.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
                if (cancellation == null)
                {
                    return new ApiResponse<CancellationResponseDTO>(404, "Cancellation request not found.");
                }

                return new ApiResponse<CancellationResponseDTO>(StatusCodes.Status200OK, _mapper.Map<CancellationResponseDTO>(cancellation));
            }
            catch(Exception ex)
            {
                return new ApiResponse<CancellationResponseDTO>(500, $"An unexpected error occurred: {ex.Message}");
            }
        }

        public async Task<ApiResponse<IEnumerable<CancellationResponseDTO>>> GetAllCancellations()
        {
            try
            {
                var cancellations = await _context.Cancellations.AsNoTracking()
                    .ToListAsync();

                return new ApiResponse<IEnumerable<CancellationResponseDTO>>(StatusCodes.Status200OK, _mapper.Map<IEnumerable<CancellationResponseDTO>>(cancellations));
            }
            catch(Exception ex)
            {
                return new ApiResponse<IEnumerable<CancellationResponseDTO>>(500, $"An unexpected error occurred: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfimationDTO>> UpdateCancellationStatusAsync(CancellationUpdateStatusDTO statusUpdate)
        {
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var cancellation = await _context.Cancellations
                    .Include(c => c.Order)
                    .ThenInclude(cust => cust.Customer)
                    .FirstOrDefaultAsync(c => c.Id == statusUpdate.CancellationId);
                    if (cancellation == null)
                    {
                        return new ApiResponse<ConfimationDTO>(404, "Cancellation request not found.");
                    }
                    if (cancellation.Status != CancellationStatus.Pending)
                    {
                        return new ApiResponse<ConfimationDTO>(400, "Only pending cancellation requests can be updated.");
                    }
                    cancellation.Status = statusUpdate.Status;
                    cancellation.ProcessedAt = DateTime.UtcNow;
                    cancellation.ProcessedBy = statusUpdate.ProcessedBy;
                    cancellation.Remarks = statusUpdate.Remarks;
                    if (statusUpdate.Status == CancellationStatus.Approved)
                    {
                        cancellation.Order.OrderStatus = OrderStatus.Canceled;
                        cancellation.CancellationCharges = statusUpdate.CancellationCharges;
                        var orderItems = await _context.OrderItems
                        .Include(oi => oi.Product)
                        .Where(oi => oi.OrderId == cancellation.OrderId)
                        .ToListAsync();
                        foreach (var item in orderItems)
                        {
                            item.Product.StockQuantity += item.Quantity;
                            _context.Products.Update(item.Product);
                        }
                    }
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return new ApiResponse<ConfimationDTO>(StatusCodes.Status200OK, $"Cancellation request with ID {cancellation.Id} has been {cancellation.Status}.");
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    return new ApiResponse<ConfimationDTO>(500, $"An unexpected error occurred: {ex.Message}");
                }
            }
        }
    }
}

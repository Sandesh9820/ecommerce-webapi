using AutoMapper;
using ECommerceWebApplication.Data;
using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.OrderDTO;
using ECommerceWebApplication.DTOs.ProductDTOs;
using ECommerceWebApplication.MappingProfiles;
using ECommerceWebApplication.Models;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ECommerceWebApplication.Services
{
    public class OrderService: IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public OrderService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        private static readonly Dictionary<OrderStatus, List<OrderStatus>> AllowedStatusTransitions = new()
        {
            { OrderStatus.Pending, new List<OrderStatus> { OrderStatus.Processing, OrderStatus.Canceled } },
            { OrderStatus.Processing, new List<OrderStatus> { OrderStatus.Shipped, OrderStatus.Canceled } },
            { OrderStatus.Shipped, new List<OrderStatus> { OrderStatus.Delivered } },
            { OrderStatus.Delivered, new List<OrderStatus>() }, 
            { OrderStatus.Canceled, new List<OrderStatus>() }   
        };

        private string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow.ToString("yyyyMMdd-HHmmss")}-{RandomNumber(1000, 9999)}";
        }

        private int RandomNumber(int min, int max)
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var bytes = new byte[4];
                rng.GetBytes(bytes);
                return Math.Abs(BitConverter.ToInt32(bytes, 0) % (max - min + 1)) + min;
            }
        }

        public async Task<ApiResponse<OrderResponseDTO>> CreateOrderAsync(OrderCreateDTOs orctdto)
        {
            try
            {
                var customer = await _context.Customers.FindAsync(orctdto.CustomerId);
                if (customer == null)
                {
                    return new ApiResponse<OrderResponseDTO>(404, "Customer does not exist.");
                }
                var billingadd = await _context.Addresses.FindAsync(orctdto.BillingAddressID);
                if (billingadd == null || billingadd.CustomerId != orctdto.CustomerId)
                {
                    return new ApiResponse<OrderResponseDTO>(400, "Billing Address is invalid or does not belong to the customer.");
                }
                var shippingAdd = await _context.Addresses.FindAsync(orctdto.ShippingAddressId);
                if (shippingAdd == null || shippingAdd.CustomerId != orctdto.CustomerId)
                {
                    return new ApiResponse<OrderResponseDTO>(400, "Shipping Address is invalid or does not belong to the customer.");
                }
                decimal totalBaseAmount = 0;
                decimal totalDiscountAmount = 0;
                decimal shippingCost = 10.00m; 
                decimal totalAmount = 0;

                string orderNumber = GenerateOrderNumber();
                var orderItems = new List<OrderItem>();

                foreach (var itemDto in orctdto.OrderItems)
                {
                    var product = await _context.Products.FindAsync(itemDto.ProductId);
                    if (product == null)
                    {
                        return new ApiResponse<OrderResponseDTO>(404, $"Product with ID {itemDto.ProductId} does not exist.");
                    }

                    if (product.StockQuantity < itemDto.Quantity)
                    {
                        return new ApiResponse<OrderResponseDTO>(400, $"Insufficient stock for product {product.Name}.");
                    }

                    decimal basePrice = itemDto.Quantity * product.Price;
                    decimal discount = (product.DiscountPercentage / 100.0m) * basePrice;
                    decimal totalPrice = basePrice - discount;

                    var orderItem = _mapper.Map<OrderItem>(itemDto);
                    //var orderItem = new OrderItem
                    //{
                    //    ProductId = product.Id,
                    //    Quantity = itemDto.Quantity,
                    //    UnitPrice = product.Price,
                    //    Discount = discount,
                    //    TotalPrice = totalPrice
                    //};

                    orderItems.Add(orderItem);

                    totalBaseAmount += basePrice;
                    totalDiscountAmount += discount;

                    product.StockQuantity -= itemDto.Quantity;
                    _context.Products.Update(product);
                }

                totalAmount = totalBaseAmount - totalDiscountAmount + shippingCost;
                var orderd = _mapper.Map<Order>(orctdto);
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    CustomerId = orctdto.CustomerId,
                    OrderDate = DateTime.UtcNow,
                    BillingAddressId = orctdto.BillingAddressID,
                    ShippingAddressId = orctdto.ShippingAddressId,
                    TotalBaseAmount = totalBaseAmount,
                    TotalDiscountAmount = totalDiscountAmount,
                    ShippingCost = shippingCost,
                    TotalAmount = totalAmount,
                    OrderStatus = OrderStatus.Pending,
                    OrderItems = orderItems
                };

                _context.Orders.Add(order);

                var cart = await _context.Carts.FirstOrDefaultAsync(c => c.CustomerId == orctdto.CustomerId && !c.IsCheckedOut);
                if (cart != null)
                {
                    cart.IsCheckedOut = true;
                    cart.UpdatedAt = DateTime.UtcNow;
                    _context.Carts.Update(cart);
                }

                await _context.SaveChangesAsync();

                var orderResponse = _mapper.Map<OrderResponseDTO>(order); 
                return new ApiResponse<OrderResponseDTO>(200, orderResponse);
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderResponseDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<OrderResponseDTO>> GetOrderByIDAsync(int Id)
        {
            try
            {
                var order = await _context.Orders.Include(o => o.OrderItems)
                    .ThenInclude(o=> o.Product)
                    .Include(o=> o.Customer)
                    .Include(o => o.BillingAddress)
                    .Include(o => o.ShippingAddress)
                    .FirstOrDefaultAsync(c => c.Id == Id);
                if (order == null)
                {
                    return new ApiResponse<OrderResponseDTO>(StatusCodes.Status404NotFound, "Order not found.");
                }
                var orderRes = _mapper.Map<OrderResponseDTO>(order);
                return new ApiResponse<OrderResponseDTO>(StatusCodes.Status200OK, orderRes);
            }
            catch(Exception ex)
            {
                return new ApiResponse<OrderResponseDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfimationDTO>> UpdateOrderAsync(OrderStatusDTO orderStatus)
        {
            try
            {
                var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderStatus.OrderId);
                if (order == null)
                {
                    return new ApiResponse<ConfimationDTO>(StatusCodes.Status404NotFound, "Order not found.");
                }
                var currentStatus = order.OrderStatus;
                var newStatus = orderStatus.OrderStatus;

                if (!AllowedStatusTransitions.TryGetValue(currentStatus, out var allowedStatuses))
                {
                    return new ApiResponse<ConfimationDTO>(500, "Current order status is invalid.");
                }
                if (!allowedStatuses.Contains(newStatus))
                {
                    return new ApiResponse<ConfimationDTO>(400, $"Cannot change order status from {currentStatus} to {newStatus}.");
                }

                order.OrderStatus = newStatus;
                await _context.SaveChangesAsync();

                var confirmation = new ConfimationDTO
                {
                    Message = $"Order Status with Id {orderStatus.OrderId} updated successfully."
                };
                return new ApiResponse<ConfimationDTO>(200, confirmation);
            
            }
            catch(Exception ex)
            {
                return new ApiResponse<ConfimationDTO>(500, $"An error occured {ex.Message}");
            }
        }

        //public async Task<ApiResponse<ConfimationDTO>> DeleteOrderAsync(int Id)
        //{
        //    try
        //    {
        //        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == Id);
        //    }
        //    catch(Exception ex )
        //    {
        //        return new ApiResponse<ConfimationDTO>(500, $"An error occured {ex.Message}");
        //    }
        //}

        public async Task<ApiResponse<IEnumerable<OrderResponseDTO>>> GetAllOrderAsync()
        {
            try
            {
                var orders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .Include(o => o.Customer)
                    .Include(o => o.BillingAddress)
                    .Include(o => o.ShippingAddress)
                    .AsNoTracking()
                    .ToListAsync();

                var ordersRes = _mapper.Map<IEnumerable<OrderResponseDTO>>(orders);
                return new ApiResponse<IEnumerable<OrderResponseDTO>>(StatusCodes.Status200OK, ordersRes);
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<OrderResponseDTO>> (500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<IEnumerable<OrderResponseDTO>>> GetOrderByCustomerIdAsync(int Id)
        {
            try
            {
                var orders = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .Include(o => o.Customer)
                    .Include(o => o.BillingAddress)
                    .Include(o => o.ShippingAddress)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(o => o.CustomerId == Id);
                    
                var ordersRes = _mapper.Map<IEnumerable<OrderResponseDTO>>(orders);
                return new ApiResponse<IEnumerable<OrderResponseDTO>>(StatusCodes.Status200OK, ordersRes);
            }
            catch(Exception ex )
            {
                return new ApiResponse<IEnumerable<OrderResponseDTO>>(500, $"An error occured {ex.Message}");
            }
        }
    }
}

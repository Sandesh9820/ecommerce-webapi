using AutoMapper;
using ECommerceWebApplication.Data;
using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.ProductDTOs;
using ECommerceWebApplication.Models;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerceWebApplication.Services
{
    public class ProductService: IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public ProductService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ApiResponse<ProductResponseDTO>> GetProductByIDAsync(int id)
        {
            try
            {
                var product = await _context.Products.FirstOrDefaultAsync(p => p.ID == id && p.IsAvailable);
                if (product == null)
                {
                    return new ApiResponse<ProductResponseDTO>(404, "Product not found.");
                }
                return new ApiResponse<ProductResponseDTO>(200,_mapper.Map<ProductResponseDTO>(product));
            }
            catch(Exception ex)
            {
                return new ApiResponse<ProductResponseDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductResponseDTO>> CreateProductAsync(ProductCreateDTO prddto)
        {
            try
            {
                if(await _context.Products.AnyAsync(p => p.Name.ToLower() == prddto.Name.ToLower()))
                {
                    return new ApiResponse<ProductResponseDTO>(400, "product already exist.");
                }
                if (!await _context.Categories.AnyAsync(c => c.Id == prddto.CategoryId))
                {
                    return new ApiResponse<ProductResponseDTO>(400, "Category does not exist.");
                }
                var product = _mapper.Map<Product>(prddto);
                product.IsAvailable = true;
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
                return new ApiResponse<ProductResponseDTO>(200, _mapper.Map<ProductResponseDTO>(product));
            }
            catch(Exception ex)
            {
                return new ApiResponse<ProductResponseDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<ProductUpdateDTO>> UpdateProductAsync(ProductUpdateDTO prddto)
        {
            try
            {
                var product = await _context.Products.FirstOrDefaultAsync(p => p.ID == prddto.ID && p.IsAvailable);
                if (product == null)
                {
                    return new ApiResponse<ProductUpdateDTO>(404, "Product is not found.");
                }
                var prd = _mapper.Map<Product>(prddto);
                _context.Products.Update(prd);
                await _context.SaveChangesAsync();
                return new ApiResponse<ProductUpdateDTO>(200, _mapper.Map<ProductUpdateDTO>(prd));
            }
            catch( Exception ex )
            {
                return new ApiResponse<ProductUpdateDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfimationDTO>> DeleteProductAsync(int id)
        {
            try
            {
                var product = await _context.Products
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.ID ==id && p.IsAvailable);

                if (product == null)
                {
                    return new ApiResponse<ConfimationDTO>(404, "Product not found.");
                }
                //_context.Products .Remove(product);
                product.IsAvailable = false;
                await _context.SaveChangesAsync();
                return new ApiResponse<ConfimationDTO>(200, "product deleted successfully");
            }
            catch(Exception ex)
            {
                return new ApiResponse<ConfimationDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<IEnumerable<ProductResponseDTO>>> GetAllProductsAsync()
        {
            try
            {
                var products = await _context.Products.AsNoTracking()
                    .Where(p =>  p.IsAvailable)
                    .ToListAsync();
                if (products == null)
                {
                    return new ApiResponse<IEnumerable<ProductResponseDTO>>(404, "No Product available.");
                }
                return new ApiResponse<IEnumerable<ProductResponseDTO>>(200,_mapper.Map<IEnumerable<ProductResponseDTO>>(products));
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<ProductResponseDTO>>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<IEnumerable<ProductResponseDTO>>> GetProductsByCategoryAsync (int categoryId)
        {
            try
            {
                var products = await _context.Products.AsNoTracking()
                    .Include(p => p.Category)
                    .Where(p => p.CategoryId == categoryId && p.IsAvailable)
                    .ToListAsync();

                return new ApiResponse<IEnumerable<ProductResponseDTO>>(200, _mapper.Map<IEnumerable<ProductResponseDTO>>(products));
            }
            catch (Exception ex)
            {
                return new ApiResponse<IEnumerable<ProductResponseDTO>>(StatusCodes.Status500InternalServerError, $"An error occured {ex.Message}");
            }
        }
        public async Task<ApiResponse<ConfimationDTO>> ChnageProductStatusAsync(ProductStatusUpdateDTO prdstsdto)
        {
            try
            {
                var product = await _context.Products.AsNoTracking()
                    .FirstOrDefaultAsync(p => p.ID == prdstsdto.ProductId);
                if (product == null)
                {
                    return new ApiResponse<ConfimationDTO>(StatusCodes.Status404NotFound, "Product Not Found.");
                }
                product.IsAvailable = prdstsdto.IsAvailable;
                _context.Products.Update(product);
                await _context.SaveChangesAsync();

                return new ApiResponse<ConfimationDTO>(200, "Product Updated successfully.");
            }
            catch (Exception ex)
            {
                return new ApiResponse<ConfimationDTO>(500, $"An error occured {ex.Message}");
            }
        }
    }
}

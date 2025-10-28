using AutoMapper;
using ECommerceWebApplication.Data;
using ECommerceWebApplication.DTOs;
using ECommerceWebApplication.DTOs.CategoryDTOs;
using ECommerceWebApplication.DTOs.CustomerDTOs;
using ECommerceWebApplication.DTOs.ProductDTOs;
using ECommerceWebApplication.Models;
using ECommerceWebApplication.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace ECommerceWebApplication.Services
{
    public class CategoryService: ICategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public CategoryService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper; 
        }
        public async Task<ApiResponse<CategoryResponseDTO>> CreateCategoryAsync(CategoryCreateDTO createdto)
        {
            try
            {
                if (await _context.Categories.AnyAsync(c => c.CategoryName.ToLower() == createdto.CategoryName.ToLower()))
                {
                    return new ApiResponse<CategoryResponseDTO>(404, "Category already exist.");
                }
                var category = _mapper.Map<Category>(createdto);
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                return new ApiResponse<CategoryResponseDTO>(200, _mapper.Map<CategoryResponseDTO>(category));
            }
            catch(Exception ex)
            {
                return new ApiResponse<CategoryResponseDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<CategoryResponseDTO>> GetCategoryByIDAsync(int id)
        {
            try
            {
                var category = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
                if (category == null)
                {
                    return new ApiResponse<CategoryResponseDTO>(404, "category not found.");
                }
                return new ApiResponse<CategoryResponseDTO>(200, _mapper.Map<CategoryResponseDTO>(category));
            }
            catch(Exception ex)
            {
                return new ApiResponse<CategoryResponseDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<CategoryUpdateDTO>> CategoryUpdateAsync(CategoryUpdateDTO catdto)
        {
            try
            {
                var category = await _context.Categories.FindAsync(catdto.Id);
                if (category == null)
                {
                    return new ApiResponse<CategoryUpdateDTO>(404, "category not found.");
                }
                _mapper.Map(catdto, category);
                _context.Categories.Update(category);
                await _context.SaveChangesAsync();

                return new ApiResponse<CategoryUpdateDTO>(200, _mapper.Map<CategoryUpdateDTO>(category));
            }
            catch(Exception ex)
            {
                return new ApiResponse<CategoryUpdateDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<ConfimationDTO>> DeleteCategoryByIdAsync(int Id)
        {
            try
            {
                var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == Id);
                if (category == null)
                {
                    return new ApiResponse<ConfimationDTO>(404, "category not found.");
                }
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                return new ApiResponse<ConfimationDTO>(200, "Category deleted successfully.");
            }
            catch(Exception ex)
            {
                return new ApiResponse<ConfimationDTO>(500, $"An error occured {ex.Message}");
            }
        }

        public async Task<ApiResponse<IEnumerable<CategoryResponseDTO>>> GetAllCategory()
        {
            try
            {
                var category = await _context.Categories.AsNoTracking()
                    .ToListAsync();
                if (category == null)
                {
                    return new ApiResponse<IEnumerable<CategoryResponseDTO>>(404, "No categories found.");
                }
                return new ApiResponse<IEnumerable<CategoryResponseDTO>>(200, _mapper.Map<IEnumerable<CategoryResponseDTO>>(category));
            }
            catch(Exception ex)
            {
                return new ApiResponse<IEnumerable<CategoryResponseDTO>>(500, $"An error occured {ex.Message}");
            }
        }
    } 
}

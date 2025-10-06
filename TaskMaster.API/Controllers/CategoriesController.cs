using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskMaster.API.DTOs.Categories;
using TaskMaster.API.Models;
using TaskMaster.API.Repository;

namespace TaskMaster.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoriesController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (category.ApplicationUserId != userId)
                return Forbid();

            var categoryResponse = new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name
            };

            return Ok(categoryResponse);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId == null)
            {
                return Unauthorized();
            }

            var categories = await _categoryRepository.GetAllAsync(userId);
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest createCategoryRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found in token");
            }

            var category = new Category
            {
                Name = createCategoryRequest.Name,
                ApplicationUserId = userId
            };

            var newCategory = await _categoryRepository.CreateAsync(category);

            var categoryResponse = new CategoryResponse
            {
                Id = newCategory.Id,
                Name = newCategory.Name
            };

            return CreatedAtAction(
                nameof(GetById),
                new { id = newCategory.Id },
                categoryResponse);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateCategoryRequest createCategoryRequest)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized("User ID not found in token");
            }

            var existingCategory = await _categoryRepository.GetByIdAsync(id, false);
            if (existingCategory == null)
            {
                return NotFound();
            }

            if (existingCategory.ApplicationUserId != userId)
            {
                return Forbid();
            }

            var newCategory = new Category
            {
                Id = existingCategory.Id,
                Name = createCategoryRequest.Name,
                ApplicationUserId = existingCategory.ApplicationUserId
            };

            await _categoryRepository.UpdateAsync(newCategory);

            return NoContent();
        }
    }
}

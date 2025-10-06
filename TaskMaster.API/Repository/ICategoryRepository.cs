using TaskMaster.API.DTOs.Categories;
using TaskMaster.API.Models;

namespace TaskMaster.API.Repository
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(int id, bool? tracking = true);
        Task<IEnumerable<CategoryResponse>> GetAllAsync(string userId);
        Task<Category> CreateAsync(Category category);
        System.Threading.Tasks.Task UpdateAsync(Category category);
    }
}

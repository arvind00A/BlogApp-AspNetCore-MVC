using BlogApp.Models;

namespace BlogApp.Services
{
    public interface IBlogService
    {
        Task<IEnumerable<Blog>> GetAllAsync();

        Task<Blog> GetbyIdAsync(int id);

        Task<Blog> AddAsync(Blog blog);

        Task<Blog> UpdateAsync(Blog blog);

        Task<bool> DeleteAsync(int id);
    }
}

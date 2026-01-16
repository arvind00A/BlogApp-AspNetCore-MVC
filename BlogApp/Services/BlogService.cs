using BlogApp.Data;
using BlogApp.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Services
{
    public class BlogService : IBlogService
    {
        private readonly ApplicationDbContext _applicationContext;
        public BlogService(ApplicationDbContext context)
        {
            _applicationContext = context;
        }


        public async Task<IEnumerable<Blog>> GetAllAsync()
        {
            var blogs = await _applicationContext.Blogs.ToListAsync();
            return blogs;
        }

        public async Task<Blog> GetbyIdAsync(int id)
        {
            var blog = await _applicationContext.Blogs.FirstOrDefaultAsync(x => x.Id == id);
            if (blog == null)
            {
                return null;
            }
            return blog;
        }

        public async Task<Blog> AddAsync(Blog blog)
        {
            blog.CreatedAt = DateTime.Now;
            await _applicationContext.Blogs.AddAsync(blog);
            await _applicationContext.SaveChangesAsync();
            return blog;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var blog = await _applicationContext.Blogs.FirstOrDefaultAsync(b => b.Id == id);
            if (blog == null)
            {
                return false;
            }

            _applicationContext.Blogs.Remove(blog);
            await _applicationContext.SaveChangesAsync();
            return true;
        }

        

        

        public async Task<Blog> UpdateAsync(Blog blog)
        {
            var data = await _applicationContext.Blogs.FindAsync(blog.Id);
            if (data == null)
                return null;

            data.Title = blog.Title;
            data.Content = blog.Content;
            await _applicationContext.SaveChangesAsync();
            return blog;
        }
    }
}

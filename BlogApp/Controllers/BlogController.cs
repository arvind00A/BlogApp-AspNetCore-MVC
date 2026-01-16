using BlogApp.Models;
using BlogApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogApp.Controllers
{
    public class BlogController : Controller
    {
        private IBlogService _blogService;
        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }


        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 3;
            var blogs = await _blogService.GetAllAsync();
            int totalPages = blogs.Count();
            var blogData = blogs.Skip((page - 1) * pageSize).Take(pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalPages / pageSize);
            return View(blogData);
        }

        // GET: blog/details/3
        public async Task<IActionResult> Details(int id)
        {
            var blog = await _blogService.GetbyIdAsync(id);
            if (blog == null)
            {
                return NotFound();
            }
            return View(blog);
        }



        // GET: blog/Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }


        // POST: blog/Create
        [HttpPost]
        public async Task<IActionResult> Create(Blog blog)
        {
            if (ModelState.IsValid)
            {
                await _blogService.AddAsync(blog);
                return RedirectToAction("Index");
            }
            return View(blog);
        }

        // GET: blog/Edit/2
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var blog = await _blogService.GetbyIdAsync(id);
            if (blog == null)
            {
                return NotFound();
            }
            return View(blog);
        }


        // POST: blog/Edit/2
        [HttpPost]
        public async Task<IActionResult> Edit(Blog blog)
        {
            if (ModelState.IsValid)
            {
                await _blogService.UpdateAsync(blog);
                return RedirectToAction("Index");
            }
            return View(blog);
        }

        // GET: blog/Delete/5
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var blog = await _blogService.GetbyIdAsync(id);
            if (blog == null)
            {
                return NotFound();
            }
            return View(blog);
        }

        // POST: blog/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _blogService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }
            TempData["Deleted"] = "Your data is deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}

using System.Reflection.Metadata;
using BlogApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BlogApp.Controllers
{
    public class BlogController : Controller
    {
        static List<Blog> blogs = new List<Blog>();

        public IActionResult Index()
        {
            return View(blogs);
        }

        public IActionResult Delete(int id)
        {
            var blog = blogs.Find(b => b.Id == id);

            if (blog != null)
            {
                blogs.Remove(blog);
            }

            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
            var blog = blogs.Find(b => b.Id == id);
            return View(blog);
        }

        [HttpPost]
        public IActionResult Edit(Blog blog)
        {
            var existingBlog = blogs.Find(b => b.Id == blog.Id);

            if (existingBlog != null)
            {
                existingBlog.Title = blog.Title;
                existingBlog.Content = blog.Content;
            }

            return RedirectToAction("Index");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Blog blog)
        {
            blog.Id = blogs.Count + 1;
            blog.CreatedDate = DateTime.Now;

            blogs.Add(blog);

            return RedirectToAction("Index");
        }
    }
}

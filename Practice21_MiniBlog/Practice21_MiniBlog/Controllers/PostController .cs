using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Practice21_MiniBlog.Data;
using Practice21_MiniBlog.Models;
using System.Linq;

namespace Practice21_MiniBlog.Controllers

{
    public class PostController : Controller
    {
        private readonly BlogContext _context;

        public PostController(BlogContext context)
        {
            _context = context;
        }

        // Список постов
        public IActionResult Index()
        {
            var posts = _context.Posts.ToList();
            return View(posts);
        }

        // Подробнее
        public IActionResult Details(int id)
        {
            var post = _context.Posts.Find(id);
            if (post == null) return NotFound();
            return View(post);
        }

        // Создание GET
        public IActionResult Create()
        {
            return View();
        }

        // Создание POST
        [HttpPost]
        public IActionResult Create(Post model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Posts.Add(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Редактирование GET
        public IActionResult Edit(int id)
        {
            var post = _context.Posts.Find(id);
            if (post == null) return NotFound();
            return View(post);
        }

        // Редактирование POST
        [HttpPost]
        public IActionResult Edit(Post model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Posts.Update(model);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // Удаление GET
        public IActionResult Delete(int id)
        {
            var post = _context.Posts.Find(id);
            if (post == null) return NotFound();
            return View(post);
        }

        // Удаление POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var post = _context.Posts.Find(id);
            if (post == null) return NotFound();

            _context.Posts.Remove(post);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}


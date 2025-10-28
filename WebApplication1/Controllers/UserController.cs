using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserController : Controller
    {
        private static Repository _repository = new Repository();
        public IActionResult Index()
        {
            return View(_repository.GetAll());
        }
        [HttpPost]
        public IActionResult Add(User user)
        {
            _repository.Add(user);
            return RedirectToAction("Index");
        }
        public IActionResult Remove(int id)
        {
            var user = _repository.GetById(id);
            if (user != null)
            {
                _repository.Remove(user);
            }
            return RedirectToAction("Index");
        }
        public IActionResult Search(string firstName, string lastName)
        {
            var users = _repository.GetByFullName(firstName, lastName).ToList();
            return View(users);
        }
    }
}
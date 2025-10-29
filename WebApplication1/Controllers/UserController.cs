using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UserController : Controller
    {
        private static IRepository<User> _repository { get; set; }
        public UserController(IRepository<User> repository)
        {
            _repository = repository;
        }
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
        [HttpPost]
        public IActionResult Update(User input)
        {
            var user = _repository.GetById(input.Id);
            user.FirstName = input.FirstName;
            user.LastName = input.LastName;
            return RedirectToAction("Index");
        }
        public IActionResult Search(string firstName, string lastName)
        {
            var users = _repository.GetByFullName(firstName, lastName).ToList();
            return View(users);
        }
    }
}
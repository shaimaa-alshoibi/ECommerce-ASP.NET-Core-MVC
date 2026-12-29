using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Project.Context;
using MVC_Project.Models;

namespace MVC_Project.Controllers
{
    public class CustomerController : Controller
    {
        private readonly EComerceDbContext _dbContext;

        public CustomerController(EComerceDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IActionResult Index()
        {
            var customers = _dbContext.Customers.ToList();
            return View(customers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            _dbContext.Customers.Add(customer);
            _dbContext.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var customer = _dbContext.Customers.Find(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }
    
        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            var existingCustomer = _dbContext.Customers.Find(customer.Id);

            if (existingCustomer == null)
            {
                return NotFound();
            }

            existingCustomer.FullName = customer.FullName;
            existingCustomer.Email = customer.Email;

            _dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var customer = _dbContext.Customers.Find(id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        public IActionResult Delete(Customer customer)
        {
            _dbContext.Customers.Remove(customer);
            _dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}

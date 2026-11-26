using Asia.Models;
using Asia.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace CustomerManagementSystemAsia.Areas.Admin.Controllers
{
    [Route("Admin/Customer/Index")]
    public class CustomerController : Controller
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerController(ICustomerRepository db)
        {
            _customerRepo = db;
        }

        public IActionResult Index()
        {
            List<Customer> objCustomerList = _customerRepo.GetAll().ToList();
            return View(objCustomerList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Customer obj)
        {
            if (ModelState.IsValid)
            {
                _customerRepo.Add(obj);
                _customerRepo.Save();
                TempData["success"] = "Customer created successfully";
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Edit(int? customerId)
        {
            if (customerId == null || !customerId.HasValue)
            {
                return NotFound();
            }

            Customer customerFromDb = _customerRepo.Get(u => u.CustomerID == customerId);
            if (customerFromDb == null)
            {
                return NotFound();
            }
            return View(customerFromDb);
        }

        [HttpPost]
        public IActionResult Edit(Customer obj)
        {
            if (ModelState.IsValid)
            {
                _customerRepo.Update(obj);
                _customerRepo.Save();
                TempData["success"] = "Customer updated successfully";
                return RedirectToAction("Index");
            }
            return View();
        }

        public IActionResult Delete(int? customerId)
        {
            if (customerId == null || customerId == 0)
            {
                return NotFound();
            }

            Customer customerFromDb = _customerRepo.Get(u => u.CustomerID == customerId);
            if (customerFromDb == null)
            {
                return NotFound();
            }
            return View(customerFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? customerId)
        {
            Customer obj = _customerRepo.Get(u => u.CustomerID == customerId);
            if (obj == null)
            {
                return NotFound();
            }

            _customerRepo.Remove(obj);
            _customerRepo.Save();
            TempData["success"] = "Customer deleted successfully";

            return RedirectToAction("Index");
        }
        public IActionResult Details()
        {
            List<Customer> objCustomerList = _customerRepo.GetAll().ToList();
            return View(objCustomerList);
        }
    }
}

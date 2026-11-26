using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace ServiceHistoryManagementSystemAsia.Areas.Admin.Controllers
{
    public class ServiceHistoryController : Controller
    {
        private readonly IServiceHistoryRepository _servicehistoryrepo;

        public ServiceHistoryController(IServiceHistoryRepository db) //: base(db)
        {
            _servicehistoryrepo = db;
        }

        public IActionResult Index()

        {
            List<ServiceHistory> objServiceHistoryList = _servicehistoryrepo.GetAll().ToList();


            return View(objServiceHistoryList);
        }

        public IActionResult Create()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult Create(ServiceHistory obj)
        {


            if (ModelState.IsValid)
            {
                _servicehistoryrepo.Add(obj);
                _servicehistoryrepo.Save();
                TempData["success"] = "ServiceHistory created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? ServiceHistoryID)
        {
            if (ServiceHistoryID == null || ServiceHistoryID == 0)
            {
                return NotFound();
            }

            ServiceHistory? servicehistoryFromDb = _servicehistoryrepo.Get(u => u.ServiceHistoryID == ServiceHistoryID);
            //ServiceHistory? servicehistoryFromDb = _servicehistoryRepo.FirstOrDefault(u=>u.ServiceHistoryID)
            if (servicehistoryFromDb == null)
            {
                return NotFound();
            }
            return View(servicehistoryFromDb);
        }
        [HttpPost]
        public IActionResult Edit(ServiceHistory obj)
        {




            if (ModelState.IsValid)
            {
                _servicehistoryrepo.Update(obj);
                _servicehistoryrepo.Save();
                TempData["success"] = "ServiceHistory updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? ServiceHistoryID)
        {
            if (ServiceHistoryID == null || ServiceHistoryID == 0)
            {
                return NotFound();
            }

            ServiceHistory? servicehistoryFromDb = _servicehistoryrepo.Get(u => u.ServiceHistoryID == ServiceHistoryID);

            if (servicehistoryFromDb == null)
            {
                return NotFound();
            }
            return View(servicehistoryFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? ServiceHistoryID)
        {
            ServiceHistory? obj = _servicehistoryrepo.Get(u => u.ServiceHistoryID == ServiceHistoryID);

            if (obj == null)
            {
                return NotFound();
            }

            _servicehistoryrepo.Remove(obj);
            _servicehistoryrepo.Save();
            TempData["success"] = "ServiceHistory Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


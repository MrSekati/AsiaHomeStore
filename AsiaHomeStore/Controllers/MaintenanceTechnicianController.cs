using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace MaintenanceTechnicianManagementSystemAsia.Areas.Admin.Controllers
{
    public class MaintenanceTechnicianController : Controller
    {
        private readonly IMaintenanceTechnicianRepository _maintenancetechnicianrepo;

        public MaintenanceTechnicianController(IMaintenanceTechnicianRepository db) //: base(db)
        {
            _maintenancetechnicianrepo = db;
        }

        public IActionResult Index()

        {
            List<MaintenanceTechnician> objMaintenanceTechnicianList = _maintenancetechnicianrepo.GetAll().ToList();


            return View(objMaintenanceTechnicianList);
        }

        public IActionResult Create()
        {
            




            return View();
        }
        [HttpPost]
        public IActionResult Create(MaintenanceTechnician obj)
        {


            if (ModelState.IsValid)
            {
                _maintenancetechnicianrepo.Add(obj);
                _maintenancetechnicianrepo.Save();
                TempData["success"] = "MaintenanceTechnician created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? MaintenanceTechnicianID)
        {
            if (MaintenanceTechnicianID == null || MaintenanceTechnicianID == 0)
            {
                return NotFound();
            }

            MaintenanceTechnician? maintenancetechnicianFromDb = _maintenancetechnicianrepo.Get(u => u.MaintenanceTechnicianID == MaintenanceTechnicianID);
            //MaintenanceTechnician? maintenancetechnicianFromDb = _maintenancetechnicianRepo.FirstOrDefault(u=>u.MaintenanceTechnicianID)
            if (maintenancetechnicianFromDb == null)
            {
                return NotFound();
            }
            return View(maintenancetechnicianFromDb);
        }
        [HttpPost]
        public IActionResult Edit(MaintenanceTechnician obj)
        {




            if (ModelState.IsValid)
            {
                _maintenancetechnicianrepo.Update(obj);
                _maintenancetechnicianrepo.Save();
                TempData["success"] = "MaintenanceTechnician updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? MaintenanceTechnicianID)
        {
            if (MaintenanceTechnicianID == null || MaintenanceTechnicianID == 0)
            {
                return NotFound();
            }

            MaintenanceTechnician? maintenancetechnicianFromDb = _maintenancetechnicianrepo.Get(u => u.MaintenanceTechnicianID == MaintenanceTechnicianID);

            if (maintenancetechnicianFromDb == null)
            {
                return NotFound();
            }
            return View(maintenancetechnicianFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? MaintenanceTechnicianID)
        {
            MaintenanceTechnician? obj = _maintenancetechnicianrepo.Get(u => u.MaintenanceTechnicianID == MaintenanceTechnicianID);

            if (obj == null)
            {
                return NotFound();
            }

            _maintenancetechnicianrepo.Remove(obj);
            _maintenancetechnicianrepo.Save();
            TempData["success"] = "MaintenanceTechnician Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


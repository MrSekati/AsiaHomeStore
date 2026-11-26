using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FridgeMaintenanceRequestManagementSystemAsia.Areas.Admin.Controllers
{
    public class FridgeMaintenanceRequestController : Controller
    {
        private readonly IFridgeMaintenanceRequestRepository _fridgemaintenancerequestrepo;
        private readonly IMaintenanceTechnicianRepository _technicianRepo; // Repository for Maintenance Technicians

        public FridgeMaintenanceRequestController(IFridgeMaintenanceRequestRepository db, IMaintenanceTechnicianRepository technicianRepo)
        {
            _fridgemaintenancerequestrepo = db;
            _technicianRepo = technicianRepo; // Initialize the technician repository
        }

        public IActionResult Index()
        {
            List<FridgeMaintenanceRequest> objFridgeMaintenanceRequestList = _fridgemaintenancerequestrepo.GetAll().ToList();
            return View(objFridgeMaintenanceRequestList);
        }

        public IActionResult Create()
        {
            ViewBag.TechnicianID = new SelectList(_technicianRepo.GetAll(), "TechnicianID", "Name"); // Populate dropdown
            return View();
        }

        [HttpPost]
        public IActionResult Create(FridgeMaintenanceRequest obj)
        {
            if (ModelState.IsValid)
            {
                _fridgemaintenancerequestrepo.Add(obj);
                _fridgemaintenancerequestrepo.Save();
                TempData["success"] = "Fridge Maintenance Request created successfully";
                return RedirectToAction("Index");
            }

            ViewBag.TechnicianID = new SelectList(_technicianRepo.GetAll(), "TechnicianID", "Name", obj.TechnicianID); // Maintain selected value
            return View(obj); // Return model for validation messages
        }

        public IActionResult Edit(int? RequestID)
        {
            if (RequestID == null || RequestID == 0)
            {
                return NotFound();
            }

            FridgeMaintenanceRequest? fridgemaintenancerequestFromDb = _fridgemaintenancerequestrepo.Get(u => u.RequestID == RequestID);
            if (fridgemaintenancerequestFromDb == null)
            {
                return NotFound();
            }

            ViewBag.TechnicianID = new SelectList(_technicianRepo.GetAll(), "TechnicianID", "Name", fridgemaintenancerequestFromDb.TechnicianID); // Set selected value
            return View(fridgemaintenancerequestFromDb);
        }

        [HttpPost]
        public IActionResult Edit(FridgeMaintenanceRequest obj)
        {
            if (ModelState.IsValid)
            {
                _fridgemaintenancerequestrepo.Update(obj);
                _fridgemaintenancerequestrepo.Save();
                TempData["success"] = "Fridge Maintenance Request updated successfully";
                return RedirectToAction("Index");
            }

            ViewBag.TechnicianID = new SelectList(_technicianRepo.GetAll(), "TechnicianID", "Name", obj.TechnicianID); // Maintain selected value
            return View(obj); // Return model for validation messages
        }

        public IActionResult Delete(int? RequestID)
        {
            if (RequestID == null || RequestID == 0)
            {
                return NotFound();
            }

            FridgeMaintenanceRequest? fridgemaintenancerequestFromDb = _fridgemaintenancerequestrepo.Get(u => u.RequestID == RequestID);
            if (fridgemaintenancerequestFromDb == null)
            {
                return NotFound();
            }

            return View(fridgemaintenancerequestFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? RequestID)
        {
            FridgeMaintenanceRequest? obj = _fridgemaintenancerequestrepo.Get(u => u.RequestID == RequestID);
            if (obj == null)
            {
                return NotFound();
            }

            _fridgemaintenancerequestrepo.Remove(obj);
            _fridgemaintenancerequestrepo.Save();
            TempData["success"] = "Fridge Maintenance Request deleted successfully";
            return RedirectToAction("Index");
        }
    }
}

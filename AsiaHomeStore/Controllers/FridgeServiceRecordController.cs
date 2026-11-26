using Asia.Models;
using Asia.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace FridgeServiceRecordManagementSystemAsia.Areas.Admin.Controllers
{
    public class FridgeServiceRecordController : Controller
    {
        private readonly IFridgeServiceRecordRepository _fridgeservicerecordrepo;

        public FridgeServiceRecordController(IFridgeServiceRecordRepository repo)
        {
            _fridgeservicerecordrepo = repo;
        }

        // Index action to list all service records
        public IActionResult Index()
        {
            List<FridgeServiceRecord> objFridgeServiceRecordList = _fridgeservicerecordrepo.GetAll().ToList();
            return View(objFridgeServiceRecordList);
        }

        // Create action (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Create action (POST)
        [HttpPost]
        public IActionResult Create(FridgeServiceRecord obj)
        {
            if (ModelState.IsValid)
            {
                _fridgeservicerecordrepo.Add(obj);
                _fridgeservicerecordrepo.Save();
                TempData["success"] = "Fridge Service Record created successfully.";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        // Edit action (GET)
        public IActionResult Edit(int? ServiceRecordID)
        {
            if (ServiceRecordID == null || ServiceRecordID == 0)
            {
                return NotFound();
            }

            FridgeServiceRecord? fridgeservicerecordFromDb = _fridgeservicerecordrepo.Get(u => u.ServiceRecordID == ServiceRecordID);
            if (fridgeservicerecordFromDb == null)
            {
                return NotFound();
            }
            return View(fridgeservicerecordFromDb);
        }

        // Edit action (POST)
        [HttpPost]
        public IActionResult Edit(FridgeServiceRecord obj)
        {
            if (ModelState.IsValid)
            {
                _fridgeservicerecordrepo.Update(obj);
                _fridgeservicerecordrepo.Save();
                TempData["success"] = "Fridge Service Record updated successfully.";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        // Delete action (GET)
        public IActionResult Delete(int? ServiceRecordID)
        {
            if (ServiceRecordID == null || ServiceRecordID == 0)
            {
                return NotFound();
            }

            FridgeServiceRecord? fridgeservicerecordFromDb = _fridgeservicerecordrepo.Get(u => u.ServiceRecordID == ServiceRecordID);
            if (fridgeservicerecordFromDb == null)
            {
                return NotFound();
            }
            return View(fridgeservicerecordFromDb);
        }

        // Delete action (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? ServiceRecordID)
        {
            FridgeServiceRecord? obj = _fridgeservicerecordrepo.Get(u => u.ServiceRecordID == ServiceRecordID);
            if (obj == null)
            {
                return NotFound();
            }

            _fridgeservicerecordrepo.Remove(obj);
            _fridgeservicerecordrepo.Save();
            TempData["success"] = "Fridge Service Record deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}

using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace MaintenanceRecordManagementSystemAsia.Areas.Admin.Controllers
{
    public class MaintenanceRecordController : Controller
    {
        private readonly IMaintenanceRecordRepository _maintenancerecordrepo;

        public MaintenanceRecordController(IMaintenanceRecordRepository db) //: base(db)
        {
            _maintenancerecordrepo = db;
        }

        public IActionResult Index()

        {
            List<MaintenanceRecord> objMaintenanceRecordList = _maintenancerecordrepo.GetAll().ToList();


            return View(objMaintenanceRecordList);
        }

        public IActionResult Create()
        {
           
            return View();
        }
        [HttpPost]
        public IActionResult Create(MaintenanceRecord obj)
        {


            if (ModelState.IsValid)
            {
                _maintenancerecordrepo.Add(obj);
                _maintenancerecordrepo.Save();
                TempData["success"] = "Maintenance Record created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? MaintenanceRecordID)
        {
            if (MaintenanceRecordID == null || MaintenanceRecordID == 0)
            {
                return NotFound();
            }

            MaintenanceRecord? maintenancerecordFromDb = _maintenancerecordrepo.Get(u => u.RecordID == MaintenanceRecordID);
            //MaintenanceRecord? maintenancerecordFromDb = _maintenancerecordRepo.FirstOrDefault(u=>u.MaintenanceRecordID)
            if (maintenancerecordFromDb == null)
            {
                return NotFound();
            }
            return View(maintenancerecordFromDb);
        }
        [HttpPost]
        public IActionResult Edit(MaintenanceRecord obj)
        {




            if (ModelState.IsValid)
            {
                _maintenancerecordrepo.Update(obj);
                _maintenancerecordrepo.Save();
                TempData["success"] = "MaintenanceRecord updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? MaintenanceRecordID)
        {
            if (MaintenanceRecordID == null || MaintenanceRecordID == 0)
            {
                return NotFound();
            }

            MaintenanceRecord? maintenancerecordFromDb = _maintenancerecordrepo.Get(u => u.RecordID == MaintenanceRecordID);

            if (maintenancerecordFromDb == null)
            {
                return NotFound();
            }
            return View(maintenancerecordFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? MaintenanceRecordID)
        {
            MaintenanceRecord? obj = _maintenancerecordrepo.Get(u => u.RecordID == MaintenanceRecordID);

            if (obj == null)
            {
                return NotFound();
            }

            _maintenancerecordrepo.Remove(obj);
            _maintenancerecordrepo.Save();
            TempData["success"] = "MaintenanceRecord Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


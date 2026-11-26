using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace MaintenanceReportManagementSystemAsia.Areas.Admin.Controllers
{
    public class MaintenanceReportController : Controller
    {
        private readonly IMaintenanceReportRepository _maintenancereportrepo;

        public MaintenanceReportController(IMaintenanceReportRepository db) //: base(db)
        {
            _maintenancereportrepo = db;
        }

        public IActionResult Index()

        {
            List<MaintenanceReport> objMaintenanceReportList = _maintenancereportrepo.GetAll().ToList();


            return View(objMaintenanceReportList);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(MaintenanceReport obj)
        {


            if (ModelState.IsValid)
            {
                _maintenancereportrepo.Add(obj);
                _maintenancereportrepo.Save();
                TempData["success"] = "MaintenanceReport created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? MaintenanceReportID)
        {
            if (MaintenanceReportID == null || MaintenanceReportID == 0)
            {
                return NotFound();
            }

            MaintenanceReport? maintenancereportFromDb = _maintenancereportrepo.Get(u => u.ReportID == MaintenanceReportID);
            //MaintenanceReport? maintenancereportFromDb = _maintenancereportRepo.FirstOrDefault(u=>u.MaintenanceReportID)
            if (maintenancereportFromDb == null)
            {
                return NotFound();
            }
            return View(maintenancereportFromDb);
        }
        [HttpPost]
        public IActionResult Edit(MaintenanceReport obj)
        {




            if (ModelState.IsValid)
            {
                _maintenancereportrepo.Update(obj);
                _maintenancereportrepo.Save();
                TempData["success"] = "MaintenanceReport updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? MaintenanceReportID)
        {
            if (MaintenanceReportID == null || MaintenanceReportID == 0)
            {
                return NotFound();
            }

            MaintenanceReport? maintenancereportFromDb = _maintenancereportrepo.Get(u => u.ReportID == MaintenanceReportID);

            if (maintenancereportFromDb == null)
            {
                return NotFound();
            }
            return View(maintenancereportFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? MaintenanceReportID)
        {
            MaintenanceReport? obj = _maintenancereportrepo.Get(u => u.ReportID == MaintenanceReportID);

            if (obj == null)
            {
                return NotFound();
            }

            _maintenancereportrepo.Remove(obj);
            _maintenancereportrepo.Save();
            TempData["success"] = "MaintenanceReport Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


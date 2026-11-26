using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace MaintenanceScheduleManagementSystemAsia.Areas.Admin.Controllers
{
    public class MaintenanceScheduleController : Controller
    {
        private readonly IMaintenanceScheduleRepository _maintenanceschedulerepo;

        public MaintenanceScheduleController(IMaintenanceScheduleRepository db) //: base(db)
        {
            _maintenanceschedulerepo = db;
        }

        public IActionResult Index()

        {
            List<MaintenanceSchedule> objMaintenanceScheduleList = _maintenanceschedulerepo.GetAll().ToList();


            return View(objMaintenanceScheduleList);
        }

        public IActionResult Create()
        {
            //IEnumerable<SelectListItem> MaintenanceScheduleTypeList = _maintenanceschedulerepo.GetAll().ToList().Select(u => new SelectListItem
            //{
            //    Text = u.MaintenanceScheduleStatus,
            //    Value = u.MaintenanceScheduleID.ToString()
            //});

            //ViewBag.MaintenanceScheduleTypeList = MaintenanceScheduleTypeList;



            return View();
        }
        [HttpPost]
        public IActionResult Create(MaintenanceSchedule obj)
        {


            if (ModelState.IsValid)
            {
                _maintenanceschedulerepo.Add(obj);
                _maintenanceschedulerepo.Save();
                TempData["success"] = "MaintenanceSchedule created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? MaintenanceScheduleID)
        {
            if (MaintenanceScheduleID == null || MaintenanceScheduleID == 0)
            {
                return NotFound();
            }

            MaintenanceSchedule? maintenancescheduleFromDb = _maintenanceschedulerepo.Get(u => u.ScheduleID == MaintenanceScheduleID);
            //MaintenanceSchedule? maintenancescheduleFromDb = _maintenancescheduleRepo.FirstOrDefault(u=>u.MaintenanceScheduleID)
            if (maintenancescheduleFromDb == null)
            {
                return NotFound();
            }
            return View(maintenancescheduleFromDb);
        }
        [HttpPost]
        public IActionResult Edit(MaintenanceSchedule obj)
        {




            if (ModelState.IsValid)
            {
                _maintenanceschedulerepo.Update(obj);
                _maintenanceschedulerepo.Save();
                TempData["success"] = "MaintenanceSchedule updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? MaintenanceScheduleID)
        {
            if (MaintenanceScheduleID == null || MaintenanceScheduleID == 0)
            {
                return NotFound();
            }

            MaintenanceSchedule? maintenancescheduleFromDb = _maintenanceschedulerepo.Get(u => u.ScheduleID == MaintenanceScheduleID);

            if (maintenancescheduleFromDb == null)
            {
                return NotFound();
            }
            return View(maintenancescheduleFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? MaintenanceScheduleID)
        {
            MaintenanceSchedule? obj = _maintenanceschedulerepo.Get(u => u.ScheduleID == MaintenanceScheduleID);

            if (obj == null)
            {
                return NotFound();
            }

            _maintenanceschedulerepo.Remove(obj);
            _maintenanceschedulerepo.Save();
            TempData["success"] = "MaintenanceSchedule Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


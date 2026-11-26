using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace RepairScheduleManagementSystemAsia.Areas.Admin.Controllers
{
    public class RepairScheduleController : Controller
    {
        private readonly IRepairScheduleRepository _repairschedulerepo;

        public RepairScheduleController(IRepairScheduleRepository db) //: base(db)
        {
            _repairschedulerepo = db;
        }

        public IActionResult Index()

        {
            List<RepairSchedule> objRepairScheduleList = _repairschedulerepo.GetAll().ToList();


            return View(objRepairScheduleList);
        }

        public IActionResult Create()
        {
           

            return View();
        }
        [HttpPost]
        public IActionResult Create(RepairSchedule obj)
        {


            if (ModelState.IsValid)
            {
                _repairschedulerepo.Add(obj);
                _repairschedulerepo.Save();
                TempData["success"] = "RepairSchedule created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? RepairScheduleID)
        {
            if (RepairScheduleID == null || RepairScheduleID == 0)
            {
                return NotFound();
            }

            RepairSchedule? repairscheduleFromDb = _repairschedulerepo.Get(u => u.RepairScheduleID == RepairScheduleID);
            //RepairSchedule? repairscheduleFromDb = _repairscheduleRepo.FirstOrDefault(u=>u.RepairScheduleID)
            if (repairscheduleFromDb == null)
            {
                return NotFound();
            }
            return View(repairscheduleFromDb);
        }
        [HttpPost]
        public IActionResult Edit(RepairSchedule obj)
        {




            if (ModelState.IsValid)
            {
                _repairschedulerepo.Update(obj);
                _repairschedulerepo.Save();
                TempData["success"] = "RepairSchedule updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? RepairScheduleID)
        {
            if (RepairScheduleID == null || RepairScheduleID == 0)
            {
                return NotFound();
            }

            RepairSchedule? repairscheduleFromDb = _repairschedulerepo.Get(u => u.RepairScheduleID == RepairScheduleID);

            if (repairscheduleFromDb == null)
            {
                return NotFound();
            }
            return View(repairscheduleFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? RepairScheduleID)
        {
            RepairSchedule? obj = _repairschedulerepo.Get(u => u.RepairScheduleID == RepairScheduleID);

            if (obj == null)
            {
                return NotFound();
            }

            _repairschedulerepo.Remove(obj);
            _repairschedulerepo.Save();
            TempData["success"] = "RepairSchedule Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace FaultReportManagementSystemAsia.Areas.Admin.Controllers
{
    public class FaultReportController : Controller
    {
        private readonly IFaultReportRepository _faultreportrepo;

        public FaultReportController(IFaultReportRepository faultReportRepo)
        {
            _faultreportrepo = faultReportRepo;
        }

        // GET: FaultReport/Index
        public IActionResult Index()
        {
            List<FaultReport> objFaultReportList = _faultreportrepo.GetAll().ToList();
            return View(objFaultReportList);
        }

        // GET: FaultReport/Create
        public IActionResult Create()
        {
            // dropdowns here if needed
            return View();
        }

        // POST: FaultReport/Create
        [HttpPost]
        public IActionResult Create(FaultReport obj)
        {
            if (ModelState.IsValid)
            {
                _faultreportrepo.Add(obj);
                _faultreportrepo.Save();
                TempData["success"] = "FaultReport created successfully";
                return RedirectToAction("Index");
            }
            return View(obj); // Return the model back to the view for validation errors
        }

        // GET: FaultReport/Edit/{id}
        public IActionResult Edit(int? FaultReportID)
        {
            if (FaultReportID == null || FaultReportID == 0)
            {
                return NotFound();
            }

            FaultReport? faultreportFromDb = _faultreportrepo.Get(u => u.FaultReportID == FaultReportID);
            if (faultreportFromDb == null)
            {
                return NotFound();
            }
            return View(faultreportFromDb);
        }

        // POST: FaultReport/Edit
        [HttpPost]
        public IActionResult Edit(FaultReport obj)
        {
            if (ModelState.IsValid)
            {
                _faultreportrepo.Update(obj);
                _faultreportrepo.Save();
                TempData["success"] = "FaultReport updated successfully";
                return RedirectToAction("Index");
            }
            return View(obj); // Return the model back to the view for validation errors
        }

        // GET: FaultReport/Delete/{id}
        public IActionResult Delete(int? FaultReportID)
        {
            if (FaultReportID == null || FaultReportID == 0)
            {
                return NotFound();
            }

            FaultReport? faultreportFromDb = _faultreportrepo.Get(u => u.FaultReportID == FaultReportID);
            if (faultreportFromDb == null)
            {
                return NotFound();
            }
            return View(faultreportFromDb);
        }

        // POST: FaultReport/Delete
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? FaultReportID)
        {
            FaultReport? obj = _faultreportrepo.Get(u => u.FaultReportID == FaultReportID);

            if (obj == null)
            {
                return NotFound();
            }

            _faultreportrepo.Remove(obj);
            _faultreportrepo.Save();
            TempData["success"] = "FaultReport deleted successfully";
            return RedirectToAction("Index");
        }
    }
}

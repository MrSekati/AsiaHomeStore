using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FridgeRequestManagementSystemAsia.Areas.Admin.Controllers
{
    public class FridgeRequestController : Controller
    {
        private readonly IFridgeRequestRepository _fridgerequestrepo;
        private readonly IFridgeTypeRepository _fridgeTypeRepo; // Repository for FridgeType

        public FridgeRequestController(IFridgeRequestRepository fridgerequestRepo, IFridgeTypeRepository fridgeTypeRepo)
        {
            _fridgerequestrepo = fridgerequestRepo;
            _fridgeTypeRepo = fridgeTypeRepo; // Initialize the FridgeType repository
        }

        public IActionResult Index()
        {
            List<FridgeRequest> objFridgeRequestList = _fridgerequestrepo.GetAll().ToList();
            return View(objFridgeRequestList);
        }

        public IActionResult Create()
        {
            ViewBag.FridgeTypeID = new SelectList(_fridgeTypeRepo.GetAll(), "FridgeTypeID", "FridgeTypeName"); // Adjust based on your FridgeType property names
            return View();
        }

        [HttpPost]
        public IActionResult Create(FridgeRequest obj)
        {
            if (ModelState.IsValid)
            {
                _fridgerequestrepo.Add(obj);
                _fridgerequestrepo.Save();
                TempData["success"] = "FridgeRequest created successfully";
                return RedirectToAction("Index");
            }

            ViewBag.FridgeTypeID = new SelectList(_fridgeTypeRepo.GetAll(), "FridgeTypeID", "FridgeTypeName", obj.FridgeTypeID); // Re-populate the dropdown
            return View(obj);
        }

        public IActionResult Edit(int? FridgeRequestID)
        {
            if (FridgeRequestID == null || FridgeRequestID == 0)
            {
                return NotFound();
            }

            FridgeRequest? fridgerequestFromDb = _fridgerequestrepo.Get(u => u.RequestID == FridgeRequestID);
            if (fridgerequestFromDb == null)
            {
                return NotFound();
            }

            ViewBag.FridgeTypeID = new SelectList(_fridgeTypeRepo.GetAll(), "FridgeTypeID", "FridgeTypeName", fridgerequestFromDb.FridgeTypeID); // Set dropdown for edit
            return View(fridgerequestFromDb);
        }

        [HttpPost]
        public IActionResult Edit(FridgeRequest obj)
        {
            if (ModelState.IsValid)
            {
                _fridgerequestrepo.Update(obj);
                _fridgerequestrepo.Save();
                TempData["success"] = "FridgeRequest updated successfully";
                return RedirectToAction("Index");
            }

            ViewBag.FridgeTypeID = new SelectList(_fridgeTypeRepo.GetAll(), "FridgeTypeID", "FridgeTypeName", obj.FridgeTypeID); // Re-populate the dropdown
            return View(obj);
        }

        public IActionResult Delete(int? FridgeRequestID)
        {
            if (FridgeRequestID == null || FridgeRequestID == 0)
            {
                return NotFound();
            }

            FridgeRequest? fridgerequestFromDb = _fridgerequestrepo.Get(u => u.RequestID == FridgeRequestID);
            if (fridgerequestFromDb == null)
            {
                return NotFound();
            }
            return View(fridgerequestFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? FridgeRequestID)
        {
            FridgeRequest? obj = _fridgerequestrepo.Get(u => u.RequestID == FridgeRequestID);
            if (obj == null)
            {
                return NotFound();
            }

            _fridgerequestrepo.Remove(obj);
            _fridgerequestrepo.Save();
            TempData["success"] = "FridgeRequest Deleted successfully";
            return RedirectToAction("Index");
        }
    }
}

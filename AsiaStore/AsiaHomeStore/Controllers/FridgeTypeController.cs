using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq; // Ensure you have this for LINQ methods

namespace AsiaHomeStore.Controllers
{
    public class FridgeTypeController : Controller
    {
        private readonly IFridgeTypeRepository _fridgetyperepo;

        public FridgeTypeController(IFridgeTypeRepository db)
        {
            _fridgetyperepo = db;
        }

        public IActionResult Index()
        {
            List<FridgeType> objFridgeTypeList = _fridgetyperepo.GetAll().ToList(); // Ensure LINQ is used
            return View(objFridgeTypeList);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(FridgeType obj)
        {
            if (ModelState.IsValid)
            {
                _fridgetyperepo.Add(obj);
                _fridgetyperepo.Save();
                TempData["success"] = "Fridge Category created successfully";
                return RedirectToAction("Index");
            }
            return View(obj); // Return the model in case of validation errors
        }

        public IActionResult Edit(int? fridgeTypeID) // Changed casing for consistency
        {
            if (fridgeTypeID == null || fridgeTypeID == 0)
            {
                return NotFound();
            }

            FridgeType? fridgetypefromdb = _fridgetyperepo.Get(u => u.FridgeTypeID == fridgeTypeID);
            if (fridgetypefromdb == null)
            {
                return NotFound();
            }

            return View(fridgetypefromdb);
        }

        [HttpPost]
        public IActionResult Edit(FridgeType obj)
        {
            if (ModelState.IsValid)
            {
                _fridgetyperepo.Update(obj);
                _fridgetyperepo.Save();
                TempData["success"] = "Fridge Category updated successfully";
                return RedirectToAction("Index");
            }
            return View(obj); // Return the model in case of validation errors
        }

        public IActionResult Delete(int? fridgeTypeID) // Changed casing for consistency
        {
            if (fridgeTypeID == null || fridgeTypeID == 0)
            {
                return NotFound();
            }

            FridgeType fridgetypefromdb = _fridgetyperepo.Get(u => u.FridgeTypeID == fridgeTypeID);
            if (fridgetypefromdb == null)
            {
                return NotFound();
            }

            return View(fridgetypefromdb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? fridgeTypeID) // Changed casing for consistency
        {
            FridgeType obj = _fridgetyperepo.Get(u => u.FridgeTypeID == fridgeTypeID);

            if (obj == null)
            {
                return NotFound();
            }

            _fridgetyperepo.Remove(obj);
            _fridgetyperepo.Save();
            TempData["success"] = "Fridge Category deleted successfully";

            return RedirectToAction("Index");
        }

        // Uncomment if you want to use validation
        // private void ValidateFridgeType(FridgeType obj)
        // {
        //     if (obj.FridgeBrand == obj.FridgeSerialNumber)
        //     {
        //         ModelState.AddModelError("FridgeBrand", "The Serial number cannot exactly match the brand.");
        //     }
        //     if (obj.Status == obj.FridgeSerialNumber)
        //     {
        //         ModelState.AddModelError("Status", "The Status cannot exactly match the serial number.");
        //     }
        // }
    }
}

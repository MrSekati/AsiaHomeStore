using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace PurchaseRequestManagementSystemAsia.Areas.Admin.Controllers
{
    public class PurchaseRequestController : Controller
    {
        private readonly IPurchaseRequestRepository _purchaserequestrepo;

        public PurchaseRequestController(IPurchaseRequestRepository db) //: base(db)
        {
            _purchaserequestrepo = db;
        }

        public IActionResult Index()

        {
            List<PurchaseRequest> objPurchaseRequestList = _purchaserequestrepo.GetAll().ToList();


            return View(objPurchaseRequestList);
        }

        public IActionResult Create()
        {
          
            return View();
        }
        [HttpPost]
        public IActionResult Create(PurchaseRequest obj)
        {


            if (ModelState.IsValid)
            {
                _purchaserequestrepo.Add(obj);
                _purchaserequestrepo.Save();
                TempData["success"] = "PurchaseRequest created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? PurchaseRequestID)
        {
            if (PurchaseRequestID == null || PurchaseRequestID == 0)
            {
                return NotFound();
            }

            PurchaseRequest? purchaserequestFromDb = _purchaserequestrepo.Get(u => u.RequestID == PurchaseRequestID);
            //PurchaseRequest? purchaserequestFromDb = _purchaserequestRepo.FirstOrDefault(u=>u.PurchaseRequestID)
            if (purchaserequestFromDb == null)
            {
                return NotFound();
            }
            return View(purchaserequestFromDb);
        }
        [HttpPost]
        public IActionResult Edit(PurchaseRequest obj)
        {




            if (ModelState.IsValid)
            {
                _purchaserequestrepo.Update(obj);
                _purchaserequestrepo.Save();
                TempData["success"] = "PurchaseRequest updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? PurchaseRequestID)
        {
            if (PurchaseRequestID == null || PurchaseRequestID == 0)
            {
                return NotFound();
            }

            PurchaseRequest? purchaserequestFromDb = _purchaserequestrepo.Get(u => u.RequestID == PurchaseRequestID);

            if (purchaserequestFromDb == null)
            {
                return NotFound();
            }
            return View(purchaserequestFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? PurchaseRequestID)
        {
            PurchaseRequest? obj = _purchaserequestrepo.Get(u => u.RequestID == PurchaseRequestID);

            if (obj == null)
            {
                return NotFound();
            }

            _purchaserequestrepo.Remove(obj);
            _purchaserequestrepo.Save();
            TempData["success"] = "PurchaseRequest Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


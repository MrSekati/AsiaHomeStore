using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace PurchaseOrderManagementSystemAsia.Areas.Admin.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private readonly IPurchaseOrderRepository _purchaseorderrepo;

        public PurchaseOrderController(IPurchaseOrderRepository db) //: base(db)
        {
            _purchaseorderrepo = db;
        }

        public IActionResult Index()

        {
            List<PurchaseOrder> objPurchaseOrderList = _purchaseorderrepo.GetAll().ToList();


            return View(objPurchaseOrderList);
        }

        public IActionResult Create()
        {
           


            return View();
        }
        [HttpPost]
        public IActionResult Create(PurchaseOrder obj)
        {


            if (ModelState.IsValid)
            {
                _purchaseorderrepo.Add(obj);
                _purchaseorderrepo.Save();
                TempData["success"] = "PurchaseOrder created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? PurchaseOrderID)
        {
            if (PurchaseOrderID == null || PurchaseOrderID == 0)
            {
                return NotFound();
            }

            PurchaseOrder? purchaseorderFromDb = _purchaseorderrepo.Get(u => u.PurchaseOrderID == PurchaseOrderID);
            //PurchaseOrder? purchaseorderFromDb = _purchaseorderRepo.FirstOrDefault(u=>u.PurchaseOrderID)
            if (purchaseorderFromDb == null)
            {
                return NotFound();
            }
            return View(purchaseorderFromDb);
        }
        [HttpPost]
        public IActionResult Edit(PurchaseOrder obj)
        {




            if (ModelState.IsValid)
            {
                _purchaseorderrepo.Update(obj);
                _purchaseorderrepo.Save();
                TempData["success"] = "PurchaseOrder updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? PurchaseOrderID)
        {
            if (PurchaseOrderID == null || PurchaseOrderID == 0)
            {
                return NotFound();
            }

            PurchaseOrder? purchaseorderFromDb = _purchaseorderrepo.Get(u => u.PurchaseOrderID == PurchaseOrderID);

            if (purchaseorderFromDb == null)
            {
                return NotFound();
            }
            return View(purchaseorderFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? PurchaseOrderID)
        {
            PurchaseOrder? obj = _purchaseorderrepo.Get(u => u.PurchaseOrderID == PurchaseOrderID);

            if (obj == null)
            {
                return NotFound();
            }

            _purchaseorderrepo.Remove(obj);
            _purchaseorderrepo.Save();
            TempData["success"] = "PurchaseOrder Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


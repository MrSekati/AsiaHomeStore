using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace PurchasingManagerManagementSystemAsia.Areas.Admin.Controllers
{
    public class PurchasingManagerController : Controller
    {
        private readonly IPurchasingManagerRepository _purchasingmanagerrepo;

        public PurchasingManagerController(IPurchasingManagerRepository db) //: base(db)
        {
            _purchasingmanagerrepo = db;
        }

        public IActionResult Index()

        {
            List<PurchasingManager> objPurchasingManagerList = _purchasingmanagerrepo.GetAll().ToList();


            return View(objPurchasingManagerList);
        }

        public IActionResult Create()
        {
            //IEnumerable<SelectListItem> PurchasingManagerTypeList = _purchasingmanagerrepo.GetAll().ToList().Select(u => new SelectListItem
            //{
            //    Text = u.PurchasingManagerStatus,
            //    Value = u.PurchasingManagerID.ToString()
            //});

            //ViewBag.PurchasingManagerTypeList = PurchasingManagerTypeList;



            return View();
        }
        [HttpPost]
        public IActionResult Create(PurchasingManager obj)
        {


            if (ModelState.IsValid)
            {
                _purchasingmanagerrepo.Add(obj);
                _purchasingmanagerrepo.Save();
                TempData["success"] = "PurchasingManager created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? PurchasingManagerID)
        {
            if (PurchasingManagerID == null || PurchasingManagerID == 0)
            {
                return NotFound();
            }

            PurchasingManager? purchasingmanagerFromDb = _purchasingmanagerrepo.Get(u => u.ManagerID == PurchasingManagerID);
            //PurchasingManager? purchasingmanagerFromDb = _purchasingmanagerRepo.FirstOrDefault(u=>u.PurchasingManagerID)
            if (purchasingmanagerFromDb == null)
            {
                return NotFound();
            }
            return View(purchasingmanagerFromDb);
        }
        [HttpPost]
        public IActionResult Edit(PurchasingManager obj)
        {




            if (ModelState.IsValid)
            {
                _purchasingmanagerrepo.Update(obj);
                _purchasingmanagerrepo.Save();
                TempData["success"] = "PurchasingManager updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? PurchasingManagerID)
        {
            if (PurchasingManagerID == null || PurchasingManagerID == 0)
            {
                return NotFound();
            }

            PurchasingManager? purchasingmanagerFromDb = _purchasingmanagerrepo.Get(u => u.ManagerID == PurchasingManagerID);

            if (purchasingmanagerFromDb == null)
            {
                return NotFound();
            }
            return View(purchasingmanagerFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? PurchasingManagerID)
        {
            PurchasingManager? obj = _purchasingmanagerrepo.Get(u => u.ManagerID == PurchasingManagerID);

            if (obj == null)
            {
                return NotFound();
            }

            _purchasingmanagerrepo.Remove(obj);
            _purchasingmanagerrepo.Save();
            TempData["success"] = "PurchasingManager Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


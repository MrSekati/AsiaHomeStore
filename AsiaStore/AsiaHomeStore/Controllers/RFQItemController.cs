using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace RFQItemManagementSystemAsia.Areas.Admin.Controllers
{
    public class RFQItemController : Controller
    {
        private readonly IRFQItemRepository _rfqitemrepo;

        public RFQItemController(IRFQItemRepository db) //: base(db)
        {
            _rfqitemrepo = db;
        }

        public IActionResult Index()

        {
            List<RFQItem> objRFQItemList = _rfqitemrepo.GetAll().ToList();


            return View(objRFQItemList);
        }

        public IActionResult Create()
        {
          

            return View();
        }
        [HttpPost]
        public IActionResult Create(RFQItem obj)
        {


            if (ModelState.IsValid)
            {
                _rfqitemrepo.Add(obj);
                _rfqitemrepo.Save();
                TempData["success"] = "RFQItem created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? RFQItemID)
        {
            if (RFQItemID == null || RFQItemID == 0)
            {
                return NotFound();
            }

            RFQItem? rfqitemFromDb = _rfqitemrepo.Get(u => u.RFQItemID == RFQItemID);
            //RFQItem? rfqitemFromDb = _rfqitemRepo.FirstOrDefault(u=>u.RFQItemID)
            if (rfqitemFromDb == null)
            {
                return NotFound();
            }
            return View(rfqitemFromDb);
        }
        [HttpPost]
        public IActionResult Edit(RFQItem obj)
        {




            if (ModelState.IsValid)
            {
                _rfqitemrepo.Update(obj);
                _rfqitemrepo.Save();
                TempData["success"] = "RFQItem updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? RFQItemID)
        {
            if (RFQItemID == null || RFQItemID == 0)
            {
                return NotFound();
            }

            RFQItem? rfqitemFromDb = _rfqitemrepo.Get(u => u.RFQItemID == RFQItemID);

            if (rfqitemFromDb == null)
            {
                return NotFound();
            }
            return View(rfqitemFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? RFQItemID)
        {
            RFQItem? obj = _rfqitemrepo.Get(u => u.RFQItemID == RFQItemID);

            if (obj == null)
            {
                return NotFound();
            }

            _rfqitemrepo.Remove(obj);
            _rfqitemrepo.Save();
            TempData["success"] = "RFQItem Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


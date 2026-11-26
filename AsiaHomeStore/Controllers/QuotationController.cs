using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace QuotationManagementSystemAsia.Areas.Admin.Controllers
{
    public class QuotationController : Controller
    {
        private readonly IQuotationRepository _quotationrepo;

        public QuotationController(IQuotationRepository db) //: base(db)
        {
            _quotationrepo = db;
        }

        public IActionResult Index()

        {
            List<Quotation> objQuotationList = _quotationrepo.GetAll().ToList();


            return View(objQuotationList);
        }

        public IActionResult Create()
        {
            

            return View();
        }
        [HttpPost]
        public IActionResult Create(Quotation obj)
        {


            if (ModelState.IsValid)
            {
                _quotationrepo.Add(obj);
                _quotationrepo.Save();
                TempData["success"] = "Quotation created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? QuotationID)
        {
            if (QuotationID == null || QuotationID == 0)
            {
                return NotFound();
            }

            Quotation? quotationFromDb = _quotationrepo.Get(u => u.PurchaseOrderID == QuotationID);
            //Quotation? quotationFromDb = _quotationRepo.FirstOrDefault(u=>u.QuotationID)
            if (quotationFromDb == null)
            {
                return NotFound();
            }
            return View(quotationFromDb);
        }
        [HttpPost]
        public IActionResult Edit(Quotation obj)
        {




            if (ModelState.IsValid)
            {
                _quotationrepo.Update(obj);
                _quotationrepo.Save();
                TempData["success"] = "Quotation updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? QuotationID)
        {
            if (QuotationID == null || QuotationID == 0)
            {
                return NotFound();
            }

            Quotation? quotationFromDb = _quotationrepo.Get(u => u.PurchaseOrderID == QuotationID);

            if (quotationFromDb == null)
            {
                return NotFound();
            }
            return View(quotationFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? QuotationID)
        {
            Quotation? obj = _quotationrepo.Get(u => u.PurchaseOrderID == QuotationID);

            if (obj == null)
            {
                return NotFound();
            }

            _quotationrepo.Remove(obj);
            _quotationrepo.Save();
            TempData["success"] = "Quotation Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


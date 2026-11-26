using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace RequestForQuotationManagementSystemAsia.Areas.Admin.Controllers
{
    public class RequestForQuotationController : Controller
    {
        private readonly IRequestForQuotationRepository _requestforquotationrepo;

        public RequestForQuotationController(IRequestForQuotationRepository db) //: base(db)
        {
            _requestforquotationrepo = db;
        }

        public IActionResult Index()

        {
            List<RequestForQuotation> objRequestForQuotationList = _requestforquotationrepo.GetAll().ToList();


            return View(objRequestForQuotationList);
        }

        public IActionResult Create()
        {
          

           return View();
        }
        [HttpPost]
        public IActionResult Create(RequestForQuotation obj)
        {


            if (ModelState.IsValid)
            {
                _requestforquotationrepo.Add(obj);
                _requestforquotationrepo.Save();
                TempData["success"] = "RequestForQuotation created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? RequestForQuotationID)
        {
            if (RequestForQuotationID == null || RequestForQuotationID == 0)
            {
                return NotFound();
            }

            RequestForQuotation? requestforquotationFromDb = _requestforquotationrepo.Get(u => u.RFQID == RequestForQuotationID);
            //RequestForQuotation? requestforquotationFromDb = _requestforquotationRepo.FirstOrDefault(u=>u.RequestForQuotationID)
            if (requestforquotationFromDb == null)
            {
                return NotFound();
            }
            return View(requestforquotationFromDb);
        }
        [HttpPost]
        public IActionResult Edit(RequestForQuotation obj)
        {




            if (ModelState.IsValid)
            {
                _requestforquotationrepo.Update(obj);
                _requestforquotationrepo.Save();
                TempData["success"] = "RequestForQuotation updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? RequestForQuotationID)
        {
            if (RequestForQuotationID == null || RequestForQuotationID == 0)
            {
                return NotFound();
            }

            RequestForQuotation? requestforquotationFromDb = _requestforquotationrepo.Get(u => u.RFQID == RequestForQuotationID);

            if (requestforquotationFromDb == null)
            {
                return NotFound();
            }
            return View(requestforquotationFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? RequestForQuotationID)
        {
            RequestForQuotation? obj = _requestforquotationrepo.Get(u => u.RFQID == RequestForQuotationID);

            if (obj == null)
            {
                return NotFound();
            }

            _requestforquotationrepo.Remove(obj);
            _requestforquotationrepo.Save();
            TempData["success"] = "RequestForQuotation Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


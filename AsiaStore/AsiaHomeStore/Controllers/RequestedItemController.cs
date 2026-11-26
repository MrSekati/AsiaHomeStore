using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace RequestedItemManagementSystemAsia.Areas.Admin.Controllers
{
    public class RequestedItemController : Controller
    {
        private readonly IRequestedItemRepository _requesteditemrepo;

        public RequestedItemController(IRequestedItemRepository db) //: base(db)
        {
            _requesteditemrepo = db;
        }

        public IActionResult Index()

        {
            List<RequestedItem> objRequestedItemList = _requesteditemrepo.GetAll().ToList();


            return View(objRequestedItemList);
        }

        public IActionResult Create()
        {
           


            return View();
        }
        [HttpPost]
        public IActionResult Create(RequestedItem obj)
        {


            if (ModelState.IsValid)
            {
                _requesteditemrepo.Add(obj);
                _requesteditemrepo.Save();
                TempData["success"] = "RequestedItem created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? RequestedItemID)
        {
            if (RequestedItemID == null || RequestedItemID == 0)
            {
                return NotFound();
            }

            RequestedItem? requesteditemFromDb = _requesteditemrepo.Get(u => u.RequestedItemID == RequestedItemID);
            //RequestedItem? requesteditemFromDb = _requesteditemRepo.FirstOrDefault(u=>u.RequestedItemID)
            if (requesteditemFromDb == null)
            {
                return NotFound();
            }
            return View(requesteditemFromDb);
        }
        [HttpPost]
        public IActionResult Edit(RequestedItem obj)
        {




            if (ModelState.IsValid)
            {
                _requesteditemrepo.Update(obj);
                _requesteditemrepo.Save();
                TempData["success"] = "RequestedItem updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? RequestedItemID)
        {
            if (RequestedItemID == null || RequestedItemID == 0)
            {
                return NotFound();
            }

            RequestedItem? requesteditemFromDb = _requesteditemrepo.Get(u => u.RequestedItemID == RequestedItemID);

            if (requesteditemFromDb == null)
            {
                return NotFound();
            }
            return View(requesteditemFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? RequestedItemID)
        {
            RequestedItem? obj = _requesteditemrepo.Get(u => u.RequestedItemID == RequestedItemID);

            if (obj == null)
            {
                return NotFound();
            }

            _requesteditemrepo.Remove(obj);
            _requesteditemrepo.Save();
            TempData["success"] = "RequestedItem Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


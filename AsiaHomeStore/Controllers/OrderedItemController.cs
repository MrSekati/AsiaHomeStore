using Asia.Models;
using Asia.DataAccess.Data;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace OrderedItemManagementSystemAsia.Areas.Admin.Controllers
{
    public class OrderedItemController : Controller
    {
        private readonly IOrderedItemRepository _ordereditemrepo;

        public OrderedItemController(IOrderedItemRepository db) //: base(db)
        {
            _ordereditemrepo = db;
        }

        public IActionResult Index()

        {
            List<OrderedItem> objOrderedItemList = _ordereditemrepo.GetAll().ToList();


            return View(objOrderedItemList);
        }

        public IActionResult Create()
        {
            IEnumerable<SelectListItem> OrderedItemTypeList = _ordereditemrepo.GetAll().ToList().Select(u => new SelectListItem
            {
                Text = u.OrderID,
                Value = u.OrderedItemID.ToString()
            });

            ViewBag.OrderedItemTypeList = OrderedItemTypeList;



            return View();
        }
        [HttpPost]
        public IActionResult Create(OrderedItem obj)
        {


            if (ModelState.IsValid)
            {
                _ordereditemrepo.Add(obj);
                _ordereditemrepo.Save();
                TempData["success"] = "OrderedItem  created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? OrderedItemID)
        {
            if (OrderedItemID == null || OrderedItemID == 0)
            {
                return NotFound();
            }

            OrderedItem? ordereditemFromDb = _ordereditemrepo.Get(u => u.OrderedItemID == OrderedItemID);
            //OrderedItem? ordereditemFromDb = _ordereditemRepo.FirstOrDefault(u=>u.OrderedItemID)
            if (ordereditemFromDb == null)
            {
                return NotFound();
            }
            return View(ordereditemFromDb);
        }
        [HttpPost]
        public IActionResult Edit(OrderedItem obj)
        {




            if (ModelState.IsValid)
            {
                _ordereditemrepo.Update(obj);
                _ordereditemrepo.Save();
                TempData["success"] = "OrderedItem  updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? OrderedItemID)
        {
            if (OrderedItemID == null || OrderedItemID == 0)
            {
                return NotFound();
            }

            OrderedItem? ordereditemFromDb = _ordereditemrepo.Get(u => u.OrderedItemID == OrderedItemID);

            if (ordereditemFromDb == null)
            {
                return NotFound();
            }
            return View(ordereditemFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? OrderedItemID)
        {
            OrderedItem? obj = _ordereditemrepo.Get(u => u.OrderedItemID == OrderedItemID);

            if (obj == null)
            {
                return NotFound();
            }

            _ordereditemrepo.Remove(obj);
            _ordereditemrepo.Save();
            TempData["success"] = "OrderedItem Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


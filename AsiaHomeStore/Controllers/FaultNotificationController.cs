using Asia.Models;
using Asia.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace FaultNotificationManagementSystemAsia.Controllers
{
    public class FaultNotificationController : Controller
    {
        private readonly IFaultNotificationRepository _faultnotificationsrepo;

        public FaultNotificationController(IFaultNotificationRepository faultnotificationsrepo)
        {
            _faultnotificationsrepo = faultnotificationsrepo;
        }

        // GET: Index - List all FaultNotifications
        public IActionResult Index()
        {
            List<FaultNotification> objFaultNotificationList = _faultnotificationsrepo.GetAll().ToList();
            return View(objFaultNotificationList);
        }

        // GET: Create - Return view to create new FaultNotification
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create - Handle form submission to create a new FaultNotification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FaultNotification obj)
        {
            if (ModelState.IsValid)
            {
                _faultnotificationsrepo.Add(obj);
                _faultnotificationsrepo.Save();
                TempData["success"] = "FaultNotification created successfully";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        // GET: Edit - Return view to edit a FaultNotification
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var faultNotificationFromDb = _faultnotificationsrepo.Get(u => u.FaultNotificationID == id);

            if (faultNotificationFromDb == null)
            {
                return NotFound();
            }

            return View(faultNotificationFromDb);
        }

        // POST: Edit - Handle form submission to update an existing FaultNotification
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(FaultNotification obj)
        {
            if (ModelState.IsValid)
            {
                _faultnotificationsrepo.Update(obj);
                _faultnotificationsrepo.Save();
                TempData["success"] = "FaultNotification updated successfully";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        // GET: Delete - Return view to confirm deletion of a FaultNotification
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var faultNotificationFromDb = _faultnotificationsrepo.Get(u => u.FaultNotificationID == id);

            if (faultNotificationFromDb == null)
            {
                return NotFound();
            }

            return View(faultNotificationFromDb);
        }

        // POST: Delete - Handle form submission to delete a FaultNotification
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePost(int? id)
        {
            var faultNotificationFromDb = _faultnotificationsrepo.Get(u => u.FaultNotificationID == id);

            if (faultNotificationFromDb == null)
            {
                return NotFound();
            }

            _faultnotificationsrepo.Remove(faultNotificationFromDb);
            _faultnotificationsrepo.Save();
            TempData["success"] = "FaultNotification deleted successfully";
            return RedirectToAction("Index");
        }
    }
}

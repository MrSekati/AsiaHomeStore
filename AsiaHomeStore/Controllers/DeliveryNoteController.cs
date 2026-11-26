using Asia.Models;
using Asia.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace DeliveryNoteManagementSystemAsia.Controllers
{
    public class DeliveryNoteController : Controller
    {
        private readonly IDeliveryNoteRepository _deliverynoterepo;

        public DeliveryNoteController(IDeliveryNoteRepository deliverynoterepo)
        {
            _deliverynoterepo = deliverynoterepo;
        }

        public IActionResult Index()
        {
            // Retrieve all delivery notes from the repository
            List<DeliveryNote> objDeliveryNoteList = _deliverynoterepo.GetAll().ToList();
            return View(objDeliveryNoteList);
        }

        public IActionResult Create()
        {
            // Return the create view for a new delivery note
            return View();
        }

        [HttpPost]
        public IActionResult Create(DeliveryNote obj)
        {
            // Check if the form input is valid
            if (ModelState.IsValid)
            {
                // Add the new delivery note to the repository and save changes
                _deliverynoterepo.Add(obj);
                _deliverynoterepo.Save();

                // Set a success message and redirect to the Index view
                TempData["success"] = "DeliveryNote created successfully";
                return RedirectToAction("Index");
            }

            // Return the same view with the invalid model if validation fails
            return View(obj);
        }

        public IActionResult Edit(int? DeliveryNoteID)
        {
            // Ensure the DeliveryNoteID is provided
            if (DeliveryNoteID == null || DeliveryNoteID == 0)
            {
                return NotFound();
            }

            // Retrieve the delivery note to edit from the repository
            DeliveryNote deliverynoteFromDb = _deliverynoterepo.Get(u => u.DeliveryNoteID == DeliveryNoteID);

            // Return a 404 error if the delivery note is not found
            if (deliverynoteFromDb == null)
            {
                return NotFound();
            }

            // Return the Edit view with the retrieved delivery note data
            return View(deliverynoteFromDb);
        }

        [HttpPost]
        public IActionResult Edit(DeliveryNote obj)
        {
            // Check if the updated delivery note data is valid
            if (ModelState.IsValid)
            {
                // Update the delivery note in the repository and save changes
                _deliverynoterepo.Update(obj);
                _deliverynoterepo.Save();

                // Set a success message and redirect to the Index view
                TempData["success"] = "DeliveryNote updated successfully";
                return RedirectToAction("Index");
            }

            // Return the same view with the invalid model if validation fails
            return View(obj);
        }

        public IActionResult Delete(int? DeliveryNoteID)
        {
            // Ensure the DeliveryNoteID is provided
            if (DeliveryNoteID == null || DeliveryNoteID == 0)
            {
                return NotFound();
            }

            // Retrieve the delivery note to delete from the repository
            DeliveryNote deliverynoteFromDb = _deliverynoterepo.Get(u => u.DeliveryNoteID == DeliveryNoteID);

            // Return a 404 error if the delivery note is not found
            if (deliverynoteFromDb == null)
            {
                return NotFound();
            }

            // Return the Delete confirmation view with the retrieved delivery note data
            return View(deliverynoteFromDb);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? DeliveryNoteID)
        {
            // Retrieve the delivery note from the repository
            DeliveryNote obj = _deliverynoterepo.Get(u => u.DeliveryNoteID == DeliveryNoteID);

            // Return a 404 error if the delivery note is not found
            if (obj == null)
            {
                return NotFound();
            }

            // Remove the delivery note from the repository and save changes
            _deliverynoterepo.Remove(obj);
            _deliverynoterepo.Save();

            // Set a success message and redirect to the Index view
            TempData["success"] = "DeliveryNote deleted successfully";
            return RedirectToAction("Index");
        }
    }
}

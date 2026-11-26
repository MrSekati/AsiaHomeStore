using Asia.DataAccess.Repository.IRepository;
using Asia.Models;
using Microsoft.AspNetCore.Mvc;

namespace ContactUsManagementSystemAsia.Areas.Admin.Controllers
{
    public class ContactUsController : Controller
    {


        private readonly IContactUsRepository _contactUsRepo;

        public ContactUsController(IContactUsRepository db) //: base(db)
        {
            _contactUsRepo = db;
        }

        public IActionResult Index()

        {
            List<ContactUs> objContactUsList = _contactUsRepo.GetAll().ToList();


            return View(objContactUsList);
        }

        public IActionResult Create()
        {


            return View();
        }
        [HttpPost]
        public IActionResult Create(ContactUs obj)
        {


            if (ModelState.IsValid)
            {
                _contactUsRepo.Add(obj);
                _contactUsRepo.Save();
                TempData["success"] = "ContactUs created successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Edit(int? ContactUsID)
        {
            if (ContactUsID == null || ContactUsID == 0)
            {
                return NotFound();
            }

            ContactUs? contactUsFromDb = _contactUsRepo.Get(u => u.MessageId == ContactUsID);

            if (contactUsFromDb == null)
            {
                return NotFound();
            }
            return View(contactUsFromDb);
        }
        [HttpPost]
        public IActionResult Edit(ContactUs obj)
        {




            if (ModelState.IsValid)
            {
                _contactUsRepo.Update(obj);
                _contactUsRepo.Save();
                TempData["success"] = "PurchasingManager updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? ContactUsID)
        {
            if (ContactUsID == null || ContactUsID == 0)
            {
                return NotFound();
            }

            ContactUs? contactUsFromDb = _contactUsRepo.Get(u => u.MessageId == ContactUsID);

            if (contactUsFromDb == null)
            {
                return NotFound();
            }
            return View(contactUsFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? ContactUsID)
        {
            ContactUs? obj = _contactUsRepo.Get(u => u.MessageId == ContactUsID);

            if (obj == null)
            {
                return NotFound();
            }

            _contactUsRepo.Remove(obj);
            _contactUsRepo.Save();
            TempData["success"] = "User Deleted successfully";

            return RedirectToAction("Index");
        }

        //            users.UserName,
        //            users.Email,
        //            users.FirstName,
        //            users.LastName,
        //            users.DateOfBirth,
        //            users.IDNumber,
        //            users.Role,
        //            users.Gender,
        //            users.PhoneNumber,
        //            users.AddressLine1,
        //            users.AddressLine2,
        //            users.PostalCode,
        //            users.Password,
        //            users.ConfirmPassword

    }
}

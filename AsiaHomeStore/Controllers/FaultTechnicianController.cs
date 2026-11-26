using Asia.Models;
using Asia.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

namespace FaultTechnicianManagementSystemAsia.Areas.Admin.Controllers
{
    public class FaultTechnicianController : Controller
    {
        private readonly IFaultTechnicianRepository _faultTechnicianRepo;

        // Constructor to inject the repository
        public FaultTechnicianController(IFaultTechnicianRepository faultTechnicianRepo)
        {
            _faultTechnicianRepo = faultTechnicianRepo;
        }

        // GET: Index action to list all Fault Technicians
        public IActionResult Index()
        {
            List<FaultTechnician> faultTechnicianList = _faultTechnicianRepo.GetAll().ToList();
            return View(faultTechnicianList);
        }

        // GET: Create action to display the creation form
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create action to handle form submission
        [HttpPost]
        public IActionResult Create(FaultTechnician technician)
        {
            if (ModelState.IsValid)
            {
                _faultTechnicianRepo.Add(technician);
                _faultTechnicianRepo.Save();
                TempData["success"] = "Fault Technician created successfully";
                return RedirectToAction("Index");
            }
            return View(technician); // Return the model with validation errors
        }

        // GET: Edit action to display the edit form
        public IActionResult Edit(int? faultTechnicianID)
        {
            if (faultTechnicianID == null || faultTechnicianID <= 0)
            {
                return NotFound();
            }

            FaultTechnician technicianFromDb = _faultTechnicianRepo.Get(u => u.FaultTechnicianID == faultTechnicianID);
            if (technicianFromDb == null)
            {
                return NotFound();
            }
            return View(technicianFromDb);
        }

        // POST: Edit action to handle form submission
        [HttpPost]
        public IActionResult Edit(FaultTechnician technician)
        {
            if (ModelState.IsValid)
            {
                _faultTechnicianRepo.Update(technician);
                _faultTechnicianRepo.Save();
                TempData["success"] = "Fault Technician updated successfully";
                return RedirectToAction("Index");
            }
            return View(technician); // Return the model with validation errors
        }

        // GET: Delete action to confirm deletion
        public IActionResult Delete(int? faultTechnicianID)
        {
            if (faultTechnicianID == null || faultTechnicianID <= 0)
            {
                return NotFound();
            }

            FaultTechnician technicianFromDb = _faultTechnicianRepo.Get(u => u.FaultTechnicianID == faultTechnicianID);
            if (technicianFromDb == null)
            {
                return NotFound();
            }
            return View(technicianFromDb);
        }

        // POST: Delete action to perform deletion
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? faultTechnicianID)
        {
            FaultTechnician technician = _faultTechnicianRepo.Get(u => u.FaultTechnicianID == faultTechnicianID);
            if (technician == null)
            {
                return NotFound();
            }

            _faultTechnicianRepo.Remove(technician);
            _faultTechnicianRepo.Save();
            TempData["success"] = "Fault Technician deleted successfully";
            return RedirectToAction("Index");
        }
    }
}

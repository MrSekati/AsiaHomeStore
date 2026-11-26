//using Asia.Models;
//using Asia.DataAccess.Data;
//using Asia.DataAccess.Repository.IRepository;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Rendering;
//using System.Collections.Generic;
//using System.Linq;

//namespace FridgeFaultManagementSystemAsia.Areas.Admin.Controllers
//{
//    public class FridgeFaultController : Controller
//    {
//        private readonly IFridgeFaultRepository _fridgefaultrepo;
//        private readonly IFridgeRepository _fridgeRepo; // Repository for Fridge
//        private readonly IFaultTechnicianRepository _technicianRepo; // Repository for Technician

//        public FridgeFaultController(
//            IFridgeFaultRepository fridgeFaultRepo,
//            IFridgeRepository fridgeRepo,
//            IFaultTechnicianRepository technicianRepo
//            )
//        {
//            _fridgefaultrepo = fridgeFaultRepo;
//            _fridgeRepo = fridgeRepo;
//            _technicianRepo = technicianRepo;
//        }

//        public IActionResult Index()
//        {
//            List<FridgeFault> objFridgeFaultList = _fridgefaultrepo.GetAll().ToList();
//            return View(objFridgeFaultList);
//        }

//        public IActionResult Create()
//        {
//            // Populate ViewData with required data for dropdowns
//            ViewData["FridgeID"] = new SelectList(_fridgeRepo.GetAll(), "FridgeID", "FridgeModel");
//            // Commenting out the customer selection as per your request
//            // ViewData["CustomerID"] = new SelectList(_customerRepo.GetAll(), "CustomerID", "FullName"); 
//            ViewData["FaultTechnicianID"] = new SelectList(_technicianRepo.GetAll(), "FaultTechnicianID", "TechnicianName"); // Assuming you have a TechnicianName property

//            return View();
//        }

//        [HttpPost]
//        public IActionResult Create(FridgeFault obj)
//        {
//            if (ModelState.IsValid)
//            {
//                _fridgefaultrepo.Add(obj);
//                _fridgefaultrepo.Save();
//                TempData["success"] = "FridgeFault created successfully";
//                return RedirectToAction("Index");
//            }

//            // Repopulate ViewData if the model state is not valid
//            ViewData["FridgeID"] = new SelectList(_fridgeRepo.GetAll(), "FridgeID", "FridgeModel", obj.FridgeID);
//            // Commenting out the customer selection as per your request
//            // ViewData["CustomerID"] = new SelectList(_customerRepo.GetAll(), "CustomerID", "FullName", obj.CustomerID); 
//            ViewData["FaultTechnicianID"] = new SelectList(_technicianRepo.GetAll(), "FaultTechnicianID", "TechnicianName", obj.FaultTechnicianID);

//            return View(obj);
//        }

//        public IActionResult Edit(int? FridgeFaultID)
//        {
//            if (FridgeFaultID == null || FridgeFaultID == 0)
//            {
//                return NotFound();
//            }

//            FridgeFault? fridgefaultFromDb = _fridgefaultrepo.Get(u => u.FridgeFaultID == FridgeFaultID);
//            if (fridgefaultFromDb == null)
//            {
//                return NotFound();
//            }

//            // Populate ViewData with required data for dropdowns
//            ViewData["FridgeID"] = new SelectList(_fridgeRepo.GetAll(), "FridgeID", "FridgeModel", fridgefaultFromDb.FridgeID);
//            // Commenting out the customer selection as per your request
//            // ViewData["CustomerID"] = new SelectList(_customerRepo.GetAll(), "CustomerID", "FullName", fridgefaultFromDb.CustomerID); 
//            ViewData["FaultTechnicianID"] = new SelectList(_technicianRepo.GetAll(), "FaultTechnicianID", "TechnicianName", fridgefaultFromDb.FaultTechnicianID);

//            return View(fridgefaultFromDb);
//        }

//        [HttpPost]
//        public IActionResult Edit(FridgeFault obj)
//        {
//            if (ModelState.IsValid)
//            {
//                _fridgefaultrepo.Update(obj);
//                _fridgefaultrepo.Save();
//                TempData["success"] = "FridgeFault updated successfully";
//                return RedirectToAction("Index");
//            }

//            // Repopulate ViewData if the model state is not valid
//            ViewData["FridgeID"] = new SelectList(_fridgeRepo.GetAll(), "FridgeID", "FridgeModel", obj.FridgeID);
//            // Commenting out the customer selection as per your request
//            // ViewData["CustomerID"] = new SelectList(_customerRepo.GetAll(), "CustomerID", "FullName", obj.CustomerID); 
//            ViewData["FaultTechnicianID"] = new SelectList(_technicianRepo.GetAll(), "FaultTechnicianID", "TechnicianName", obj.FaultTechnicianID);

//            return View(obj);
//        }

//        public IActionResult Delete(int? FridgeFaultID)
//        {
//            if (FridgeFaultID == null || FridgeFaultID == 0)
//            {
//                return NotFound();
//            }

//            FridgeFault? fridgefaultFromDb = _fridgefaultrepo.Get(u => u.FridgeFaultID == FridgeFaultID);
//            if (fridgefaultFromDb == null)
//            {
//                return NotFound();
//            }
//            return View(fridgefaultFromDb);
//        }

//        [HttpPost, ActionName("Delete")]
//        public IActionResult DeletePost(int? FridgeFaultID)
//        {
//            FridgeFault? obj = _fridgefaultrepo.Get(u => u.FridgeFaultID == FridgeFaultID);
//            if (obj == null)
//            {
//                return NotFound();
//            }

//            _fridgefaultrepo.Remove(obj);
//            _fridgefaultrepo.Save();
//            TempData["success"] = "FridgeFault deleted successfully";
//            return RedirectToAction("Index");
//        }
//    }
//}

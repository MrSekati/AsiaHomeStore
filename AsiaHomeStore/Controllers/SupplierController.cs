using Asia.Models;
using Asia.DataAccess.Repository.IRepository;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace SupplierManagementSystemAsia.Areas.Admin.Controllers
{
    public class SupplierController : Controller
    {
        private readonly ISupplierRepository _supplierrepo;

        public SupplierController(ISupplierRepository db) //: base(db)
        {
            _supplierrepo = db;
        }

        public IActionResult Index()

        {
            List<Supplier> objSupplierList = _supplierrepo.GetAll().ToList();


            return View(objSupplierList);
        }

        public IActionResult Create()
        {
            IEnumerable<SelectListItem> FridgeTypeList = _supplierrepo.GetAll().ToList().Select(u => new SelectListItem
            {
                Text = u.CompanyName,
                Value = u.SupplierID.ToString()
            });

            ViewBag.SupplierTypeList = FridgeTypeList;



            return View();
        }
        [HttpPost]
        public IActionResult Create(Supplier obj)
        {


            if (ModelState.IsValid)
            {
                _supplierrepo.Add(obj);
                _supplierrepo.Save();
                TempData["success"] = "Supplier  created successfully";
                return RedirectToAction("Index");

            }
            return View(obj);

        }

        public IActionResult Edit(int? SupplierID)
        {
            if (SupplierID == null || SupplierID == 0)
            {
                return NotFound();
            }

            Supplier? supplierFromDb = _supplierrepo.Get(u => u.SupplierID == SupplierID);
            //Supplier? supplierFromDb = _supplierRepo.FirstOrDefault(u=>u.SupplierID)
            if (supplierFromDb == null)
            {
                return NotFound();
            }
            return View(supplierFromDb);
        }
        [HttpPost]
        public IActionResult Edit(Supplier obj)
        {




            if (ModelState.IsValid)
            {
                _supplierrepo.Update(obj);
                _supplierrepo.Save();
                TempData["success"] = "Supplier Type updated successfully";
                return RedirectToAction("Index");

            }
            return View();

        }

        public IActionResult Delete(int? SupplierID)
        {
            if (SupplierID == null || SupplierID == 0)
            {
                return NotFound();
            }

            Supplier? supplierFromDb = _supplierrepo.Get(u => u.SupplierID == SupplierID);

            if (supplierFromDb == null)
            {
                return NotFound();
            }
            return View(supplierFromDb);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int? SupplierID)
        {
            Supplier? obj = _supplierrepo.Get(u => u.SupplierID == SupplierID);

            if (obj == null)
            {
                return NotFound();
            }

            _supplierrepo.Remove(obj);
            _supplierrepo.Save();
            TempData["success"] = "Supplier  Deleted successfully";

            return RedirectToAction("Index");
        }
    }
}


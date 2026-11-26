using Asia.DataAccess.Repository.IRepository;
using Asia.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace Asia.Controllers
{
    public class FridgeController : Controller
    {
        private readonly IFridgeRepository _fridgeRepo;

        public FridgeController(IFridgeRepository db)
        {
            _fridgeRepo = db;
        }

       
        public IActionResult Index()
        {
            List<Fridge> objFridgeList = _fridgeRepo.GetAll().ToList();
            return View(objFridgeList);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Fridge obj)
        {
            if (ModelState.IsValid)
            {
                _fridgeRepo.Add(obj);
                _fridgeRepo.Save();
                TempData["success"] = "Customer created successfully";
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public IActionResult upset(Fridge obj, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    var filePath = Path.Combine("wwwroot/images/fridges", imageFile.FileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        imageFile.CopyTo(stream);
                    }
                    obj.ImagePath = "/images/fridges/" + imageFile.FileName; // Set the image path
                }

                _fridgeRepo.Add(obj);
                _fridgeRepo.Save();
                TempData["success"] = "Fridge created successfully!";
                return RedirectToAction("Index");
            }

            return View();
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            Fridge fridge = _fridgeRepo.GetFridgeById(id.Value);
            if (fridge == null)
            {
                return NotFound();
            }

            return View(fridge);
        }

        [HttpPost]
        public IActionResult Edit(Fridge fridge, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    var filePath = Path.Combine("wwwroot/images/fridges", imageFile.FileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        imageFile.CopyTo(stream);
                    }
                    fridge.ImagePath = "/images/fridges/" + imageFile.FileName; // Update the image path
                }
                else
                {
                    // Preserve existing image path if no new image is uploaded
                    fridge.ImagePath = _fridgeRepo.GetFridgeById(fridge.FridgeID).ImagePath;
                }

                _fridgeRepo.Update(fridge);
                _fridgeRepo.Save();
                TempData["success"] = "Fridge updated successfully!";
                return RedirectToAction("Index");
            }

            return View(fridge);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            Fridge fridge = _fridgeRepo.GetFridgeById(id.Value);
            if (fridge == null)
            {
                return NotFound();
            }

            return View(fridge);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            Fridge fridge = _fridgeRepo.GetFridgeById(id);
            if (fridge == null)
            {
                return NotFound();
            }

            _fridgeRepo.Remove(fridge);
            _fridgeRepo.Save();
            TempData["success"] = "Fridge deleted successfully!";
            return RedirectToAction("Index");
        }
        public IActionResult Details()
        {
            List<Fridge> objFridgeList = _fridgeRepo.GetAll().ToList();
            return View(objFridgeList);
        }
    }
}

using Bulky.DataAccess.Repository;
using Bulky.DataAccess.Repository.IRepository;
using Bulky.Models;
using Bulky.Models.ViewModel;
using Bulky.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.IdentityModel.Tokens;

namespace BulkyWeb.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]

    public class ProductController : Controller
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IWebHostEnvironment _hostEnvironment;  
        public ProductController(IUnitOfWork UnitOfWork, IWebHostEnvironment hostEnvironment)
        {
            _UnitOfWork = UnitOfWork;
            _hostEnvironment = hostEnvironment;
        }
        public IActionResult Index()
        {
            List<Product> objproductList = _UnitOfWork.Product.GetAll(includeProperties:"Category").ToList();
           
            return View(objproductList);
        }
        public IActionResult Upsert(int ? id)
        {
            
            ProductVM vm = new()
            {
                CategoryList =_UnitOfWork.Category.GetAll().Select(U => new SelectListItem
                {
                    Text = U.Name,
                    Value = U.Id.ToString()
                }),
                Product = new Product()
            };
            if(id==null || id==0)
            {
                return View(vm);
            }
            else
            {
                vm.Product=_UnitOfWork.Product.Get(x => x.Id == id);
                return View(vm);    
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ProductVM ProductVm,IFormFile ? file)
        {
            
            if (ModelState.IsValid)
            {
                string wwwRootPath = _hostEnvironment.WebRootPath;  
                if(file!=null)
                {
                  string filename = Guid.NewGuid().ToString()+Path.GetExtension(file.FileName);
                   var uploads = Path.Combine(wwwRootPath, @"Images\Product");
                    if(!string.IsNullOrEmpty(ProductVm.Product.ImageUrl))
                    {
                        var OldImagePath = Path.Combine(wwwRootPath, ProductVm.Product.ImageUrl.TrimStart('\\'));
                        if (System.IO.File.Exists(OldImagePath))
                        {
                            System.IO.File.Delete(OldImagePath);
                        }
                    }
                    using(var fileStreams = new FileStream(Path.Combine(uploads, filename), FileMode.Create))
                    {
                        file.CopyTo(fileStreams);
                    }
                    ProductVm.Product.ImageUrl = @"\Images\Product\" + filename;
                }
                if (ProductVm.Product.Id == 0)
                {
                    _UnitOfWork.Product.Add(ProductVm.Product);
                }
                else
                {
                    _UnitOfWork.Product.Update(ProductVm.Product);
                }
                _UnitOfWork.Save();
                TempData["success"] = "Product created successfully";
                return RedirectToAction("Index");

            }
            else
            {
                ProductVm.CategoryList = _UnitOfWork.Category.GetAll().Select(U => new SelectListItem
                {
                    Text = U.Name,
                    Value = U.Id.ToString()
                });
                return View(ProductVm);
            }
           

        }

        //public IActionResult Edit(int id)
        //{
        //    var objProduct = _UnitOfWork.Product.Get(x => x.Id == id);
        //    if (objProduct == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(objProduct);
        //}
        //[HttpPost]
        //public IActionResult Edit(ProductVM ProductVm)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _UnitOfWork.Product.Update(ProductVm.Product);
        //        _UnitOfWork.Save();
        //        TempData["success"] = "Product updated successfully";
        //        return RedirectToAction("Index");
        //    }
        //    return View();
        //}

        //public IActionResult Delete(int id)
        //{
        //    var objProduct = _UnitOfWork.Product.Get(x => x.Id == id);
        //    if (objProduct == null)
        //    {
        //        return Json(new {success=false, message="Error while deleting"});
        //    }
        //    _UnitOfWork.Product.Remove(objProduct);
        //    _UnitOfWork.Save();
        //    TempData["error"] = "Product Deleted successfully";

        //    return RedirectToAction("Index");

        //}

        #region API CALLS
        [HttpGet]
        public IActionResult GetAll()
        {
            var productList = _UnitOfWork.Product.GetAll(includeProperties: "Category");
            return Json(new { data = productList });
        }
        public IActionResult Delete(int? id)
        {
            var obj = _UnitOfWork.Product.Get(u => u.Id == id);
            if (obj == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }

            var oldImagePath = Path.Combine(_hostEnvironment.WebRootPath, obj.ImageUrl.TrimStart('\\'));
            if (System.IO.File.Exists(oldImagePath))
            {
                System.IO.File.Delete(oldImagePath);
            }

            _UnitOfWork.Product.Remove(obj);
            _UnitOfWork.Save();
            return Json(new { success = true, message = "Delete Successful" });

        }
        #endregion
    }
}

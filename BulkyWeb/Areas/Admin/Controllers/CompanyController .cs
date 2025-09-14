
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

    public class CompanyController : Controller
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IWebHostEnvironment _hostEnvironment;  
        public CompanyController(IUnitOfWork UnitOfWork, IWebHostEnvironment hostEnvironment)
        {
            _UnitOfWork = UnitOfWork;
            _hostEnvironment = hostEnvironment;
        }
        public IActionResult Index()
        {
            List<Company> objCompanyList = _UnitOfWork.Company.GetAll().ToList();
           
            return View(objCompanyList);
        }
        public IActionResult Upsert(int ? id)
        {
            
            
            if(id==null || id==0)
            {
                return View(new Company());
            }
            else
            {
                Company CompanyObj=_UnitOfWork.Company.Get(x => x.Id == id);
                return View(CompanyObj);    
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(Company CompanyObj)
        {
            
            if (ModelState.IsValid)
            {
                
                if (CompanyObj.Id == 0)
                {
                    _UnitOfWork.Company.Add(CompanyObj);
                }
                else
                {
                    _UnitOfWork.Company.Update(CompanyObj);
                }
                _UnitOfWork.Save();
                TempData["success"] = "Company created successfully";
                return RedirectToAction("Index");

            }
            return View(CompanyObj);
            //else
            //{
            //    CompanyVm.CategoryList = _UnitOfWork.Category.GetAll().Select(U => new SelectListItem
            //    {
            //        Text = U.Name,
            //        Value = U.Id.ToString()
            //    });
            //    return View(CompanyVm);
            //}


        }

        //public IActionResult Edit(int id)
        //{
        //    var objCompany = _UnitOfWork.Company.Get(x => x.Id == id);
        //    if (objCompany == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(objCompany);
        //}
        //[HttpPost]
        //public IActionResult Edit(CompanyVM CompanyVm)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _UnitOfWork.Company.Update(CompanyVm.Company);
        //        _UnitOfWork.Save();
        //        TempData["success"] = "Company updated successfully";
        //        return RedirectToAction("Index");
        //    }
        //    return View();
        //}

        //public IActionResult Delete(int id)
        //{
        //    var objCompany = _UnitOfWork.Company.Get(x => x.Id == id);
        //    if (objCompany == null)
        //    {
        //        return Json(new {success=false, message="Error while deleting"});
        //    }
        //    _UnitOfWork.Company.Remove(objCompany);
        //    _UnitOfWork.Save();
        //    TempData["error"] = "Company Deleted successfully";

        //    return RedirectToAction("Index");

        //}

        //#region API CALLS
        //[HttpGet]
        //public IActionResult GetAll()
        //{
        //    var CompanyList = _UnitOfWork.Company.GetAll();
        //    return View(CompanyList);
        //}
        //public IActionResult Delete(int? id)
        //{
        //    var obj = _UnitOfWork.Company.Get(u => u.Id == id);
        //    //if (obj == null)
        //    //{
        //    //    return Json(new { success = false, message = "Error while deleting" });
        //    //}

        //    //var oldImagePath = Path.Combine(_hostEnvironment.WebRootPath, obj.ImageUrl.TrimStart('\\'));
        //    //if (System.IO.File.Exists(oldImagePath))
        //    //{
        //    //    System.IO.File.Delete(oldImagePath);
        //    //}

        //    _UnitOfWork.Company.Remove(obj);
        //    _UnitOfWork.Save();
        //    return View();

        //}
        //#endregion
    }
}


    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Mvc;
    using System.IO;
    using System.Web.UI.WebControls;
    using MvcSuperheroes.Web.Areas.Admin.Models;
    using MvcSuperheroes.BL;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;
    using MvcSuperheroes.Repository;

    namespace MvcSuperheroes.Web.Areas.Admin.Controllers
    {
    
    public class TelerikMvc2GenderController : AdminBaseObjectController
    {
    // GET: Gender
    private IGenderBL bl;

    public TelerikMvc2GenderController()
    {
    bl = new AdminGenderBL(new AdminGenderXmlRepository());
    }

    public ActionResult Index()
    {
    List<GenderViewModel> genderViewModels = new List<GenderViewModel>();
    IEnumerable<Gender> genders = bl.GetGenders();
    foreach (var gender in genders)
    {
    genderViewModels.Add(new GenderViewModel()
    {
    GenderId = gender.GenderId,
GenderName = gender.GenderName,
GenderActiveYesNo = gender.GenderActiveYesNo
    });
    }


    return View(genderViewModels);
    }

    // GET: Gender/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Gender gender = bl.GetGenderById((int)id);
    if (gender == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GenderViewModel genderViewModel = new GenderViewModel()
    {
    GenderId = gender.GenderId,
GenderName = gender.GenderName,
GenderActiveYesNo = gender.GenderActiveYesNo
    };

    return View(genderViewModel);

    }


    // GET: Gender/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Gender/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(GenderViewModel genderViewModel)
    {
    try
    {
    if (genderViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Gender gender = new Gender()
    {
    GenderId = 1,
GenderName = genderViewModel.GenderName,
GenderActiveYesNo = genderViewModel.GenderActiveYesNo
    };

    if (bl.InsertGender(gender))
    {
    if (gender.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Gender", new { id = gender.GenderId, area = "Admin" });
    }
    else
    {
    DisplayAlert(gender.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(gender));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(genderViewModel);
    }

    // GET: Gender/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Gender gender = bl.GetGenderById((int)id);
    if (gender == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    GenderViewModel genderViewModel = new GenderViewModel()
    {
    GenderId = gender.GenderId,
GenderName = gender.GenderName,
GenderActiveYesNo = gender.GenderActiveYesNo
    };

    return View(genderViewModel);

    }

    // POST: Gender/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, GenderViewModel genderViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (genderViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Gender gender = new Gender()
    {
    GenderId = genderViewModel.GenderId,
GenderName = genderViewModel.GenderName,
GenderActiveYesNo = genderViewModel.GenderActiveYesNo
    };

    if (bl.UpdateGender(gender))
    {
    if (gender.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Gender", new { id = gender.GenderId, area = "Admin" });
    }
    else
    {
    DisplayAlert(gender.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(gender));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(genderViewModel);
    }


    // POST: Gender/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Gender gender = bl.GetGenderById(id);
    if (gender != null)
    {

    if (bl.DeleteGender(id, gender))
    {
    if (gender.ErrID != 0)
    {
    msg = gender.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "GenderId cannot be zero.";
    }
    }
    else
    {
    msg = "Gender is null.";
    }

    }
    else
    {
    msg = "id cannot be zero.";
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new { success = false, message = msg }, JsonRequestBehavior.AllowGet);
    }

    protected string MsgText(Gender gender)
    {
    string msg = string.Empty;

    if (gender != null)
    {

    Dictionary<string, string>
    isVal = bl.GenderIsValid(gender);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Gender cannot be null.";
    }

    return msg;
    }

    }

  
    }
  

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
    
    public class TelerikMvc2SuperHeroApproveController : AdminBaseObjectController
    {
    // GET: SuperHeroApprove
    private ISuperHeroApproveBL bl;

    public TelerikMvc2SuperHeroApproveController()
    {
    bl = new AdminSuperHeroApproveBL(new AdminSuperHeroApproveXmlRepository());
    }

    public ActionResult Index()
    {
    List<SuperHeroApproveViewModel> superHeroApproveViewModels = new List<SuperHeroApproveViewModel>();
    IEnumerable<SuperHeroApprove> superHeroApproves = bl.GetSuperHeroApproves();
    foreach (var superHeroApprove in superHeroApproves)
    {
    superHeroApproveViewModels.Add(new SuperHeroApproveViewModel()
    {
    SuperHeroApproveID = superHeroApprove.SuperHeroApproveID,
SuperHeroId = superHeroApprove.SuperHeroId,
UserInfoID = superHeroApprove.UserInfoID,
UserInfoJobTitle = superHeroApprove.UserInfoJobTitle
    });
    }


    return View(superHeroApproveViewModels);
    }

    // GET: SuperHeroApprove/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    SuperHeroApprove superHeroApprove = bl.GetSuperHeroApproveById((int)id);
    if (superHeroApprove == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    SuperHeroApproveViewModel superHeroApproveViewModel = new SuperHeroApproveViewModel()
    {
    SuperHeroApproveID = superHeroApprove.SuperHeroApproveID,
SuperHeroId = superHeroApprove.SuperHeroId,
UserInfoID = superHeroApprove.UserInfoID,
UserInfoJobTitle = superHeroApprove.UserInfoJobTitle
    };

    return View(superHeroApproveViewModel);

    }


    // GET: SuperHeroApprove/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: SuperHeroApprove/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(SuperHeroApproveViewModel superHeroApproveViewModel)
    {
    try
    {
    if (superHeroApproveViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    SuperHeroApprove superHeroApprove = new SuperHeroApprove()
    {
    SuperHeroApproveID = 1,
SuperHeroId = superHeroApproveViewModel.SuperHeroId,
UserInfoID = superHeroApproveViewModel.UserInfoID,
UserInfoJobTitle = superHeroApproveViewModel.UserInfoJobTitle
    };

    if (bl.InsertSuperHeroApprove(superHeroApprove))
    {
    if (superHeroApprove.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2SuperHeroApprove", new { id = superHeroApprove.SuperHeroApproveID, area = "Admin" });
    }
    else
    {
    DisplayAlert(superHeroApprove.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(superHeroApprove));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(superHeroApproveViewModel);
    }

    // GET: SuperHeroApprove/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    SuperHeroApprove superHeroApprove = bl.GetSuperHeroApproveById((int)id);
    if (superHeroApprove == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    SuperHeroApproveViewModel superHeroApproveViewModel = new SuperHeroApproveViewModel()
    {
    SuperHeroApproveID = superHeroApprove.SuperHeroApproveID,
SuperHeroId = superHeroApprove.SuperHeroId,
UserInfoID = superHeroApprove.UserInfoID,
UserInfoJobTitle = superHeroApprove.UserInfoJobTitle
    };

    return View(superHeroApproveViewModel);

    }

    // POST: SuperHeroApprove/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, SuperHeroApproveViewModel superHeroApproveViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (superHeroApproveViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    SuperHeroApprove superHeroApprove = new SuperHeroApprove()
    {
    SuperHeroApproveID = superHeroApproveViewModel.SuperHeroApproveID,
SuperHeroId = superHeroApproveViewModel.SuperHeroId,
UserInfoID = superHeroApproveViewModel.UserInfoID,
UserInfoJobTitle = superHeroApproveViewModel.UserInfoJobTitle
    };

    if (bl.UpdateSuperHeroApprove(superHeroApprove))
    {
    if (superHeroApprove.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2SuperHeroApprove", new { id = superHeroApprove.SuperHeroApproveID, area = "Admin" });
    }
    else
    {
    DisplayAlert(superHeroApprove.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(superHeroApprove));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(superHeroApproveViewModel);
    }


    // POST: SuperHeroApprove/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    SuperHeroApprove superHeroApprove = bl.GetSuperHeroApproveById(id);
    if (superHeroApprove != null)
    {

    if (bl.DeleteSuperHeroApprove(id, superHeroApprove))
    {
    if (superHeroApprove.ErrID != 0)
    {
    msg = superHeroApprove.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "SuperHeroApproveID cannot be zero.";
    }
    }
    else
    {
    msg = "SuperHeroApprove is null.";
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

    protected string MsgText(SuperHeroApprove superHeroApprove)
    {
    string msg = string.Empty;

    if (superHeroApprove != null)
    {

    Dictionary<string, string>
    isVal = bl.SuperHeroApproveIsValid(superHeroApprove);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "SuperHeroApprove cannot be null.";
    }

    return msg;
    }

    }

  
    }
  
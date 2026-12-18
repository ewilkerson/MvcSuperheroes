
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
    
    public class TelerikMvc2SuperPowerController : AdminBaseObjectController
    {
    // GET: SuperPower
    private ISuperPowerBL bl;

    public TelerikMvc2SuperPowerController()
    {
    bl = new AdminSuperPowerBL(new AdminSuperPowerXmlRepository());
    }

    public ActionResult Index()
    {
    List<SuperPowerViewModel> superPowerViewModels = new List<SuperPowerViewModel>();
    IEnumerable<SuperPower> superPowers = bl.GetSuperPowers();
    foreach (var superPower in superPowers)
    {
    superPowerViewModels.Add(new SuperPowerViewModel()
    {
    SuperPowerId = superPower.SuperPowerId,
Power_name = superPower.Power_name,
SuperPowerActiveYesNo = superPower.SuperPowerActiveYesNo
    });
    }


    return View(superPowerViewModels);
    }

    // GET: SuperPower/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    SuperPower superPower = bl.GetSuperPowerById((int)id);
    if (superPower == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    SuperPowerViewModel superPowerViewModel = new SuperPowerViewModel()
    {
    SuperPowerId = superPower.SuperPowerId,
Power_name = superPower.Power_name,
SuperPowerActiveYesNo = superPower.SuperPowerActiveYesNo
    };

    return View(superPowerViewModel);

    }


    // GET: SuperPower/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: SuperPower/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(SuperPowerViewModel superPowerViewModel)
    {
    try
    {
    if (superPowerViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    SuperPower superPower = new SuperPower()
    {
    SuperPowerId = 1,
Power_name = superPowerViewModel.Power_name,
SuperPowerActiveYesNo = superPowerViewModel.SuperPowerActiveYesNo
    };

    if (bl.InsertSuperPower(superPower))
    {
    if (superPower.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2SuperPower", new { id = superPower.SuperPowerId, area = "Admin" });
    }
    else
    {
    DisplayAlert(superPower.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(superPower));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(superPowerViewModel);
    }

    // GET: SuperPower/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    SuperPower superPower = bl.GetSuperPowerById((int)id);
    if (superPower == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    SuperPowerViewModel superPowerViewModel = new SuperPowerViewModel()
    {
    SuperPowerId = superPower.SuperPowerId,
Power_name = superPower.Power_name,
SuperPowerActiveYesNo = superPower.SuperPowerActiveYesNo
    };

    return View(superPowerViewModel);

    }

    // POST: SuperPower/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, SuperPowerViewModel superPowerViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (superPowerViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    SuperPower superPower = new SuperPower()
    {
    SuperPowerId = superPowerViewModel.SuperPowerId,
Power_name = superPowerViewModel.Power_name,
SuperPowerActiveYesNo = superPowerViewModel.SuperPowerActiveYesNo
    };

    if (bl.UpdateSuperPower(superPower))
    {
    if (superPower.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2SuperPower", new { id = superPower.SuperPowerId, area = "Admin" });
    }
    else
    {
    DisplayAlert(superPower.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(superPower));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(superPowerViewModel);
    }


    // POST: SuperPower/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    SuperPower superPower = bl.GetSuperPowerById(id);
    if (superPower != null)
    {

    if (bl.DeleteSuperPower(id, superPower))
    {
    if (superPower.ErrID != 0)
    {
    msg = superPower.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "SuperPowerId cannot be zero.";
    }
    }
    else
    {
    msg = "SuperPower is null.";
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

    protected string MsgText(SuperPower superPower)
    {
    string msg = string.Empty;

    if (superPower != null)
    {

    Dictionary<string, string>
    isVal = bl.SuperPowerIsValid(superPower);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "SuperPower cannot be null.";
    }

    return msg;
    }

    }

  
    }
  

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
    
    public class TelerikMvc2HeroPowerController : AdminBaseObjectController
    {
    // GET: HeroPower
    private IHeroPowerBL bl;

    public TelerikMvc2HeroPowerController()
    {
    bl = new AdminHeroPowerBL(new AdminHeroPowerXmlRepository());
    }

    public ActionResult Index()
    {
    List<HeroPowerViewModel> heroPowerViewModels = new List<HeroPowerViewModel>();
    IEnumerable<HeroPower> heroPowers = bl.GetHeroPowers();
    foreach (var heroPower in heroPowers)
    {
    heroPowerViewModels.Add(new HeroPowerViewModel()
    {
    HeroPowerId = heroPower.HeroPowerId,
Hero_id = heroPower.Hero_id,
Power_id = heroPower.Power_id,
HeroPowerActiveYesNo = heroPower.HeroPowerActiveYesNo
    });
    }


    return View(heroPowerViewModels);
    }

    // GET: HeroPower/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    HeroPower heroPower = bl.GetHeroPowerById((int)id);
    if (heroPower == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    HeroPowerViewModel heroPowerViewModel = new HeroPowerViewModel()
    {
    HeroPowerId = heroPower.HeroPowerId,
Hero_id = heroPower.Hero_id,
Power_id = heroPower.Power_id,
HeroPowerActiveYesNo = heroPower.HeroPowerActiveYesNo
    };

    return View(heroPowerViewModel);

    }


    // GET: HeroPower/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: HeroPower/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(HeroPowerViewModel heroPowerViewModel)
    {
    try
    {
    if (heroPowerViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    HeroPower heroPower = new HeroPower()
    {
    HeroPowerId = 1,
Hero_id = heroPowerViewModel.Hero_id,
Power_id = heroPowerViewModel.Power_id,
HeroPowerActiveYesNo = heroPowerViewModel.HeroPowerActiveYesNo
    };

    if (bl.InsertHeroPower(heroPower))
    {
    if (heroPower.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2HeroPower", new { id = heroPower.HeroPowerId, area = "Admin" });
    }
    else
    {
    DisplayAlert(heroPower.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(heroPower));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(heroPowerViewModel);
    }

    // GET: HeroPower/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    HeroPower heroPower = bl.GetHeroPowerById((int)id);
    if (heroPower == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    HeroPowerViewModel heroPowerViewModel = new HeroPowerViewModel()
    {
    HeroPowerId = heroPower.HeroPowerId,
Hero_id = heroPower.Hero_id,
Power_id = heroPower.Power_id,
HeroPowerActiveYesNo = heroPower.HeroPowerActiveYesNo
    };

    return View(heroPowerViewModel);

    }

    // POST: HeroPower/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, HeroPowerViewModel heroPowerViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (heroPowerViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    HeroPower heroPower = new HeroPower()
    {
    HeroPowerId = heroPowerViewModel.HeroPowerId,
Hero_id = heroPowerViewModel.Hero_id,
Power_id = heroPowerViewModel.Power_id,
HeroPowerActiveYesNo = heroPowerViewModel.HeroPowerActiveYesNo
    };

    if (bl.UpdateHeroPower(heroPower))
    {
    if (heroPower.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2HeroPower", new { id = heroPower.HeroPowerId, area = "Admin" });
    }
    else
    {
    DisplayAlert(heroPower.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(heroPower));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(heroPowerViewModel);
    }


    // POST: HeroPower/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    HeroPower heroPower = bl.GetHeroPowerById(id);
    if (heroPower != null)
    {

    if (bl.DeleteHeroPower(id, heroPower))
    {
    if (heroPower.ErrID != 0)
    {
    msg = heroPower.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "HeroPowerId cannot be zero.";
    }
    }
    else
    {
    msg = "HeroPower is null.";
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

    protected string MsgText(HeroPower heroPower)
    {
    string msg = string.Empty;

    if (heroPower != null)
    {

    Dictionary<string, string>
    isVal = bl.HeroPowerIsValid(heroPower);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "HeroPower cannot be null.";
    }

    return msg;
    }

    }

  
    }
  
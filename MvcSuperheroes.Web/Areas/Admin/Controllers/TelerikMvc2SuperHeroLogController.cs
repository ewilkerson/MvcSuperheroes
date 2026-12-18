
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
    
    public class TelerikMvc2SuperHeroLogController : AdminBaseObjectController
    {
    // GET: SuperHeroLog
    private ISuperHeroLogBL bl;

    public TelerikMvc2SuperHeroLogController()
    {
    bl = new AdminSuperHeroLogBL(new AdminSuperHeroLogXmlRepository());
    }

    public ActionResult Index()
    {
    List<SuperHeroLogViewModel> superHeroLogViewModels = new List<SuperHeroLogViewModel>();
    IEnumerable<SuperHeroLog> superHeroLogs = bl.GetSuperHeroLogs();
    foreach (var superHeroLog in superHeroLogs)
    {
    superHeroLogViewModels.Add(new SuperHeroLogViewModel()
    {
    SuperHeroLogID = superHeroLog.SuperHeroLogID,
SuperHeroId = superHeroLog.SuperHeroId,
LogMessage = superHeroLog.LogMessage
    });
    }


    return View(superHeroLogViewModels);
    }

    // GET: SuperHeroLog/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    SuperHeroLog superHeroLog = bl.GetSuperHeroLogById((int)id);
    if (superHeroLog == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    SuperHeroLogViewModel superHeroLogViewModel = new SuperHeroLogViewModel()
    {
    SuperHeroLogID = superHeroLog.SuperHeroLogID,
SuperHeroId = superHeroLog.SuperHeroId,
LogMessage = superHeroLog.LogMessage
    };

    return View(superHeroLogViewModel);

    }


    // GET: SuperHeroLog/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: SuperHeroLog/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(SuperHeroLogViewModel superHeroLogViewModel)
    {
    try
    {
    if (superHeroLogViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    SuperHeroLog superHeroLog = new SuperHeroLog()
    {
    SuperHeroLogID = 1,
SuperHeroId = superHeroLogViewModel.SuperHeroId,
LogMessage = superHeroLogViewModel.LogMessage
    };

    if (bl.InsertSuperHeroLog(superHeroLog))
    {
    if (superHeroLog.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2SuperHeroLog", new { id = superHeroLog.SuperHeroLogID, area = "Admin" });
    }
    else
    {
    DisplayAlert(superHeroLog.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(superHeroLog));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(superHeroLogViewModel);
    }

    // GET: SuperHeroLog/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    SuperHeroLog superHeroLog = bl.GetSuperHeroLogById((int)id);
    if (superHeroLog == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    SuperHeroLogViewModel superHeroLogViewModel = new SuperHeroLogViewModel()
    {
    SuperHeroLogID = superHeroLog.SuperHeroLogID,
SuperHeroId = superHeroLog.SuperHeroId,
LogMessage = superHeroLog.LogMessage
    };

    return View(superHeroLogViewModel);

    }

    // POST: SuperHeroLog/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, SuperHeroLogViewModel superHeroLogViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (superHeroLogViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    SuperHeroLog superHeroLog = new SuperHeroLog()
    {
    SuperHeroLogID = superHeroLogViewModel.SuperHeroLogID,
SuperHeroId = superHeroLogViewModel.SuperHeroId,
LogMessage = superHeroLogViewModel.LogMessage
    };

    if (bl.UpdateSuperHeroLog(superHeroLog))
    {
    if (superHeroLog.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2SuperHeroLog", new { id = superHeroLog.SuperHeroLogID, area = "Admin" });
    }
    else
    {
    DisplayAlert(superHeroLog.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(superHeroLog));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(superHeroLogViewModel);
    }


    // POST: SuperHeroLog/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    SuperHeroLog superHeroLog = bl.GetSuperHeroLogById(id);
    if (superHeroLog != null)
    {

    if (bl.DeleteSuperHeroLog(id, superHeroLog))
    {
    if (superHeroLog.ErrID != 0)
    {
    msg = superHeroLog.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "SuperHeroLogID cannot be zero.";
    }
    }
    else
    {
    msg = "SuperHeroLog is null.";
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

    protected string MsgText(SuperHeroLog superHeroLog)
    {
    string msg = string.Empty;

    if (superHeroLog != null)
    {

    Dictionary<string, string>
    isVal = bl.SuperHeroLogIsValid(superHeroLog);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "SuperHeroLog cannot be null.";
    }

    return msg;
    }

    }

  
    }
  
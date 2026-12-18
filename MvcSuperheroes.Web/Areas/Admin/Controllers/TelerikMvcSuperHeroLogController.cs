
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Net;
    using System.Web;
    using System.Web.Mvc;
    using System.IO;
    using System.Web.UI.WebControls;
    using Kendo.Mvc.Extensions;
    using Kendo.Mvc.UI;
    using MvcSuperheroes.Web.Areas.Admin.Models;
    using MvcSuperheroes.BL;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;
    using MvcSuperheroes.Repository;

    namespace MvcSuperheroes.Web.Areas.Admin.Controllers
    {
    
    public class TelerikMvcSuperHeroLogController : AdminBaseObjectController
    {
    private ISuperHeroLogBL bl;

    public TelerikMvcSuperHeroLogController()
    {
    bl = new AdminSuperHeroLogBL(new AdminSuperHeroLogXmlRepository());
    }

    // GET: TelerikMvcGrid
    public ActionResult Index()
    {
    return View();
    }

    public ActionResult EditingPopup_Read([DataSourceRequest] DataSourceRequest request)
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    return Json(superHeroLogViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, SuperHeroLogViewModel superHeroLogViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (superHeroLog.ErrID != 0)
    {
    DisplayAlert(superHeroLog.ErrText);
    }
    else
    {
    superHeroLogViewModel.SuperHeroLogID = superHeroLog.SuperHeroLogID;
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

    return Json(new[] { superHeroLogViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, SuperHeroLogViewModel superHeroLogViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (superHeroLog.ErrID != 0)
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

    return Json(new[] { superHeroLogViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, SuperHeroLogViewModel superHeroLogViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (superHeroLogViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    SuperHeroLog superHeroLog = bl.GetSuperHeroLogById(superHeroLogViewModel.SuperHeroLogID);

    if (bl.DeleteSuperHeroLog(superHeroLog.SuperHeroLogID, superHeroLog))
    {
    if (superHeroLog.ErrID != 0)
    {
    DisplayAlert(superHeroLog.ErrText);
    }
    }
    else
    {
    DisplayAlert("SuperHeroLogID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { superHeroLogViewModel }.ToDataSourceResult(request, ModelState));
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
  
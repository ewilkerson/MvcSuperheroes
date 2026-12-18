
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
    
    public class TelerikMvcSuperHeroApproveController : AdminBaseObjectController
    {
    private ISuperHeroApproveBL bl;

    public TelerikMvcSuperHeroApproveController()
    {
    bl = new AdminSuperHeroApproveBL(new AdminSuperHeroApproveXmlRepository());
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
    return Json(superHeroApproveViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, SuperHeroApproveViewModel superHeroApproveViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (superHeroApprove.ErrID != 0)
    {
    DisplayAlert(superHeroApprove.ErrText);
    }
    else
    {
    superHeroApproveViewModel.SuperHeroApproveID = superHeroApprove.SuperHeroApproveID;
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

    return Json(new[] { superHeroApproveViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, SuperHeroApproveViewModel superHeroApproveViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (superHeroApprove.ErrID != 0)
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

    return Json(new[] { superHeroApproveViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, SuperHeroApproveViewModel superHeroApproveViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (superHeroApproveViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    SuperHeroApprove superHeroApprove = bl.GetSuperHeroApproveById(superHeroApproveViewModel.SuperHeroApproveID);

    if (bl.DeleteSuperHeroApprove(superHeroApprove.SuperHeroApproveID, superHeroApprove))
    {
    if (superHeroApprove.ErrID != 0)
    {
    DisplayAlert(superHeroApprove.ErrText);
    }
    }
    else
    {
    DisplayAlert("SuperHeroApproveID cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { superHeroApproveViewModel }.ToDataSourceResult(request, ModelState));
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
  
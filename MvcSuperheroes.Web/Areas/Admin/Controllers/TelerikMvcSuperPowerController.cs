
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
    
    public class TelerikMvcSuperPowerController : AdminBaseObjectController
    {
    private ISuperPowerBL bl;

    public TelerikMvcSuperPowerController()
    {
    bl = new AdminSuperPowerBL(new AdminSuperPowerXmlRepository());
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
    return Json(superPowerViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, SuperPowerViewModel superPowerViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (superPower.ErrID != 0)
    {
    DisplayAlert(superPower.ErrText);
    }
    else
    {
    superPowerViewModel.SuperPowerId = superPower.SuperPowerId;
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

    return Json(new[] { superPowerViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, SuperPowerViewModel superPowerViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (superPower.ErrID != 0)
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

    return Json(new[] { superPowerViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, SuperPowerViewModel superPowerViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (superPowerViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    SuperPower superPower = bl.GetSuperPowerById(superPowerViewModel.SuperPowerId);

    if (bl.DeleteSuperPower(superPower.SuperPowerId, superPower))
    {
    if (superPower.ErrID != 0)
    {
    DisplayAlert(superPower.ErrText);
    }
    }
    else
    {
    DisplayAlert("SuperPowerId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { superPowerViewModel }.ToDataSourceResult(request, ModelState));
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
  
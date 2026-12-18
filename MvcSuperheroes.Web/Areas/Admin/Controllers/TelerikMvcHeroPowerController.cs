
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
    
    public class TelerikMvcHeroPowerController : AdminBaseObjectController
    {
    private IHeroPowerBL bl;

    public TelerikMvcHeroPowerController()
    {
    bl = new AdminHeroPowerBL(new AdminHeroPowerXmlRepository());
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
    return Json(heroPowerViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, HeroPowerViewModel heroPowerViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (heroPower.ErrID != 0)
    {
    DisplayAlert(heroPower.ErrText);
    }
    else
    {
    heroPowerViewModel.HeroPowerId = heroPower.HeroPowerId;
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

    return Json(new[] { heroPowerViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, HeroPowerViewModel heroPowerViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (heroPower.ErrID != 0)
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

    return Json(new[] { heroPowerViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, HeroPowerViewModel heroPowerViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (heroPowerViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    HeroPower heroPower = bl.GetHeroPowerById(heroPowerViewModel.HeroPowerId);

    if (bl.DeleteHeroPower(heroPower.HeroPowerId, heroPower))
    {
    if (heroPower.ErrID != 0)
    {
    DisplayAlert(heroPower.ErrText);
    }
    }
    else
    {
    DisplayAlert("HeroPowerId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { heroPowerViewModel }.ToDataSourceResult(request, ModelState));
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
  
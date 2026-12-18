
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
    
    public class TelerikMvcSuperHeroController : AdminBaseObjectController
    {
    private ISuperHeroBL bl;

    public TelerikMvcSuperHeroController()
    {
    bl = new AdminSuperHeroBL(new AdminSuperHeroXmlRepository());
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

    List<SuperHeroViewModel> superHeroViewModels = new List<SuperHeroViewModel>();
    IEnumerable<SuperHero> superHeros = bl.GetSuperHeros();
    foreach (var superHero in superHeros)
    {
    superHeroViewModels.Add(new SuperHeroViewModel()
    {
    SuperHeroId = superHero.SuperHeroId,
SuperHeroUserInfoStatusID = superHero.SuperHeroUserInfoStatusID,
SuperHeroUserInfoCompanyID = superHero.SuperHeroUserInfoCompanyID,
SuperHero_name = superHero.SuperHero_name,
Full_name = superHero.Full_name,
Gender_id = superHero.Gender_id,
Eye_colour_id = superHero.Eye_colour_id,
Hair_colour_id = superHero.Hair_colour_id,
Skin_colour_id = superHero.Skin_colour_id,
Race_id = superHero.Race_id,
Publisher_id = superHero.Publisher_id,
Alignment_id = superHero.Alignment_id,
Height_cm = superHero.Height_cm,
Weight_kg = superHero.Weight_kg,
SuperHeroActiveYesNo = superHero.SuperHeroActiveYesNo
    });
    }
    return Json(superHeroViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, SuperHeroViewModel superHeroViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (superHeroViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    SuperHero superHero = new SuperHero()
    {
    SuperHeroId = 1,
SuperHeroUserInfoStatusID = superHeroViewModel.SuperHeroUserInfoStatusID,
SuperHeroUserInfoCompanyID = superHeroViewModel.SuperHeroUserInfoCompanyID,
SuperHero_name = superHeroViewModel.SuperHero_name,
Full_name = superHeroViewModel.Full_name,
Gender_id = superHeroViewModel.Gender_id,
Eye_colour_id = superHeroViewModel.Eye_colour_id,
Hair_colour_id = superHeroViewModel.Hair_colour_id,
Skin_colour_id = superHeroViewModel.Skin_colour_id,
Race_id = superHeroViewModel.Race_id,
Publisher_id = superHeroViewModel.Publisher_id,
Alignment_id = superHeroViewModel.Alignment_id,
Height_cm = superHeroViewModel.Height_cm,
Weight_kg = superHeroViewModel.Weight_kg,
SuperHeroActiveYesNo = superHeroViewModel.SuperHeroActiveYesNo
    };

    if (bl.InsertSuperHero(superHero))
    {
    if (superHero.ErrID != 0)
    {
    DisplayAlert(superHero.ErrText);
    }
    else
    {
    superHeroViewModel.SuperHeroId = superHero.SuperHeroId;
    }
    }
    else
    {
    DisplayAlert(MsgText(superHero));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { superHeroViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, SuperHeroViewModel superHeroViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (superHeroViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    SuperHero superHero = new SuperHero()
    {
    SuperHeroId = superHeroViewModel.SuperHeroId,
SuperHeroUserInfoStatusID = superHeroViewModel.SuperHeroUserInfoStatusID,
SuperHeroUserInfoCompanyID = superHeroViewModel.SuperHeroUserInfoCompanyID,
SuperHero_name = superHeroViewModel.SuperHero_name,
Full_name = superHeroViewModel.Full_name,
Gender_id = superHeroViewModel.Gender_id,
Eye_colour_id = superHeroViewModel.Eye_colour_id,
Hair_colour_id = superHeroViewModel.Hair_colour_id,
Skin_colour_id = superHeroViewModel.Skin_colour_id,
Race_id = superHeroViewModel.Race_id,
Publisher_id = superHeroViewModel.Publisher_id,
Alignment_id = superHeroViewModel.Alignment_id,
Height_cm = superHeroViewModel.Height_cm,
Weight_kg = superHeroViewModel.Weight_kg,
SuperHeroActiveYesNo = superHeroViewModel.SuperHeroActiveYesNo
    };

    if (bl.UpdateSuperHero(superHero))
    {
    if (superHero.ErrID != 0)
    {
    DisplayAlert(superHero.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(superHero));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { superHeroViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, SuperHeroViewModel superHeroViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (superHeroViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    SuperHero superHero = bl.GetSuperHeroById(superHeroViewModel.SuperHeroId);

    if (bl.DeleteSuperHero(superHero.SuperHeroId, superHero))
    {
    if (superHero.ErrID != 0)
    {
    DisplayAlert(superHero.ErrText);
    }
    }
    else
    {
    DisplayAlert("SuperHeroId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { superHeroViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(SuperHero superHero)
    {
    string msg = string.Empty;

    if (superHero != null)
    {

    Dictionary<string, string>
    isVal = bl.SuperHeroIsValid(superHero);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "SuperHero cannot be null.";
    }

    return msg;
    }

    }
  
    }
  
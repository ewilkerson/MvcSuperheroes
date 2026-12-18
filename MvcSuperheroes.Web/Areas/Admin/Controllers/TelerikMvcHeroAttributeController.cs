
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
    
    public class TelerikMvcHeroAttributeController : AdminBaseObjectController
    {
    private IHeroAttributeBL bl;

    public TelerikMvcHeroAttributeController()
    {
    bl = new AdminHeroAttributeBL(new AdminHeroAttributeXmlRepository());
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

    List<HeroAttributeViewModel> heroAttributeViewModels = new List<HeroAttributeViewModel>();
    IEnumerable<HeroAttribute> heroAttributes = bl.GetHeroAttributes();
    foreach (var heroAttribute in heroAttributes)
    {
    heroAttributeViewModels.Add(new HeroAttributeViewModel()
    {
    HeroAttributeId = heroAttribute.HeroAttributeId,
Hero_id = heroAttribute.Hero_id,
Attribute_id = heroAttribute.Attribute_id,
Attribute_value = heroAttribute.Attribute_value,
HeroAttributeActiveYesNo = heroAttribute.HeroAttributeActiveYesNo
    });
    }
    return Json(heroAttributeViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, HeroAttributeViewModel heroAttributeViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (heroAttributeViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    HeroAttribute heroAttribute = new HeroAttribute()
    {
    HeroAttributeId = 1,
Hero_id = heroAttributeViewModel.Hero_id,
Attribute_id = heroAttributeViewModel.Attribute_id,
Attribute_value = heroAttributeViewModel.Attribute_value,
HeroAttributeActiveYesNo = heroAttributeViewModel.HeroAttributeActiveYesNo
    };

    if (bl.InsertHeroAttribute(heroAttribute))
    {
    if (heroAttribute.ErrID != 0)
    {
    DisplayAlert(heroAttribute.ErrText);
    }
    else
    {
    heroAttributeViewModel.HeroAttributeId = heroAttribute.HeroAttributeId;
    }
    }
    else
    {
    DisplayAlert(MsgText(heroAttribute));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { heroAttributeViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, HeroAttributeViewModel heroAttributeViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (heroAttributeViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    HeroAttribute heroAttribute = new HeroAttribute()
    {
    HeroAttributeId = heroAttributeViewModel.HeroAttributeId,
Hero_id = heroAttributeViewModel.Hero_id,
Attribute_id = heroAttributeViewModel.Attribute_id,
Attribute_value = heroAttributeViewModel.Attribute_value,
HeroAttributeActiveYesNo = heroAttributeViewModel.HeroAttributeActiveYesNo
    };

    if (bl.UpdateHeroAttribute(heroAttribute))
    {
    if (heroAttribute.ErrID != 0)
    {
    DisplayAlert(heroAttribute.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(heroAttribute));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { heroAttributeViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, HeroAttributeViewModel heroAttributeViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (heroAttributeViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    HeroAttribute heroAttribute = bl.GetHeroAttributeById(heroAttributeViewModel.HeroAttributeId);

    if (bl.DeleteHeroAttribute(heroAttribute.HeroAttributeId, heroAttribute))
    {
    if (heroAttribute.ErrID != 0)
    {
    DisplayAlert(heroAttribute.ErrText);
    }
    }
    else
    {
    DisplayAlert("HeroAttributeId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { heroAttributeViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(HeroAttribute heroAttribute)
    {
    string msg = string.Empty;

    if (heroAttribute != null)
    {

    Dictionary<string, string>
    isVal = bl.HeroAttributeIsValid(heroAttribute);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "HeroAttribute cannot be null.";
    }

    return msg;
    }

    }
  
    }
  
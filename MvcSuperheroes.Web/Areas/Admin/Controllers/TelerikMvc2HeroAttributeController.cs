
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
    
    public class TelerikMvc2HeroAttributeController : AdminBaseObjectController
    {
    // GET: HeroAttribute
    private IHeroAttributeBL bl;

    public TelerikMvc2HeroAttributeController()
    {
    bl = new AdminHeroAttributeBL(new AdminHeroAttributeXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(heroAttributeViewModels);
    }

    // GET: HeroAttribute/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    HeroAttribute heroAttribute = bl.GetHeroAttributeById((int)id);
    if (heroAttribute == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    HeroAttributeViewModel heroAttributeViewModel = new HeroAttributeViewModel()
    {
    HeroAttributeId = heroAttribute.HeroAttributeId,
Hero_id = heroAttribute.Hero_id,
Attribute_id = heroAttribute.Attribute_id,
Attribute_value = heroAttribute.Attribute_value,
HeroAttributeActiveYesNo = heroAttribute.HeroAttributeActiveYesNo
    };

    return View(heroAttributeViewModel);

    }


    // GET: HeroAttribute/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: HeroAttribute/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(HeroAttributeViewModel heroAttributeViewModel)
    {
    try
    {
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
    if (heroAttribute.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2HeroAttribute", new { id = heroAttribute.HeroAttributeId, area = "Admin" });
    }
    else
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
    return View(heroAttributeViewModel);
    }

    // GET: HeroAttribute/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    HeroAttribute heroAttribute = bl.GetHeroAttributeById((int)id);
    if (heroAttribute == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    HeroAttributeViewModel heroAttributeViewModel = new HeroAttributeViewModel()
    {
    HeroAttributeId = heroAttribute.HeroAttributeId,
Hero_id = heroAttribute.Hero_id,
Attribute_id = heroAttribute.Attribute_id,
Attribute_value = heroAttribute.Attribute_value,
HeroAttributeActiveYesNo = heroAttribute.HeroAttributeActiveYesNo
    };

    return View(heroAttributeViewModel);

    }

    // POST: HeroAttribute/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, HeroAttributeViewModel heroAttributeViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (heroAttribute.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2HeroAttribute", new { id = heroAttribute.HeroAttributeId, area = "Admin" });
    }
    else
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
    return View(heroAttributeViewModel);
    }


    // POST: HeroAttribute/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    HeroAttribute heroAttribute = bl.GetHeroAttributeById(id);
    if (heroAttribute != null)
    {

    if (bl.DeleteHeroAttribute(id, heroAttribute))
    {
    if (heroAttribute.ErrID != 0)
    {
    msg = heroAttribute.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "HeroAttributeId cannot be zero.";
    }
    }
    else
    {
    msg = "HeroAttribute is null.";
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
  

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
    
    public class TelerikMvc2SuperHeroController : AdminBaseObjectController
    {
    // GET: SuperHero
    private ISuperHeroBL bl;

    public TelerikMvc2SuperHeroController()
    {
    bl = new AdminSuperHeroBL(new AdminSuperHeroXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(superHeroViewModels);
    }

    // GET: SuperHero/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    SuperHero superHero = bl.GetSuperHeroById((int)id);
    if (superHero == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    SuperHeroViewModel superHeroViewModel = new SuperHeroViewModel()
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
    };

    return View(superHeroViewModel);

    }


    // GET: SuperHero/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: SuperHero/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(SuperHeroViewModel superHeroViewModel)
    {
    try
    {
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
    if (superHero.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2SuperHero", new { id = superHero.SuperHeroId, area = "Admin" });
    }
    else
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
    return View(superHeroViewModel);
    }

    // GET: SuperHero/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    SuperHero superHero = bl.GetSuperHeroById((int)id);
    if (superHero == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    SuperHeroViewModel superHeroViewModel = new SuperHeroViewModel()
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
    };

    return View(superHeroViewModel);

    }

    // POST: SuperHero/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, SuperHeroViewModel superHeroViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (superHero.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2SuperHero", new { id = superHero.SuperHeroId, area = "Admin" });
    }
    else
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
    return View(superHeroViewModel);
    }


    // POST: SuperHero/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    SuperHero superHero = bl.GetSuperHeroById(id);
    if (superHero != null)
    {

    if (bl.DeleteSuperHero(id, superHero))
    {
    if (superHero.ErrID != 0)
    {
    msg = superHero.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "SuperHeroId cannot be zero.";
    }
    }
    else
    {
    msg = "SuperHero is null.";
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
  
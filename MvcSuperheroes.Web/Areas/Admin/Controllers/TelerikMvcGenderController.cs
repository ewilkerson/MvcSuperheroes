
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
    
    public class TelerikMvcGenderController : AdminBaseObjectController
    {
    private IGenderBL bl;

    public TelerikMvcGenderController()
    {
    bl = new AdminGenderBL(new AdminGenderXmlRepository());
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

    List<GenderViewModel> genderViewModels = new List<GenderViewModel>();
    IEnumerable<Gender> genders = bl.GetGenders();
    foreach (var gender in genders)
    {
    genderViewModels.Add(new GenderViewModel()
    {
    GenderId = gender.GenderId,
GenderName = gender.GenderName,
GenderActiveYesNo = gender.GenderActiveYesNo
    });
    }
    return Json(genderViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, GenderViewModel genderViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (genderViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Gender gender = new Gender()
    {
    GenderId = 1,
GenderName = genderViewModel.GenderName,
GenderActiveYesNo = genderViewModel.GenderActiveYesNo
    };

    if (bl.InsertGender(gender))
    {
    if (gender.ErrID != 0)
    {
    DisplayAlert(gender.ErrText);
    }
    else
    {
    genderViewModel.GenderId = gender.GenderId;
    }
    }
    else
    {
    DisplayAlert(MsgText(gender));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { genderViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, GenderViewModel genderViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (genderViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Gender gender = new Gender()
    {
    GenderId = genderViewModel.GenderId,
GenderName = genderViewModel.GenderName,
GenderActiveYesNo = genderViewModel.GenderActiveYesNo
    };

    if (bl.UpdateGender(gender))
    {
    if (gender.ErrID != 0)
    {
    DisplayAlert(gender.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(gender));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { genderViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, GenderViewModel genderViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (genderViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Gender gender = bl.GetGenderById(genderViewModel.GenderId);

    if (bl.DeleteGender(gender.GenderId, gender))
    {
    if (gender.ErrID != 0)
    {
    DisplayAlert(gender.ErrText);
    }
    }
    else
    {
    DisplayAlert("GenderId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { genderViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(Gender gender)
    {
    string msg = string.Empty;

    if (gender != null)
    {

    Dictionary<string, string>
    isVal = bl.GenderIsValid(gender);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Gender cannot be null.";
    }

    return msg;
    }

    }
  
    }
  
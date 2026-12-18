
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
    
    public class TelerikMvcColourController : AdminBaseObjectController
    {
    private IColourBL bl;

    public TelerikMvcColourController()
    {
    bl = new AdminColourBL(new AdminColourXmlRepository());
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

    List<ColourViewModel> colourViewModels = new List<ColourViewModel>();
    IEnumerable<Colour> colours = bl.GetColours();
    foreach (var colour in colours)
    {
    colourViewModels.Add(new ColourViewModel()
    {
    ColourId = colour.ColourId,
ColourName = colour.ColourName,
ColourActiveYesNo = colour.ColourActiveYesNo
    });
    }
    return Json(colourViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, ColourViewModel colourViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (colourViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Colour colour = new Colour()
    {
    ColourId = 1,
ColourName = colourViewModel.ColourName,
ColourActiveYesNo = colourViewModel.ColourActiveYesNo
    };

    if (bl.InsertColour(colour))
    {
    if (colour.ErrID != 0)
    {
    DisplayAlert(colour.ErrText);
    }
    else
    {
    colourViewModel.ColourId = colour.ColourId;
    }
    }
    else
    {
    DisplayAlert(MsgText(colour));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { colourViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, ColourViewModel colourViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (colourViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Colour colour = new Colour()
    {
    ColourId = colourViewModel.ColourId,
ColourName = colourViewModel.ColourName,
ColourActiveYesNo = colourViewModel.ColourActiveYesNo
    };

    if (bl.UpdateColour(colour))
    {
    if (colour.ErrID != 0)
    {
    DisplayAlert(colour.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(colour));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { colourViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, ColourViewModel colourViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (colourViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Colour colour = bl.GetColourById(colourViewModel.ColourId);

    if (bl.DeleteColour(colour.ColourId, colour))
    {
    if (colour.ErrID != 0)
    {
    DisplayAlert(colour.ErrText);
    }
    }
    else
    {
    DisplayAlert("ColourId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { colourViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(Colour colour)
    {
    string msg = string.Empty;

    if (colour != null)
    {

    Dictionary<string, string>
    isVal = bl.ColourIsValid(colour);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Colour cannot be null.";
    }

    return msg;
    }

    }
  
    }
  
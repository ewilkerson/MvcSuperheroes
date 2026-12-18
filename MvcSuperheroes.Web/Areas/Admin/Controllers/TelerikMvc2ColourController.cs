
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
    
    public class TelerikMvc2ColourController : AdminBaseObjectController
    {
    // GET: Colour
    private IColourBL bl;

    public TelerikMvc2ColourController()
    {
    bl = new AdminColourBL(new AdminColourXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(colourViewModels);
    }

    // GET: Colour/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Colour colour = bl.GetColourById((int)id);
    if (colour == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    ColourViewModel colourViewModel = new ColourViewModel()
    {
    ColourId = colour.ColourId,
ColourName = colour.ColourName,
ColourActiveYesNo = colour.ColourActiveYesNo
    };

    return View(colourViewModel);

    }


    // GET: Colour/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Colour/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(ColourViewModel colourViewModel)
    {
    try
    {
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
    if (colour.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Colour", new { id = colour.ColourId, area = "Admin" });
    }
    else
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
    return View(colourViewModel);
    }

    // GET: Colour/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Colour colour = bl.GetColourById((int)id);
    if (colour == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    ColourViewModel colourViewModel = new ColourViewModel()
    {
    ColourId = colour.ColourId,
ColourName = colour.ColourName,
ColourActiveYesNo = colour.ColourActiveYesNo
    };

    return View(colourViewModel);

    }

    // POST: Colour/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, ColourViewModel colourViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (colour.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Colour", new { id = colour.ColourId, area = "Admin" });
    }
    else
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
    return View(colourViewModel);
    }


    // POST: Colour/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Colour colour = bl.GetColourById(id);
    if (colour != null)
    {

    if (bl.DeleteColour(id, colour))
    {
    if (colour.ErrID != 0)
    {
    msg = colour.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "ColourId cannot be zero.";
    }
    }
    else
    {
    msg = "Colour is null.";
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
  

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
    
    public class TelerikMvc2AlignmentController : AdminBaseObjectController
    {
    // GET: Alignment
    private IAlignmentBL bl;

    public TelerikMvc2AlignmentController()
    {
    bl = new AdminAlignmentBL(new AdminAlignmentXmlRepository());
    }

    public ActionResult Index()
    {
    List<AlignmentViewModel> alignmentViewModels = new List<AlignmentViewModel>();
    IEnumerable<Alignment> alignments = bl.GetAlignments();
    foreach (var alignment in alignments)
    {
    alignmentViewModels.Add(new AlignmentViewModel()
    {
    AlignmentId = alignment.AlignmentId,
AlignmentName = alignment.AlignmentName,
AlignmentActiveYesNo = alignment.AlignmentActiveYesNo
    });
    }


    return View(alignmentViewModels);
    }

    // GET: Alignment/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Alignment alignment = bl.GetAlignmentById((int)id);
    if (alignment == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    AlignmentViewModel alignmentViewModel = new AlignmentViewModel()
    {
    AlignmentId = alignment.AlignmentId,
AlignmentName = alignment.AlignmentName,
AlignmentActiveYesNo = alignment.AlignmentActiveYesNo
    };

    return View(alignmentViewModel);

    }


    // GET: Alignment/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Alignment/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(AlignmentViewModel alignmentViewModel)
    {
    try
    {
    if (alignmentViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Alignment alignment = new Alignment()
    {
    AlignmentId = 1,
AlignmentName = alignmentViewModel.AlignmentName,
AlignmentActiveYesNo = alignmentViewModel.AlignmentActiveYesNo
    };

    if (bl.InsertAlignment(alignment))
    {
    if (alignment.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Alignment", new { id = alignment.AlignmentId, area = "Admin" });
    }
    else
    {
    DisplayAlert(alignment.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(alignment));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(alignmentViewModel);
    }

    // GET: Alignment/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Alignment alignment = bl.GetAlignmentById((int)id);
    if (alignment == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    AlignmentViewModel alignmentViewModel = new AlignmentViewModel()
    {
    AlignmentId = alignment.AlignmentId,
AlignmentName = alignment.AlignmentName,
AlignmentActiveYesNo = alignment.AlignmentActiveYesNo
    };

    return View(alignmentViewModel);

    }

    // POST: Alignment/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, AlignmentViewModel alignmentViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    if (alignmentViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Alignment alignment = new Alignment()
    {
    AlignmentId = alignmentViewModel.AlignmentId,
AlignmentName = alignmentViewModel.AlignmentName,
AlignmentActiveYesNo = alignmentViewModel.AlignmentActiveYesNo
    };

    if (bl.UpdateAlignment(alignment))
    {
    if (alignment.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Alignment", new { id = alignment.AlignmentId, area = "Admin" });
    }
    else
    {
    DisplayAlert(alignment.ErrText);

    }
    }
    else
    {

    DisplayAlert(MsgText(alignment));
    }
    }
    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }
    return View(alignmentViewModel);
    }


    // POST: Alignment/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Alignment alignment = bl.GetAlignmentById(id);
    if (alignment != null)
    {

    if (bl.DeleteAlignment(id, alignment))
    {
    if (alignment.ErrID != 0)
    {
    msg = alignment.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "AlignmentId cannot be zero.";
    }
    }
    else
    {
    msg = "Alignment is null.";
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

    protected string MsgText(Alignment alignment)
    {
    string msg = string.Empty;

    if (alignment != null)
    {

    Dictionary<string, string>
    isVal = bl.AlignmentIsValid(alignment);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Alignment cannot be null.";
    }

    return msg;
    }

    }

  
    }
  
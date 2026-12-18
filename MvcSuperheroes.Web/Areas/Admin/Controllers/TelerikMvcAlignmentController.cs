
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
    
    public class TelerikMvcAlignmentController : AdminBaseObjectController
    {
    private IAlignmentBL bl;

    public TelerikMvcAlignmentController()
    {
    bl = new AdminAlignmentBL(new AdminAlignmentXmlRepository());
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
    return Json(alignmentViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, AlignmentViewModel alignmentViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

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
    if (alignment.ErrID != 0)
    {
    DisplayAlert(alignment.ErrText);
    }
    else
    {
    alignmentViewModel.AlignmentId = alignment.AlignmentId;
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

    return Json(new[] { alignmentViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, AlignmentViewModel alignmentViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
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
    if (alignment.ErrID != 0)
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

    return Json(new[] { alignmentViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, AlignmentViewModel alignmentViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (alignmentViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Alignment alignment = bl.GetAlignmentById(alignmentViewModel.AlignmentId);

    if (bl.DeleteAlignment(alignment.AlignmentId, alignment))
    {
    if (alignment.ErrID != 0)
    {
    DisplayAlert(alignment.ErrText);
    }
    }
    else
    {
    DisplayAlert("AlignmentId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { alignmentViewModel }.ToDataSourceResult(request, ModelState));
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
  
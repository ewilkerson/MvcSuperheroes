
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
    
    public class TelerikMvcRaceController : AdminBaseObjectController
    {
    private IRaceBL bl;

    public TelerikMvcRaceController()
    {
    bl = new AdminRaceBL(new AdminRaceXmlRepository());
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

    List<RaceViewModel> raceViewModels = new List<RaceViewModel>();
    IEnumerable<Race> races = bl.GetRaces();
    foreach (var race in races)
    {
    raceViewModels.Add(new RaceViewModel()
    {
    RaceId = race.RaceId,
RaceName = race.RaceName,
RaceActiveYesNo = race.RaceActiveYesNo
    });
    }
    return Json(raceViewModels.ToDataSourceResult(request));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Create([DataSourceRequest] DataSourceRequest request, RaceViewModel raceViewModel)
    {
    try
    {
    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (raceViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Race race = new Race()
    {
    RaceId = 1,
RaceName = raceViewModel.RaceName,
RaceActiveYesNo = raceViewModel.RaceActiveYesNo
    };

    if (bl.InsertRace(race))
    {
    if (race.ErrID != 0)
    {
    DisplayAlert(race.ErrText);
    }
    else
    {
    raceViewModel.RaceId = race.RaceId;
    }
    }
    else
    {
    DisplayAlert(MsgText(race));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { raceViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Update([DataSourceRequest] DataSourceRequest request, RaceViewModel raceViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (raceViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {
    Race race = new Race()
    {
    RaceId = raceViewModel.RaceId,
RaceName = raceViewModel.RaceName,
RaceActiveYesNo = raceViewModel.RaceActiveYesNo
    };

    if (bl.UpdateRace(race))
    {
    if (race.ErrID != 0)
    {
    DisplayAlert(race.ErrText);
    }
    }
    else
    {
    DisplayAlert(MsgText(race));
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { raceViewModel }.ToDataSourceResult(request, ModelState));
    }

    [AcceptVerbs(HttpVerbs.Post)]
    [ValidateAntiForgeryToken]
    public ActionResult EditingPopup_Destroy([DataSourceRequest] DataSourceRequest request, RaceViewModel raceViewModel)
    {
    try
    {

    if (request == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (raceViewModel == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    if (ModelState.IsValid)
    {

    Race race = bl.GetRaceById(raceViewModel.RaceId);

    if (bl.DeleteRace(race.RaceId, race))
    {
    if (race.ErrID != 0)
    {
    DisplayAlert(race.ErrText);
    }
    }
    else
    {
    DisplayAlert("RaceId cannot be zero.");
    }
    }

    }
    catch (DataException exception)
    {
    //Log the error (uncomment dex variable name and add a line here to write a log.
    DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
    Log4ExceptionConnDb.Ex(exception);
    }

    return Json(new[] { raceViewModel }.ToDataSourceResult(request, ModelState));
    }

    protected string MsgText(Race race)
    {
    string msg = string.Empty;

    if (race != null)
    {

    Dictionary<string, string>
    isVal = bl.RaceIsValid(race);


    foreach (var kvp in isVal)
    msg += "*\t" + kvp.Value + "\n";

    }
    else
    {
    msg = "Race cannot be null.";
    }

    return msg;
    }

    }
  
    }
  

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
    
    public class TelerikMvc2RaceController : AdminBaseObjectController
    {
    // GET: Race
    private IRaceBL bl;

    public TelerikMvc2RaceController()
    {
    bl = new AdminRaceBL(new AdminRaceXmlRepository());
    }

    public ActionResult Index()
    {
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


    return View(raceViewModels);
    }

    // GET: Race/Details
    public ActionResult Details(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Race race = bl.GetRaceById((int)id);
    if (race == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RaceViewModel raceViewModel = new RaceViewModel()
    {
    RaceId = race.RaceId,
RaceName = race.RaceName,
RaceActiveYesNo = race.RaceActiveYesNo
    };

    return View(raceViewModel);

    }


    // GET: Race/Create
    public ActionResult Create()
    {
    return View();
    }

    // POST: Race/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(RaceViewModel raceViewModel)
    {
    try
    {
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
    if (race.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Race", new { id = race.RaceId, area = "Admin" });
    }
    else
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
    return View(raceViewModel);
    }

    // GET: Race/Edit/5
    public ActionResult Edit(int? id)
    {
    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
    }

    Race race = bl.GetRaceById((int)id);
    if (race == null)
    {
    return RedirectToAction("NotFound", "Error", new { area = "" });
    }

    RaceViewModel raceViewModel = new RaceViewModel()
    {
    RaceId = race.RaceId,
RaceName = race.RaceName,
RaceActiveYesNo = race.RaceActiveYesNo
    };

    return View(raceViewModel);

    }

    // POST: Race/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(int? id, RaceViewModel raceViewModel)
    {
    try
    {

    if (!id.HasValue)
    {
    return RedirectToAction("BadRequest", "Error", new { area = "" });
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
    if (race.ErrID == 0)
    {
    return RedirectToAction("Edit", "TelerikMvc2Race", new { id = race.RaceId, area = "Admin" });
    }
    else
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
    return View(raceViewModel);
    }


    // POST: Race/Delete/5
    [HttpPost]
    public JsonResult Delete(int id)
    {
    string msg = string.Empty;

    try
    {
    if (id != 0)
    {
    Race race = bl.GetRaceById(id);
    if (race != null)
    {

    if (bl.DeleteRace(id, race))
    {
    if (race.ErrID != 0)
    {
    msg = race.ErrText;
    }
    else
    {
    return Json(new { success = true, message = "Delete Successfully" }, JsonRequestBehavior.AllowGet);
    }
    }
    else
    {
    msg = "RaceId cannot be zero.";
    }
    }
    else
    {
    msg = "Race is null.";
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
  
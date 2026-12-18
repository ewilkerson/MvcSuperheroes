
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

    public class TelerikMvc2ViewSuperHeroController : AdminBaseObjectController
    {
        // GET: ViewSuperHero
        private IViewSuperHeroBL bl;


        public TelerikMvc2ViewSuperHeroController()
        {
            bl = new AdminViewSuperHeroBL(new AdminViewSuperHeroXmlRepository());
        }

        private void BindUserInfo(int id)
        {
            try
            {
                if (id != 0)
                {
                    IEnumerable<SuperHeroApprove> viewSuperHeroApprovesLists = bl.GetViewSuperHeroApprovesById(id);
                    ViewData["viewSuperHeroApprovesLists"] = viewSuperHeroApprovesLists;

                    IEnumerable<SuperHeroLog> viewSuperHeroLogsLists = bl.GetViewSuperHeroLogsById(id);
                    ViewData["viewSuperHeroLogsLists"] = viewSuperHeroLogsLists;
                }
                else
                {
                    DisplayAlert("id cannot be zero.");
                }
            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.Ex(exception);
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");

            }
        }

        private void BindUserInfo2()
        {
            try
            {
                int userInfoID = SessionBool() ? (int)Session[SessionName() + "UserInfoID"] : 0;
                IEnumerable<UserInfoUserInfoCompanyXref> userInfoUserInfoCompanyXrefLists = bl.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
                ViewData["userInfoUserInfoCompanyXrefLists"] = userInfoUserInfoCompanyXrefLists;

                IGenderBL blGender = new AdminGenderBL(new AdminGenderXmlRepository());
                IEnumerable<Gender> genderLists = blGender.GetGenders();
                ViewData["genderLists"] = genderLists;

                IColourBL blColour = new AdminColourBL(new AdminColourXmlRepository());
                IEnumerable<Colour> colourLists = blColour.GetColours();
                ViewData["colourLists"] = colourLists;

                IRaceBL blRace = new AdminRaceBL(new AdminRaceXmlRepository());
                IEnumerable<Race> raceLists = blRace.GetRaces();
                ViewData["raceLists"] = raceLists;

                IPublisherBL blPublisher = new AdminPublisherBL(new AdminPublisherXmlRepository());
                IEnumerable<Publisher> publisherLists = blPublisher.GetPublishers();
                ViewData["publisherLists"] = publisherLists;

                IAlignmentBL blAlignment = new AdminAlignmentBL(new AdminAlignmentXmlRepository());
                IEnumerable<Alignment> alignmentLists = blAlignment.GetAlignments();
                ViewData["alignmentLists"] = alignmentLists;

            }
            catch (Exception exception)
            {
                Log4ExceptionConnDb.Ex(exception);
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");

            }
        }

        public ActionResult Index()
        {
            List<ViewSuperHeroViewModel> viewSuperHeroViewModels = new List<ViewSuperHeroViewModel>();
            int userInfoID = SessionBool() ? (int)Session[SessionName() + "UserInfoID"] : 0;
            IEnumerable<ViewSuperHero> viewSuperHeros = bl.GetViewSuperHeros(userInfoID);
            foreach (var viewSuperHero in viewSuperHeros)
            {
                viewSuperHeroViewModels.Add(new ViewSuperHeroViewModel()
                {
                    SuperHeroId = viewSuperHero.SuperHeroId,
                    SuperHeroUserInfoStatusID = viewSuperHero.SuperHeroUserInfoStatusID,
                    SuperHeroUserInfoCompanyID = viewSuperHero.SuperHeroUserInfoCompanyID,
                    SuperHero_name = viewSuperHero.SuperHero_name,
                    Full_name = viewSuperHero.Full_name,
                    Gender_id = viewSuperHero.Gender_id,
                    Eye_colour_id = viewSuperHero.Eye_colour_id,
                    Hair_colour_id = viewSuperHero.Hair_colour_id,
                    Skin_colour_id = viewSuperHero.Skin_colour_id,
                    Race_id = viewSuperHero.Race_id,
                    Publisher_id = viewSuperHero.Publisher_id,
                    Alignment_id = viewSuperHero.Alignment_id,
                    Height_cm = viewSuperHero.Height_cm,
                    Weight_kg = viewSuperHero.Weight_kg,
                    SuperHeroActiveYesNo = viewSuperHero.SuperHeroActiveYesNo,
                    UserInfoCompanyName = viewSuperHero.UserInfoCompanyName,
                    UserInfoStatusName = viewSuperHero.UserInfoStatusName,
                    GenderName = viewSuperHero.GenderName,
                    RaceName = viewSuperHero.RaceName,
                    Publisher_name = viewSuperHero.Publisher_name,
                    AlignmentName = viewSuperHero.AlignmentName,
                    EyeColourName = viewSuperHero.EyeColourName,
                    HairColourName = viewSuperHero.HairColourName,
                    SkinColourName = viewSuperHero.SkinColourName

                });
            }

            return View(viewSuperHeroViewModels);
        }

        // GET: ViewSuperHero/Details
        public ActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            ViewSuperHero viewSuperHero = bl.GetViewSuperHeroById((int)id);
            if (viewSuperHero == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            ViewSuperHeroViewModel viewSuperHeroViewModel = new ViewSuperHeroViewModel()
            {
                SuperHeroId = viewSuperHero.SuperHeroId,
                SuperHeroUserInfoStatusID = viewSuperHero.SuperHeroUserInfoStatusID,
                SuperHeroUserInfoCompanyID = viewSuperHero.SuperHeroUserInfoCompanyID,
                SuperHero_name = viewSuperHero.SuperHero_name,
                Full_name = viewSuperHero.Full_name,
                Gender_id = viewSuperHero.Gender_id,
                Eye_colour_id = viewSuperHero.Eye_colour_id,
                Hair_colour_id = viewSuperHero.Hair_colour_id,
                Skin_colour_id = viewSuperHero.Skin_colour_id,
                Race_id = viewSuperHero.Race_id,
                Publisher_id = viewSuperHero.Publisher_id,
                Alignment_id = viewSuperHero.Alignment_id,
                Height_cm = viewSuperHero.Height_cm,
                Weight_kg = viewSuperHero.Weight_kg,
                SuperHeroActiveYesNo = viewSuperHero.SuperHeroActiveYesNo,
                UserInfoCompanyName = viewSuperHero.UserInfoCompanyName,
                UserInfoStatusName = viewSuperHero.UserInfoStatusName,
                GenderName = viewSuperHero.GenderName,
                RaceName = viewSuperHero.RaceName,
                Publisher_name = viewSuperHero.Publisher_name,
                AlignmentName = viewSuperHero.AlignmentName,
                EyeColourName = viewSuperHero.EyeColourName,
                HairColourName = viewSuperHero.HairColourName,
                SkinColourName = viewSuperHero.SkinColourName

            };
            BindUserInfo((int)id);
            return View(viewSuperHeroViewModel);

        }


        // GET: ViewSuperHero/Create
        public ActionResult Create()
        {
            ViewSuperHeroViewModel viewSuperHeroViewModel = new ViewSuperHeroViewModel()
            {
                SuperHeroId = 1,
                SuperHeroUserInfoStatusID = (int)EnumUserInfoStatus.Created,
                SuperHeroUserInfoCompanyID = 1,
                UserInfoStatusName = "Not Created",
                Gender_id = 1,
                Eye_colour_id = 1,
                Hair_colour_id = 1,
                Skin_colour_id = 1,
                Race_id = 1,
                Publisher_id = 1,
                Alignment_id = 1,

            };
            BindUserInfo2();
            return View(viewSuperHeroViewModel);
        }

        // POST: ViewSuperHero/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ViewSuperHeroViewModel viewSuperHeroViewModel)
        {
            try
            {

                if (viewSuperHeroViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                int userInfoCompanyID;
                bool successUserInfoCompanyID = int.TryParse(viewSuperHeroViewModel.UserInfoCompanyIDString, out userInfoCompanyID);
                if (!successUserInfoCompanyID)
                {
                    userInfoCompanyID = 0;
                }
                viewSuperHeroViewModel.SuperHeroUserInfoCompanyID = userInfoCompanyID;

                int gender_id;
                bool successGender_id = int.TryParse(viewSuperHeroViewModel.Gender_idString, out gender_id);
                if (!successGender_id)
                {
                    gender_id = 0;
                }
                viewSuperHeroViewModel.Gender_id = gender_id;

                int eye_colour_id;
                bool successEye_colour_id = int.TryParse(viewSuperHeroViewModel.Eye_colour_idString, out eye_colour_id);
                if (!successEye_colour_id)
                {
                    eye_colour_id = 0;
                }
                viewSuperHeroViewModel.Eye_colour_id = eye_colour_id;

                int hair_colour_id;
                bool successHair_colour_id = int.TryParse(viewSuperHeroViewModel.Hair_colour_idString, out hair_colour_id);
                if (!successHair_colour_id)
                {
                    hair_colour_id = 0;
                }
                viewSuperHeroViewModel.Hair_colour_id = hair_colour_id;

                int skin_colour_id;
                bool successSkin_colour_id = int.TryParse(viewSuperHeroViewModel.Skin_colour_idString, out skin_colour_id);
                if (!successSkin_colour_id)
                {
                    skin_colour_id = 0;
                }
                viewSuperHeroViewModel.Skin_colour_id = skin_colour_id;

                int race_id;
                bool successRace_id = int.TryParse(viewSuperHeroViewModel.Race_idString, out race_id);
                if (!successRace_id)
                {
                    race_id = 0;
                }
                viewSuperHeroViewModel.Race_id = race_id;

                int publisher_id;
                bool successPublisher_id = int.TryParse(viewSuperHeroViewModel.Publisher_idString, out publisher_id);
                if (!successPublisher_id)
                {
                    publisher_id = 0;
                }
                viewSuperHeroViewModel.Publisher_id = publisher_id;

                int alignment_id;
                bool successAlignment_id = int.TryParse(viewSuperHeroViewModel.Alignment_idString, out alignment_id);
                if (!successAlignment_id)
                {
                    alignment_id = 0;
                }
                viewSuperHeroViewModel.Alignment_id = alignment_id;


                if (ModelState.IsValid)
                {

                    ViewSuperHero viewSuperHero = new ViewSuperHero()
                    {
                        SuperHeroId = viewSuperHeroViewModel.SuperHeroId,
                        SuperHeroUserInfoStatusID = viewSuperHeroViewModel.SuperHeroUserInfoStatusID,
                        SuperHeroUserInfoCompanyID = viewSuperHeroViewModel.SuperHeroUserInfoCompanyID,
                        SuperHero_name = viewSuperHeroViewModel.SuperHero_name,
                        Full_name = viewSuperHeroViewModel.Full_name,
                        Gender_id = viewSuperHeroViewModel.Gender_id,
                        Eye_colour_id = viewSuperHeroViewModel.Eye_colour_id,
                        Hair_colour_id = viewSuperHeroViewModel.Hair_colour_id,
                        Skin_colour_id = viewSuperHeroViewModel.Skin_colour_id,
                        Race_id = viewSuperHeroViewModel.Race_id,
                        Publisher_id = viewSuperHeroViewModel.Publisher_id,
                        Alignment_id = viewSuperHeroViewModel.Alignment_id,
                        Height_cm = viewSuperHeroViewModel.Height_cm,
                        Weight_kg = viewSuperHeroViewModel.Weight_kg,
                        SuperHeroActiveYesNo = viewSuperHeroViewModel.SuperHeroActiveYesNo
                    };

                    if (bl.InsertViewSuperHero(viewSuperHero))
                    {
                        if (viewSuperHero.ErrID == 0)
                        {
                            return RedirectToAction("Edit", "TelerikMvc2ViewSuperHero", new { id = viewSuperHero.SuperHeroId, area = "Admin" });
                        }
                        else
                        {
                            DisplayAlert(viewSuperHero.ErrText);
                        }
                    }
                    else
                    {
                        DisplayAlert(MsgText(viewSuperHero));
                    }
                }

                BindUserInfo2();

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return View(viewSuperHeroViewModel);
        }


        // GET: ViewSuperHero/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            ViewSuperHero viewSuperHero = bl.GetViewSuperHeroById((int)id);
            if (viewSuperHero == null)
            {
                return RedirectToAction("NotFound", "Error", new { area = "" });
            }

            ViewSuperHeroViewModel viewSuperHeroViewModel = new ViewSuperHeroViewModel()
            {
                SuperHeroId = viewSuperHero.SuperHeroId,
                SuperHeroUserInfoStatusID = viewSuperHero.SuperHeroUserInfoStatusID,
                SuperHeroUserInfoCompanyID = viewSuperHero.SuperHeroUserInfoCompanyID,
                SuperHero_name = viewSuperHero.SuperHero_name,
                Full_name = viewSuperHero.Full_name,
                Gender_id = viewSuperHero.Gender_id,
                Eye_colour_id = viewSuperHero.Eye_colour_id,
                Hair_colour_id = viewSuperHero.Hair_colour_id,
                Skin_colour_id = viewSuperHero.Skin_colour_id,
                Race_id = viewSuperHero.Race_id,
                Publisher_id = viewSuperHero.Publisher_id,
                Alignment_id = viewSuperHero.Alignment_id,
                Height_cm = viewSuperHero.Height_cm,
                Weight_kg = viewSuperHero.Weight_kg,
                SuperHeroActiveYesNo = viewSuperHero.SuperHeroActiveYesNo,
                UserInfoCompanyName = viewSuperHero.UserInfoCompanyName,
                UserInfoStatusName = viewSuperHero.UserInfoStatusName,

                UserInfoCompanyIDString = viewSuperHero.SuperHeroUserInfoCompanyID.ToString(),
                Gender_idString = viewSuperHero.Gender_id.ToString(),
                Eye_colour_idString = viewSuperHero.Eye_colour_id.ToString(),
                Hair_colour_idString = viewSuperHero.Hair_colour_id.ToString(),
                Skin_colour_idString = viewSuperHero.Skin_colour_id.ToString(),
                Race_idString = viewSuperHero.Race_id.ToString(),
                Publisher_idString = viewSuperHero.Publisher_id.ToString(),
                Alignment_idString = viewSuperHero.Alignment_id.ToString(),
                GenderName = viewSuperHero.GenderName,
                RaceName = viewSuperHero.RaceName,
                Publisher_name = viewSuperHero.Publisher_name,
                AlignmentName = viewSuperHero.AlignmentName,
                EyeColourName = viewSuperHero.EyeColourName,
                HairColourName = viewSuperHero.HairColourName,
                SkinColourName = viewSuperHero.SkinColourName

            };

            ButtonEditApprovedYesNo((int)id, viewSuperHeroViewModel.SuperHeroUserInfoStatusID);
            BindUserInfo((int)id);
            BindUserInfo2();

            return View(viewSuperHeroViewModel);

        }

        // POST: ViewSuperHero/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int? id, string buttonForm, ViewSuperHeroViewModel viewSuperHeroViewModel)
        {
            try
            {

                if (!id.HasValue)
                {
                    return RedirectToAction("BadRequest", "Error", new { area = "" });
                }

                if (viewSuperHeroViewModel == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                int userInfoCompanyID;
                bool successUserInfoCompanyID = int.TryParse(viewSuperHeroViewModel.UserInfoCompanyIDString, out userInfoCompanyID);
                if (!successUserInfoCompanyID)
                {
                    userInfoCompanyID = 0;
                }
                viewSuperHeroViewModel.SuperHeroUserInfoCompanyID = userInfoCompanyID;

                int gender_id;
                bool successGender_id = int.TryParse(viewSuperHeroViewModel.Gender_idString, out gender_id);
                if (!successGender_id)
                {
                    gender_id = 0;
                }
                viewSuperHeroViewModel.Gender_id = gender_id;

                int eye_colour_id;
                bool successEye_colour_id = int.TryParse(viewSuperHeroViewModel.Eye_colour_idString, out eye_colour_id);
                if (!successEye_colour_id)
                {
                    eye_colour_id = 0;
                }
                viewSuperHeroViewModel.Eye_colour_id = eye_colour_id;

                int hair_colour_id;
                bool successHair_colour_id = int.TryParse(viewSuperHeroViewModel.Hair_colour_idString, out hair_colour_id);
                if (!successHair_colour_id)
                {
                    hair_colour_id = 0;
                }
                viewSuperHeroViewModel.Hair_colour_id = hair_colour_id;

                int skin_colour_id;
                bool successSkin_colour_id = int.TryParse(viewSuperHeroViewModel.Skin_colour_idString, out skin_colour_id);
                if (!successSkin_colour_id)
                {
                    skin_colour_id = 0;
                }
                viewSuperHeroViewModel.Skin_colour_id = skin_colour_id;

                int race_id;
                bool successRace_id = int.TryParse(viewSuperHeroViewModel.Race_idString, out race_id);
                if (!successRace_id)
                {
                    race_id = 0;
                }
                viewSuperHeroViewModel.Race_id = race_id;

                int publisher_id;
                bool successPublisher_id = int.TryParse(viewSuperHeroViewModel.Publisher_idString, out publisher_id);
                if (!successPublisher_id)
                {
                    publisher_id = 0;
                }
                viewSuperHeroViewModel.Publisher_id = publisher_id;

                int alignment_id;
                bool successAlignment_id = int.TryParse(viewSuperHeroViewModel.Alignment_idString, out alignment_id);
                if (!successAlignment_id)
                {
                    alignment_id = 0;
                }
                viewSuperHeroViewModel.Alignment_id = alignment_id;


                if (ModelState.IsValid)
                {

                    if (buttonForm == "E" || buttonForm == "S")
                    {

                        ViewSuperHero viewSuperHero = new ViewSuperHero()
                        {
                            SuperHeroId = viewSuperHeroViewModel.SuperHeroId,
                            SuperHeroUserInfoStatusID = viewSuperHeroViewModel.SuperHeroUserInfoStatusID,
                            SuperHeroUserInfoCompanyID = viewSuperHeroViewModel.SuperHeroUserInfoCompanyID,
                            SuperHero_name = viewSuperHeroViewModel.SuperHero_name,
                            Full_name = viewSuperHeroViewModel.Full_name,
                            Gender_id = viewSuperHeroViewModel.Gender_id,
                            Eye_colour_id = viewSuperHeroViewModel.Eye_colour_id,
                            Hair_colour_id = viewSuperHeroViewModel.Hair_colour_id,
                            Skin_colour_id = viewSuperHeroViewModel.Skin_colour_id,
                            Race_id = viewSuperHeroViewModel.Race_id,
                            Publisher_id = viewSuperHeroViewModel.Publisher_id,
                            Alignment_id = viewSuperHeroViewModel.Alignment_id,
                            Height_cm = viewSuperHeroViewModel.Height_cm,
                            Weight_kg = viewSuperHeroViewModel.Weight_kg,
                            SuperHeroActiveYesNo = viewSuperHeroViewModel.SuperHeroActiveYesNo
                        };

                        if (buttonForm == "E")
                        {

                            if (bl.UpdateViewSuperHero(viewSuperHero))
                            {
                                if (viewSuperHero.ErrID != 0)
                                {
                                    DisplayAlert(viewSuperHero.ErrText);
                                }
                                else
                                {
                                    return RedirectToAction("Edit", "TelerikMvc2ViewSuperHero", new { id = viewSuperHero.SuperHeroId, area = "Admin" });
                                }
                            }
                            else
                            {
                                DisplayAlert(MsgText(viewSuperHero));
                            }
                        }
                        else if (buttonForm == "S")
                        {
                            viewSuperHero.SuperHeroUserInfoStatusID = (int)EnumUserInfoStatus.Signed;
                            if (bl.SignedUnsignedUpdateViewSuperHero(viewSuperHero))
                            {
                                if (viewSuperHero.ErrID != 0)
                                {
                                    DisplayAlert(viewSuperHero.ErrText);
                                }
                                else
                                {
                                    MailMessage(viewSuperHero);
                                    return RedirectToAction("Edit", "TelerikMvc2ViewSuperHero", new { id = viewSuperHero.SuperHeroId, area = "Admin" });
                                }

                            }
                            else
                            {
                                DisplayAlert(MsgText(viewSuperHero));
                            }
                        }
                    }

                }
                else if (buttonForm == "U")
                {

                    ViewSuperHero viewSuperHero = bl.GetViewSuperHeroById((int)id);

                    viewSuperHero.SuperHeroUserInfoStatusID = (int)EnumUserInfoStatus.Unsigned;

                    if (bl.SignedUnsignedUpdateViewSuperHero(viewSuperHero))
                    {
                        if (viewSuperHero.ErrID != 0)
                        {
                            DisplayAlert(viewSuperHero.ErrText);
                        }
                        else
                        {
                            MailMessage(viewSuperHero);
                            return RedirectToAction("Edit", "TelerikMvc2ViewSuperHero", new { id = viewSuperHero.SuperHeroId, area = "Admin" });
                        }
                    }
                    else
                    {
                        DisplayAlert(MsgText(viewSuperHero));
                    }

                }

                ButtonEditApprovedYesNo((int)id, viewSuperHeroViewModel.SuperHeroUserInfoStatusID);
                BindUserInfo((int)id);
                BindUserInfo2();

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return View(viewSuperHeroViewModel);
        }

        public ActionResult UserInfoStatusACRR(int? id)
        {

            if (!id.HasValue)
            {
                return RedirectToAction("BadRequest", "Error", new { area = "" });
            }

            IList<ListItem> approveCompeteRejectRevokeLists = new List<ListItem>();
            foreach (int us in Enum.GetValues(typeof(EnumUserInfoStatusACRR)))
            {
                ListItem item = new ListItem(Enum.GetName(typeof(EnumUserInfoStatusACRR), us), us.ToString());
                approveCompeteRejectRevokeLists.Add(item);
            }
            ViewData["approveCompeteRejectRevokeLists"] = approveCompeteRejectRevokeLists;

            UserInfoStatusACRRViewModel model = new UserInfoStatusACRRViewModel();
            model.UserInfoStatusACRRID = (int)id;
            return PartialView(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit_ApproveCompeteRejectRevoke(UserInfoStatusACRRViewModel model)
        {
            try
            {

                if (model == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }

                ViewSuperHero viewSuperHero = bl.GetViewSuperHeroById(model.UserInfoStatusACRRID);

                if (viewSuperHero == null)
                {
                    return RedirectToAction("NotFound", "Error", new { area = "" });
                }


                viewSuperHero.SuperHeroUserInfoStatusID = (int)model.UserInfoStatusACRREnum;

                if (bl.ApproveCompeteRejectRevokeViewSuperHero(viewSuperHero, model.NoteMessage))
                {
                    if (viewSuperHero.ErrID != 0)
                    {
                        DisplayAlert(viewSuperHero.ErrText);
                    }
                    else
                    {
                        MailMessage(viewSuperHero);
                        return RedirectToAction("Edit", "TelerikMvc2ViewSuperHero", new { id = model.UserInfoStatusACRRID, area = "Admin" });
                    }
                }
                else
                {
                    DisplayAlert(MsgText(viewSuperHero));
                }

            }
            catch (DataException exception)
            {
                //Log the error (uncomment dex variable name and add a line here to write a log.
                DisplayAlert("Unable to save changes. Try again, and if the problem persists see your system administrator.");
                Log4ExceptionConnDb.Ex(exception);
            }

            return null;
        }


        // POST: ViewSuperHero/Delete/5
        [HttpPost]
        public JsonResult Delete(int id)
        {
            string msg = string.Empty;

            try
            {
                if (id != 0)
                {
                    ViewSuperHero viewSuperHero = bl.GetViewSuperHeroById(id);
                    if (viewSuperHero != null)
                    {

                        if (bl.DeleteViewSuperHero(id, viewSuperHero))
                        {
                            if (viewSuperHero.ErrID != 0)
                            {
                                msg = viewSuperHero.ErrText;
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
                        msg = "ViewSuperHero is null.";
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

        public string MsgText(ViewSuperHero viewSuperHero)
        {
            string msg = string.Empty;

            if (viewSuperHero != null)
            {

                Dictionary<string, string>
                isVal = bl.ViewSuperHeroIsValid(viewSuperHero);


                foreach (var kvp in isVal)
                    msg += "*\t" + kvp.Value + "\n";

            }
            else
            {
                msg = "ViewSuperHero cannot be null.";
            }

            return msg;
        }

        public void MailMessage(ViewSuperHero viewSuperHero)
        {
            if (viewSuperHero != null)
            {
                MailMessageObject mail = new MailMessageObject();
                mail.MailMessage(viewSuperHero.SuperHeroId, viewSuperHero.SuperHeroUserInfoCompanyID, viewSuperHero.NoteMessage);
            }
            else
            {
                DisplayAlert("ViewSuperHero cannot be null.");
            }

        }
    }

}


using MvcSuperheroes.BL;
using MvcSuperheroes.Models;
using MvcSuperheroes.Models.Interface;
using MvcSuperheroes.Repository;
using MvcSuperheroes.Web.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace MvcSuperheroes.Web.Controllers
{
    public class HomeController : BaseController
    {
        private IViewSuperHeroBL bl;

        public HomeController()
        {
            bl = new ViewSuperHeroBL(new ViewSuperHeroXmlRepository());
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

    }
}

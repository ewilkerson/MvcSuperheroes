
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IViewSuperHeroRepository
    {

    #region IViewSuperHeroRepository

    IEnumerable<ViewSuperHero>GetViewSuperHeros(int userInfoID);

    IEnumerable<SuperHeroApprove> GetViewSuperHeroApprovesById(int superHeroId);

    IEnumerable<SuperHeroLog> GetViewSuperHeroLogsById(int superHeroId);

    IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID);

    ViewSuperHero GetViewSuperHeroById(int superHeroId);

    ViewSuperHero InsertViewSuperHero(ViewSuperHero viewSuperHero);

    ViewSuperHero UpdateViewSuperHero(ViewSuperHero viewSuperHero);

    ViewSuperHero SignedUnsignedUpdateViewSuperHero(ViewSuperHero viewSuperHero);

    ViewSuperHero ApproveCompeteRejectRevokeViewSuperHero(ViewSuperHero viewSuperHero, string noteMessage);

    ViewSuperHero DeleteViewSuperHero(int superHeroId,ViewSuperHero viewSuperHero);

    #endregion
    }
  

    }
  
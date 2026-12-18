
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IViewSuperHeroBL
    {

    #region IViewSuperHeroBL

    IEnumerable<ViewSuperHero>GetViewSuperHeros(int userInfoID);

    IEnumerable<SuperHeroApprove> GetViewSuperHeroApprovesById(int superHeroId);

    IEnumerable<SuperHeroLog> GetViewSuperHeroLogsById(int superHeroId);

    IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID);

    ViewSuperHero GetViewSuperHeroById(int superHeroId);

    bool InsertViewSuperHero(ViewSuperHero viewSuperHero);

    bool UpdateViewSuperHero(ViewSuperHero viewSuperHero);

    bool SignedUnsignedUpdateViewSuperHero(ViewSuperHero viewSuperHero);

    bool ApproveCompeteRejectRevokeViewSuperHero(ViewSuperHero viewSuperHero, string noteMessage);

    bool DeleteViewSuperHero(int superHeroId,ViewSuperHero viewSuperHero);

    Dictionary<string,string> ViewSuperHeroIsValid(ViewSuperHero viewSuperHero);

    #endregion
    }
  

    }
  
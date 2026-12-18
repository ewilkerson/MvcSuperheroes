
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface ISuperHeroApproveBL
    {

    #region ISuperHeroApproveBL

    IEnumerable<SuperHeroApprove>GetSuperHeroApproves();

    SuperHeroApprove GetSuperHeroApproveById(int superHeroApproveID);

    bool InsertSuperHeroApprove(SuperHeroApprove superHeroApprove);

    bool UpdateSuperHeroApprove(SuperHeroApprove superHeroApprove);

    bool DeleteSuperHeroApprove(int superHeroApproveID,SuperHeroApprove superHeroApprove);

    Dictionary<string,string> SuperHeroApproveIsValid(SuperHeroApprove superHeroApprove);

    #endregion
    }
  

    }
  

    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface ISuperHeroApproveRepository
    {

    #region ISuperHeroApproveRepository

    IEnumerable<SuperHeroApprove>GetSuperHeroApproves();

    SuperHeroApprove GetSuperHeroApproveById(int superHeroApproveID);

    SuperHeroApprove InsertSuperHeroApprove(SuperHeroApprove superHeroApprove);

    SuperHeroApprove UpdateSuperHeroApprove(SuperHeroApprove superHeroApprove);

    SuperHeroApprove DeleteSuperHeroApprove(int superHeroApproveID,SuperHeroApprove superHeroApprove);

    #endregion
    }
  

    }
  
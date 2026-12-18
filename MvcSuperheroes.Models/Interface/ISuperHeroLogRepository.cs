
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface ISuperHeroLogRepository
    {

    #region ISuperHeroLogRepository

    IEnumerable<SuperHeroLog>GetSuperHeroLogs();

    SuperHeroLog GetSuperHeroLogById(int superHeroLogID);

    SuperHeroLog InsertSuperHeroLog(SuperHeroLog superHeroLog);

    SuperHeroLog UpdateSuperHeroLog(SuperHeroLog superHeroLog);

    SuperHeroLog DeleteSuperHeroLog(int superHeroLogID,SuperHeroLog superHeroLog);

    #endregion
    }
  

    }
  
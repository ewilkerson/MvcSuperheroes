
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface ISuperHeroLogBL
    {

    #region ISuperHeroLogBL

    IEnumerable<SuperHeroLog>GetSuperHeroLogs();

    SuperHeroLog GetSuperHeroLogById(int superHeroLogID);

    bool InsertSuperHeroLog(SuperHeroLog superHeroLog);

    bool UpdateSuperHeroLog(SuperHeroLog superHeroLog);

    bool DeleteSuperHeroLog(int superHeroLogID,SuperHeroLog superHeroLog);

    Dictionary<string,string> SuperHeroLogIsValid(SuperHeroLog superHeroLog);

    #endregion
    }
  

    }
  
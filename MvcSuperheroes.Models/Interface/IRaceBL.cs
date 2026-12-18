
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IRaceBL
    {

    #region IRaceBL

    IEnumerable<Race>GetRaces();

    Race GetRaceById(int raceId);

    bool InsertRace(Race race);

    bool UpdateRace(Race race);

    bool DeleteRace(int raceId,Race race);

    Dictionary<string,string> RaceIsValid(Race race);

    #endregion
    }
  

    }
  
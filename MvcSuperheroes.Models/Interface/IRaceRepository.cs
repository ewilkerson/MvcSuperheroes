
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IRaceRepository
    {

    #region IRaceRepository

    IEnumerable<Race>GetRaces();

    Race GetRaceById(int raceId);

    Race InsertRace(Race race);

    Race UpdateRace(Race race);

    Race DeleteRace(int raceId,Race race);

    #endregion
    }
  

    }
  
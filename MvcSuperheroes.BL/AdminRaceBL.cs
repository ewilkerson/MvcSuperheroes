
    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminRaceBL:IRaceBL
    {

    #region AdminRaceBL

    private readonly IRaceRepository _context;

    public AdminRaceBL(IRaceRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Race>
    GetRaces()
    {
    return this._context.GetRaces();
    }

    public Race GetRaceById(int raceId)
    {
    return this._context.GetRaceById(raceId);
    }

    public bool InsertRace(Race race)
    {

    Dictionary<string, string> isVal = RaceIsValid(race);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertRace(race);
    }
    return val;
    }

    public bool UpdateRace(Race race)
    {
    Dictionary<string, string> isVal = RaceIsValid(race);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateRace(race);
    }
    return val;
    }

    public bool DeleteRace(int raceId, Race race)
    {

    bool val = raceId != 0;

    if(val)
    {
    this._context.DeleteRace(raceId, race);
    }
    return val;
    }

    public Dictionary<string,string>RaceIsValid(Race race)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (race != null){
    
    if (race.RaceId == 0)
    {
    isVal.Add("RaceId", "Race Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(race.RaceName))
    {
    isVal.Add("RaceName", "Race Name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("race", "race cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  

    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminSuperHeroLogBL:ISuperHeroLogBL
    {

    #region AdminSuperHeroLogBL

    private readonly ISuperHeroLogRepository _context;

    public AdminSuperHeroLogBL(ISuperHeroLogRepository context)
    {
    this._context = context;
    }

    public IEnumerable<SuperHeroLog>
    GetSuperHeroLogs()
    {
    return this._context.GetSuperHeroLogs();
    }

    public SuperHeroLog GetSuperHeroLogById(int superHeroLogID)
    {
    return this._context.GetSuperHeroLogById(superHeroLogID);
    }

    public bool InsertSuperHeroLog(SuperHeroLog superHeroLog)
    {

    Dictionary<string, string> isVal = SuperHeroLogIsValid(superHeroLog);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertSuperHeroLog(superHeroLog);
    }
    return val;
    }

    public bool UpdateSuperHeroLog(SuperHeroLog superHeroLog)
    {
    Dictionary<string, string> isVal = SuperHeroLogIsValid(superHeroLog);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateSuperHeroLog(superHeroLog);
    }
    return val;
    }

    public bool DeleteSuperHeroLog(int superHeroLogID, SuperHeroLog superHeroLog)
    {

    bool val = superHeroLogID != 0;

    if(val)
    {
    this._context.DeleteSuperHeroLog(superHeroLogID, superHeroLog);
    }
    return val;
    }

    public Dictionary<string,string>SuperHeroLogIsValid(SuperHeroLog superHeroLog)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (superHeroLog != null){
    
    if (superHeroLog.SuperHeroLogID == 0)
    {
    isVal.Add("SuperHeroLogID", "Super Hero Log ID cannot be zero.");
    }
  

    if (superHeroLog.SuperHeroId == 0)
    {
    isVal.Add("SuperHeroId", "Super Hero Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(superHeroLog.LogMessage))
    {
    isVal.Add("LogMessage", "Log Message cannot be null or empty or only have white space.");
    }
  

    } else
    {
    isVal.Add("superHeroLog", "superHeroLog cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  
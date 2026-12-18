
    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminSuperHeroApproveBL:ISuperHeroApproveBL
    {

    #region AdminSuperHeroApproveBL

    private readonly ISuperHeroApproveRepository _context;

    public AdminSuperHeroApproveBL(ISuperHeroApproveRepository context)
    {
    this._context = context;
    }

    public IEnumerable<SuperHeroApprove>
    GetSuperHeroApproves()
    {
    return this._context.GetSuperHeroApproves();
    }

    public SuperHeroApprove GetSuperHeroApproveById(int superHeroApproveID)
    {
    return this._context.GetSuperHeroApproveById(superHeroApproveID);
    }

    public bool InsertSuperHeroApprove(SuperHeroApprove superHeroApprove)
    {

    Dictionary<string, string> isVal = SuperHeroApproveIsValid(superHeroApprove);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertSuperHeroApprove(superHeroApprove);
    }
    return val;
    }

    public bool UpdateSuperHeroApprove(SuperHeroApprove superHeroApprove)
    {
    Dictionary<string, string> isVal = SuperHeroApproveIsValid(superHeroApprove);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateSuperHeroApprove(superHeroApprove);
    }
    return val;
    }

    public bool DeleteSuperHeroApprove(int superHeroApproveID, SuperHeroApprove superHeroApprove)
    {

    bool val = superHeroApproveID != 0;

    if(val)
    {
    this._context.DeleteSuperHeroApprove(superHeroApproveID, superHeroApprove);
    }
    return val;
    }

    public Dictionary<string,string>SuperHeroApproveIsValid(SuperHeroApprove superHeroApprove)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (superHeroApprove != null){
    
    if (superHeroApprove.SuperHeroApproveID == 0)
    {
    isVal.Add("SuperHeroApproveID", "Super Hero Approve ID cannot be zero.");
    }
  

    if (superHeroApprove.SuperHeroId == 0)
    {
    isVal.Add("SuperHeroId", "Super Hero Id cannot be zero.");
    }
  

    if (superHeroApprove.UserInfoID == 0)
    {
    isVal.Add("UserInfoID", "User Info ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(superHeroApprove.UserInfoJobTitle))
    {
    isVal.Add("UserInfoJobTitle", "User Info Job Title cannot be null or empty or only have white space.");
    }
  

    } else
    {
    isVal.Add("superHeroApprove", "superHeroApprove cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  
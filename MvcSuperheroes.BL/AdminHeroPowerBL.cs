
    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminHeroPowerBL:IHeroPowerBL
    {

    #region AdminHeroPowerBL

    private readonly IHeroPowerRepository _context;

    public AdminHeroPowerBL(IHeroPowerRepository context)
    {
    this._context = context;
    }

    public IEnumerable<HeroPower>
    GetHeroPowers()
    {
    return this._context.GetHeroPowers();
    }

    public HeroPower GetHeroPowerById(int heroPowerId)
    {
    return this._context.GetHeroPowerById(heroPowerId);
    }

    public bool InsertHeroPower(HeroPower heroPower)
    {

    Dictionary<string, string> isVal = HeroPowerIsValid(heroPower);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertHeroPower(heroPower);
    }
    return val;
    }

    public bool UpdateHeroPower(HeroPower heroPower)
    {
    Dictionary<string, string> isVal = HeroPowerIsValid(heroPower);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateHeroPower(heroPower);
    }
    return val;
    }

    public bool DeleteHeroPower(int heroPowerId, HeroPower heroPower)
    {

    bool val = heroPowerId != 0;

    if(val)
    {
    this._context.DeleteHeroPower(heroPowerId, heroPower);
    }
    return val;
    }

    public Dictionary<string,string>HeroPowerIsValid(HeroPower heroPower)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (heroPower != null){
    
    if (heroPower.HeroPowerId == 0)
    {
    isVal.Add("HeroPowerId", "Hero Power Id cannot be zero.");
    }
  

    if (heroPower.Hero_id == 0)
    {
    isVal.Add("Hero_id", "Hero id cannot be zero.");
    }
  

    if (heroPower.Power_id == 0)
    {
    isVal.Add("Power_id", "Power id cannot be zero.");
    }
  


    } else
    {
    isVal.Add("heroPower", "heroPower cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  
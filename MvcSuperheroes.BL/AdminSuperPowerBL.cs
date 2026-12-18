
    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminSuperPowerBL:ISuperPowerBL
    {

    #region AdminSuperPowerBL

    private readonly ISuperPowerRepository _context;

    public AdminSuperPowerBL(ISuperPowerRepository context)
    {
    this._context = context;
    }

    public IEnumerable<SuperPower>
    GetSuperPowers()
    {
    return this._context.GetSuperPowers();
    }

    public SuperPower GetSuperPowerById(int superPowerId)
    {
    return this._context.GetSuperPowerById(superPowerId);
    }

    public bool InsertSuperPower(SuperPower superPower)
    {

    Dictionary<string, string> isVal = SuperPowerIsValid(superPower);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertSuperPower(superPower);
    }
    return val;
    }

    public bool UpdateSuperPower(SuperPower superPower)
    {
    Dictionary<string, string> isVal = SuperPowerIsValid(superPower);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateSuperPower(superPower);
    }
    return val;
    }

    public bool DeleteSuperPower(int superPowerId, SuperPower superPower)
    {

    bool val = superPowerId != 0;

    if(val)
    {
    this._context.DeleteSuperPower(superPowerId, superPower);
    }
    return val;
    }

    public Dictionary<string,string>SuperPowerIsValid(SuperPower superPower)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (superPower != null){
    
    if (superPower.SuperPowerId == 0)
    {
    isVal.Add("SuperPowerId", "Super Power Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(superPower.Power_name))
    {
    isVal.Add("Power_name", "Power name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("superPower", "superPower cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  
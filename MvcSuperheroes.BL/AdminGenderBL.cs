
    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminGenderBL:IGenderBL
    {

    #region AdminGenderBL

    private readonly IGenderRepository _context;

    public AdminGenderBL(IGenderRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Gender>
    GetGenders()
    {
    return this._context.GetGenders();
    }

    public Gender GetGenderById(int genderId)
    {
    return this._context.GetGenderById(genderId);
    }

    public bool InsertGender(Gender gender)
    {

    Dictionary<string, string> isVal = GenderIsValid(gender);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertGender(gender);
    }
    return val;
    }

    public bool UpdateGender(Gender gender)
    {
    Dictionary<string, string> isVal = GenderIsValid(gender);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateGender(gender);
    }
    return val;
    }

    public bool DeleteGender(int genderId, Gender gender)
    {

    bool val = genderId != 0;

    if(val)
    {
    this._context.DeleteGender(genderId, gender);
    }
    return val;
    }

    public Dictionary<string,string>GenderIsValid(Gender gender)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (gender != null){
    
    if (gender.GenderId == 0)
    {
    isVal.Add("GenderId", "Gender Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(gender.GenderName))
    {
    isVal.Add("GenderName", "Gender Name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("gender", "gender cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  
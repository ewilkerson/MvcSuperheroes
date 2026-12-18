
    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminSuperHeroBL:ISuperHeroBL
    {

    #region AdminSuperHeroBL

    private readonly ISuperHeroRepository _context;

    public AdminSuperHeroBL(ISuperHeroRepository context)
    {
    this._context = context;
    }

    public IEnumerable<SuperHero>
    GetSuperHeros()
    {
    return this._context.GetSuperHeros();
    }

    public SuperHero GetSuperHeroById(int superHeroId)
    {
    return this._context.GetSuperHeroById(superHeroId);
    }

    public bool InsertSuperHero(SuperHero superHero)
    {

    Dictionary<string, string> isVal = SuperHeroIsValid(superHero);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertSuperHero(superHero);
    }
    return val;
    }

    public bool UpdateSuperHero(SuperHero superHero)
    {
    Dictionary<string, string> isVal = SuperHeroIsValid(superHero);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateSuperHero(superHero);
    }
    return val;
    }

    public bool DeleteSuperHero(int superHeroId, SuperHero superHero)
    {

    bool val = superHeroId != 0;

    if(val)
    {
    this._context.DeleteSuperHero(superHeroId, superHero);
    }
    return val;
    }

    public Dictionary<string,string>SuperHeroIsValid(SuperHero superHero)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (superHero != null){
    
    if (superHero.SuperHeroId == 0)
    {
    isVal.Add("SuperHeroId", "Super Hero Id cannot be zero.");
    }
  

    if (superHero.SuperHeroUserInfoStatusID == 0)
    {
    isVal.Add("SuperHeroUserInfoStatusID", "Super Hero User Info Status ID cannot be zero.");
    }
  

    if (superHero.SuperHeroUserInfoCompanyID == 0)
    {
    isVal.Add("SuperHeroUserInfoCompanyID", "Super Hero User Info Company ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(superHero.SuperHero_name))
    {
    isVal.Add("SuperHero_name", "Super Hero name cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(superHero.Full_name))
    {
    isVal.Add("Full_name", "Full name cannot be null or empty or only have white space.");
    }
  

    if (superHero.Gender_id == 0)
    {
    isVal.Add("Gender_id", "Gender id cannot be zero.");
    }
  

    if (superHero.Eye_colour_id == 0)
    {
    isVal.Add("Eye_colour_id", "Eye colour id cannot be zero.");
    }
  

    if (superHero.Hair_colour_id == 0)
    {
    isVal.Add("Hair_colour_id", "Hair colour id cannot be zero.");
    }
  

    if (superHero.Skin_colour_id == 0)
    {
    isVal.Add("Skin_colour_id", "Skin colour id cannot be zero.");
    }
  

    if (superHero.Race_id == 0)
    {
    isVal.Add("Race_id", "Race id cannot be zero.");
    }
  

    if (superHero.Publisher_id == 0)
    {
    isVal.Add("Publisher_id", "Publisher id cannot be zero.");
    }
  

    if (superHero.Alignment_id == 0)
    {
    isVal.Add("Alignment_id", "Alignment id cannot be zero.");
    }
  

    if (superHero.Height_cm == 0)
    {
    isVal.Add("Height_cm", "Height cm cannot be zero.");
    }
  

    if (superHero.Weight_kg == 0)
    {
    isVal.Add("Weight_kg", "Weight kg cannot be zero.");
    }
  


    } else
    {
    isVal.Add("superHero", "superHero cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  
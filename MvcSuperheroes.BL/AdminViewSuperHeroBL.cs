
    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminViewSuperHeroBL:IViewSuperHeroBL
    {

    #region AdminViewSuperHeroBL

    private readonly IViewSuperHeroRepository _context;

    public AdminViewSuperHeroBL(IViewSuperHeroRepository context)
    {
    this._context = context;
    }

    public IEnumerable<ViewSuperHero>
    GetViewSuperHeros(int userInfoID)
    {
    return this._context.GetViewSuperHeros(userInfoID);
    }

    public IEnumerable<SuperHeroApprove> GetViewSuperHeroApprovesById(int superHeroId)
    {
    return this._context.GetViewSuperHeroApprovesById(superHeroId);
    }

    public  IEnumerable<SuperHeroLog> GetViewSuperHeroLogsById(int superHeroId)
    {
    return this._context.GetViewSuperHeroLogsById(superHeroId);
    }

    public IEnumerable<UserInfoUserInfoCompanyXref> GetLoadUserInfoUserInfoCompanyXrefsById(int userInfoID)
    {
    return this._context.GetLoadUserInfoUserInfoCompanyXrefsById(userInfoID);
    }

    public ViewSuperHero GetViewSuperHeroById(int superHeroId)
    {
    return this._context.GetViewSuperHeroById(superHeroId);
    }

    public bool InsertViewSuperHero(ViewSuperHero viewSuperHero)
    {

    bool val = true;
    if(val)
    {
    this._context.InsertViewSuperHero(viewSuperHero);
    }
    return val;
    }

    public bool UpdateViewSuperHero(ViewSuperHero viewSuperHero)
    {

    bool val = true;
    if(val)
    {
    this._context.UpdateViewSuperHero(viewSuperHero);
    }
    return val;
    }

    public  bool SignedUnsignedUpdateViewSuperHero(ViewSuperHero viewSuperHero)
    {
    Dictionary<string, string> isVal = ViewSuperHeroIsValid(viewSuperHero);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.SignedUnsignedUpdateViewSuperHero(viewSuperHero);
    }
    return val;
    }

    public  bool ApproveCompeteRejectRevokeViewSuperHero(ViewSuperHero viewSuperHero, string noteMessage)
    {
    Dictionary<string, string> isVal = ViewSuperHeroIsValid(viewSuperHero);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.ApproveCompeteRejectRevokeViewSuperHero(viewSuperHero, noteMessage);
    }
    return val;
    }


    public bool DeleteViewSuperHero(int superHeroId, ViewSuperHero viewSuperHero)
    {
    bool val = superHeroId != 0;

    if(val)
    {
    this._context.DeleteViewSuperHero(superHeroId, viewSuperHero);
    }
    return val;
    }

    public Dictionary<string,string>ViewSuperHeroIsValid(ViewSuperHero viewSuperHero)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (viewSuperHero != null){
    
    if (viewSuperHero.SuperHeroId == 0)
    {
    isVal.Add("SuperHeroId", "Super Hero Id cannot be zero.");
    }
  

    if (viewSuperHero.SuperHeroUserInfoStatusID == 0)
    {
    isVal.Add("SuperHeroUserInfoStatusID", "Super Hero User Info Status ID cannot be zero.");
    }
  

    if (viewSuperHero.SuperHeroUserInfoCompanyID == 0)
    {
    isVal.Add("SuperHeroUserInfoCompanyID", "Super Hero User Info Company ID cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(viewSuperHero.SuperHero_name))
    {
    isVal.Add("SuperHero_name", "Super Hero name cannot be null or empty or only have white space.");
    }
  

    if (string.IsNullOrWhiteSpace(viewSuperHero.Full_name))
    {
    isVal.Add("Full_name", "Full name cannot be null or empty or only have white space.");
    }
  

    if (viewSuperHero.Gender_id == 0)
    {
    isVal.Add("Gender_id", "Gender id cannot be zero.");
    }
  

    if (viewSuperHero.Eye_colour_id == 0)
    {
    isVal.Add("Eye_colour_id", "Eye colour id cannot be zero.");
    }
  

    if (viewSuperHero.Hair_colour_id == 0)
    {
    isVal.Add("Hair_colour_id", "Hair colour id cannot be zero.");
    }
  

    if (viewSuperHero.Skin_colour_id == 0)
    {
    isVal.Add("Skin_colour_id", "Skin colour id cannot be zero.");
    }
  

    if (viewSuperHero.Race_id == 0)
    {
    isVal.Add("Race_id", "Race id cannot be zero.");
    }
  

    if (viewSuperHero.Publisher_id == 0)
    {
    isVal.Add("Publisher_id", "Publisher id cannot be zero.");
    }
  

    if (viewSuperHero.Alignment_id == 0)
    {
    isVal.Add("Alignment_id", "Alignment id cannot be zero.");
    }
  

    if (viewSuperHero.Height_cm == 0)
    {
    isVal.Add("Height_cm", "Height cm cannot be zero.");
    }
  

    if (viewSuperHero.Weight_kg == 0)
    {
    isVal.Add("Weight_kg", "Weight kg cannot be zero.");
    }
  


    } else
    {
    isVal.Add("viewSuperHero", "viewSuperHero cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  

    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminHeroAttributeBL:IHeroAttributeBL
    {

    #region AdminHeroAttributeBL

    private readonly IHeroAttributeRepository _context;

    public AdminHeroAttributeBL(IHeroAttributeRepository context)
    {
    this._context = context;
    }

    public IEnumerable<HeroAttribute>
    GetHeroAttributes()
    {
    return this._context.GetHeroAttributes();
    }

    public HeroAttribute GetHeroAttributeById(int heroAttributeId)
    {
    return this._context.GetHeroAttributeById(heroAttributeId);
    }

    public bool InsertHeroAttribute(HeroAttribute heroAttribute)
    {

    Dictionary<string, string> isVal = HeroAttributeIsValid(heroAttribute);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertHeroAttribute(heroAttribute);
    }
    return val;
    }

    public bool UpdateHeroAttribute(HeroAttribute heroAttribute)
    {
    Dictionary<string, string> isVal = HeroAttributeIsValid(heroAttribute);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateHeroAttribute(heroAttribute);
    }
    return val;
    }

    public bool DeleteHeroAttribute(int heroAttributeId, HeroAttribute heroAttribute)
    {

    bool val = heroAttributeId != 0;

    if(val)
    {
    this._context.DeleteHeroAttribute(heroAttributeId, heroAttribute);
    }
    return val;
    }

    public Dictionary<string,string>HeroAttributeIsValid(HeroAttribute heroAttribute)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (heroAttribute != null){
    
    if (heroAttribute.HeroAttributeId == 0)
    {
    isVal.Add("HeroAttributeId", "Hero Attribute Id cannot be zero.");
    }
  

    if (heroAttribute.Hero_id == 0)
    {
    isVal.Add("Hero_id", "Hero id cannot be zero.");
    }
  

    if (heroAttribute.Attribute_id == 0)
    {
    isVal.Add("Attribute_id", "Attribute id cannot be zero.");
    }
  

    if (heroAttribute.Attribute_value == 0)
    {
    isVal.Add("Attribute_value", "Attribute value cannot be zero.");
    }
  


    } else
    {
    isVal.Add("heroAttribute", "heroAttribute cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  
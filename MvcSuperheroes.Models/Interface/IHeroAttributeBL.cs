
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IHeroAttributeBL
    {

    #region IHeroAttributeBL

    IEnumerable<HeroAttribute>GetHeroAttributes();

    HeroAttribute GetHeroAttributeById(int heroAttributeId);

    bool InsertHeroAttribute(HeroAttribute heroAttribute);

    bool UpdateHeroAttribute(HeroAttribute heroAttribute);

    bool DeleteHeroAttribute(int heroAttributeId,HeroAttribute heroAttribute);

    Dictionary<string,string> HeroAttributeIsValid(HeroAttribute heroAttribute);

    #endregion
    }
  

    }
  
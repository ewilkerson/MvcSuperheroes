
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IHeroAttributeRepository
    {

    #region IHeroAttributeRepository

    IEnumerable<HeroAttribute>GetHeroAttributes();

    HeroAttribute GetHeroAttributeById(int heroAttributeId);

    HeroAttribute InsertHeroAttribute(HeroAttribute heroAttribute);

    HeroAttribute UpdateHeroAttribute(HeroAttribute heroAttribute);

    HeroAttribute DeleteHeroAttribute(int heroAttributeId,HeroAttribute heroAttribute);

    #endregion
    }
  

    }
  
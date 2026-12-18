
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IHeroPowerRepository
    {

    #region IHeroPowerRepository

    IEnumerable<HeroPower>GetHeroPowers();

    HeroPower GetHeroPowerById(int heroPowerId);

    HeroPower InsertHeroPower(HeroPower heroPower);

    HeroPower UpdateHeroPower(HeroPower heroPower);

    HeroPower DeleteHeroPower(int heroPowerId,HeroPower heroPower);

    #endregion
    }
  

    }
  

    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IHeroPowerBL
    {

    #region IHeroPowerBL

    IEnumerable<HeroPower>GetHeroPowers();

    HeroPower GetHeroPowerById(int heroPowerId);

    bool InsertHeroPower(HeroPower heroPower);

    bool UpdateHeroPower(HeroPower heroPower);

    bool DeleteHeroPower(int heroPowerId,HeroPower heroPower);

    Dictionary<string,string> HeroPowerIsValid(HeroPower heroPower);

    #endregion
    }
  

    }
  
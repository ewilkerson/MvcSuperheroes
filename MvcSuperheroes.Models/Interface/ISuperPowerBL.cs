
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface ISuperPowerBL
    {

    #region ISuperPowerBL

    IEnumerable<SuperPower>GetSuperPowers();

    SuperPower GetSuperPowerById(int superPowerId);

    bool InsertSuperPower(SuperPower superPower);

    bool UpdateSuperPower(SuperPower superPower);

    bool DeleteSuperPower(int superPowerId,SuperPower superPower);

    Dictionary<string,string> SuperPowerIsValid(SuperPower superPower);

    #endregion
    }
  

    }
  
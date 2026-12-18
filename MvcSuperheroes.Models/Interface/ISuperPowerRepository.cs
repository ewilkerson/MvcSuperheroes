
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface ISuperPowerRepository
    {

    #region ISuperPowerRepository

    IEnumerable<SuperPower>GetSuperPowers();

    SuperPower GetSuperPowerById(int superPowerId);

    SuperPower InsertSuperPower(SuperPower superPower);

    SuperPower UpdateSuperPower(SuperPower superPower);

    SuperPower DeleteSuperPower(int superPowerId,SuperPower superPower);

    #endregion
    }
  

    }
  
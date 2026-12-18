
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface ISuperHeroBL
    {

    #region ISuperHeroBL

    IEnumerable<SuperHero>GetSuperHeros();

    SuperHero GetSuperHeroById(int superHeroId);

    bool InsertSuperHero(SuperHero superHero);

    bool UpdateSuperHero(SuperHero superHero);

    bool DeleteSuperHero(int superHeroId,SuperHero superHero);

    Dictionary<string,string> SuperHeroIsValid(SuperHero superHero);

    #endregion
    }
  

    }
  
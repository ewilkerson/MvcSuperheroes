
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface ISuperHeroRepository
    {

    #region ISuperHeroRepository

    IEnumerable<SuperHero>GetSuperHeros();

    SuperHero GetSuperHeroById(int superHeroId);

    SuperHero InsertSuperHero(SuperHero superHero);

    SuperHero UpdateSuperHero(SuperHero superHero);

    SuperHero DeleteSuperHero(int superHeroId,SuperHero superHero);

    #endregion
    }
  

    }
  
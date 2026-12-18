
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IViewSuperHeroXmlRepository
    {

    SuperHeroApprove InsertViewSuperHeroApprove(int superHeroId);
    SuperHeroApprove DeleteViewSuperHeroApprove(int superHeroId);
    SuperHeroLog InsertViewSuperHeroLogXml(int superHeroId, string noteMessage);

    }
  

    }
  
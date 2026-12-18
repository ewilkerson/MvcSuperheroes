
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IColourRepository
    {

    #region IColourRepository

    IEnumerable<Colour>GetColours();

    Colour GetColourById(int colourId);

    Colour InsertColour(Colour colour);

    Colour UpdateColour(Colour colour);

    Colour DeleteColour(int colourId,Colour colour);

    #endregion
    }
  

    }
  
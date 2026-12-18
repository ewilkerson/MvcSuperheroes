
    using System;
    using System.Collections.Generic;

    namespace MvcSuperheroes.Models.Interface
    {

    
    public interface IColourBL
    {

    #region IColourBL

    IEnumerable<Colour>GetColours();

    Colour GetColourById(int colourId);

    bool InsertColour(Colour colour);

    bool UpdateColour(Colour colour);

    bool DeleteColour(int colourId,Colour colour);

    Dictionary<string,string> ColourIsValid(Colour colour);

    #endregion
    }
  

    }
  
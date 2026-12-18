
    using System;
    using System.Collections.Generic;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.BL
    {

    
    public partial class AdminColourBL:IColourBL
    {

    #region AdminColourBL

    private readonly IColourRepository _context;

    public AdminColourBL(IColourRepository context)
    {
    this._context = context;
    }

    public IEnumerable<Colour>
    GetColours()
    {
    return this._context.GetColours();
    }

    public Colour GetColourById(int colourId)
    {
    return this._context.GetColourById(colourId);
    }

    public bool InsertColour(Colour colour)
    {

    Dictionary<string, string> isVal = ColourIsValid(colour);
    bool val = isVal.Count == 0;
    if(val)
    {
    this._context.InsertColour(colour);
    }
    return val;
    }

    public bool UpdateColour(Colour colour)
    {
    Dictionary<string, string> isVal = ColourIsValid(colour);
    bool val = isVal.Count == 0;

    if(val)
    {
    this._context.UpdateColour(colour);
    }
    return val;
    }

    public bool DeleteColour(int colourId, Colour colour)
    {

    bool val = colourId != 0;

    if(val)
    {
    this._context.DeleteColour(colourId, colour);
    }
    return val;
    }

    public Dictionary<string,string>ColourIsValid(Colour colour)
    {
    Dictionary<string,string> isVal = new Dictionary<string, string>();

    
    if (colour != null){
    
    if (colour.ColourId == 0)
    {
    isVal.Add("ColourId", "Colour Id cannot be zero.");
    }
  

    if (string.IsNullOrWhiteSpace(colour.ColourName))
    {
    isVal.Add("ColourName", "Colour Name cannot be null or empty or only have white space.");
    }
  


    } else
    {
    isVal.Add("colour", "colour cannot be null.");
    }
  

    return isVal;
    }

    #endregion

    }
  

    }
  
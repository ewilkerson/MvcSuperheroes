
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    public partial class SuperHeroLog : BaseObject
    {
    #region Properties
    private int _superHeroLogID;
/// <summary>
///SuperHeroLogID
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Super Hero Log ID")]

public int SuperHeroLogID {
get {return _superHeroLogID;}
set{ _superHeroLogID = value;}
}

private int _superHeroId;
/// <summary>
///SuperHeroId
/// </summary>
[Required(ErrorMessage = "This Super Hero Id is required.")]
[DisplayName("Super Hero Id")]
[Range(1, int.MaxValue, ErrorMessage="Super Hero Id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int SuperHeroId {
get {return _superHeroId;}
set{ _superHeroId = value;}
}

private string _logMessage;
/// <summary>
///LogMessage
/// </summary>
[Required(ErrorMessage = "This Log Message is required.")]
[DisplayName("Log Message")]
[DataType(DataType.MultilineText)]
[StringLength(2000, MinimumLength = 1, ErrorMessage="Log Message cannot be null or empty or only have white space or 2000 characters maximum.")]
public string LogMessage {
get {return _logMessage;}
set{ _logMessage = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public SuperHeroLog():base()
    {
    _superHeroLogID = 0;
_superHeroId = 0;
_logMessage = string.Empty;

    }
    #endregion

    }
    }
  
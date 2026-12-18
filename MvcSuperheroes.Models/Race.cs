
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    public partial class Race : BaseObject
    {
    #region Properties
    private int _raceId;
/// <summary>
///RaceId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Race Id")]

public int RaceId {
get {return _raceId;}
set{ _raceId = value;}
}

private string _raceName;
/// <summary>
///RaceName
/// </summary>
[Required(ErrorMessage = "This Race Name is required.")]
[DisplayName("Race Name")]
[DataType(DataType.MultilineText)]
[StringLength(100, MinimumLength = 1, ErrorMessage="Race Name cannot be null or empty or only have white space or 100 characters maximum.")]
public string RaceName {
get {return _raceName;}
set{ _raceName = value;}
}

private bool _raceActiveYesNo;
/// <summary>
///RaceActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Race Active Yes No is required.")]
[DisplayName("Race Active Yes No")]

public bool RaceActiveYesNo {
get {return _raceActiveYesNo;}
set{ _raceActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public Race():base()
    {
    _raceId = 0;
_raceName = string.Empty;
_raceActiveYesNo = false;

    }
    #endregion

    }
    }
  

    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    public partial class HeroPower : BaseObject
    {
    #region Properties
    private int _heroPowerId;
/// <summary>
///HeroPowerId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Hero Power Id")]

public int HeroPowerId {
get {return _heroPowerId;}
set{ _heroPowerId = value;}
}

private int _hero_id;
/// <summary>
///Hero_id
/// </summary>
[Required(ErrorMessage = "This Hero id is required.")]
[DisplayName("Hero id")]
[Range(1, int.MaxValue, ErrorMessage="Hero id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Hero_id {
get {return _hero_id;}
set{ _hero_id = value;}
}

private int _power_id;
/// <summary>
///Power_id
/// </summary>
[Required(ErrorMessage = "This Power id is required.")]
[DisplayName("Power id")]
[Range(1, int.MaxValue, ErrorMessage="Power id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Power_id {
get {return _power_id;}
set{ _power_id = value;}
}

private bool _heroPowerActiveYesNo;
/// <summary>
///HeroPowerActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Hero Power Active Yes No is required.")]
[DisplayName("Hero Power Active Yes No")]

public bool HeroPowerActiveYesNo {
get {return _heroPowerActiveYesNo;}
set{ _heroPowerActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public HeroPower():base()
    {
    _heroPowerId = 0;
_hero_id = 0;
_power_id = 0;
_heroPowerActiveYesNo = false;

    }
    #endregion

    }
    }
  
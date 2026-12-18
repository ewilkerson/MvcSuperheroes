
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    public partial class HeroAttribute : BaseObject
    {
    #region Properties
    private int _heroAttributeId;
/// <summary>
///HeroAttributeId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Hero Attribute Id")]

public int HeroAttributeId {
get {return _heroAttributeId;}
set{ _heroAttributeId = value;}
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

private int _attribute_id;
/// <summary>
///Attribute_id
/// </summary>
[Required(ErrorMessage = "This Attribute id is required.")]
[DisplayName("Attribute id")]
[Range(1, int.MaxValue, ErrorMessage="Attribute id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Attribute_id {
get {return _attribute_id;}
set{ _attribute_id = value;}
}

private int _attribute_value;
/// <summary>
///Attribute_value
/// </summary>
[Required(ErrorMessage = "This Attribute value is required.")]
[DisplayName("Attribute value")]
[Range(1, int.MaxValue, ErrorMessage="Attribute value cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Attribute_value {
get {return _attribute_value;}
set{ _attribute_value = value;}
}

private bool _heroAttributeActiveYesNo;
/// <summary>
///HeroAttributeActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Hero Attribute Active Yes No is required.")]
[DisplayName("Hero Attribute Active Yes No")]

public bool HeroAttributeActiveYesNo {
get {return _heroAttributeActiveYesNo;}
set{ _heroAttributeActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public HeroAttribute():base()
    {
    _heroAttributeId = 0;
_hero_id = 0;
_attribute_id = 0;
_attribute_value = 0;
_heroAttributeActiveYesNo = false;

    }
    #endregion

    }
    }
  

    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    public partial class SuperHero : BaseObject
    {
    #region Properties
    private int _superHeroId;
/// <summary>
///SuperHeroId
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Super Hero Id")]

public int SuperHeroId {
get {return _superHeroId;}
set{ _superHeroId = value;}
}

private int _superHeroUserInfoStatusID;
/// <summary>
///SuperHeroUserInfoStatusID
/// </summary>
[Required(ErrorMessage = "This Super Hero User Info Status ID is required.")]
[DisplayName("Super Hero User Info Status ID")]
[Range(1, int.MaxValue, ErrorMessage="Super Hero User Info Status ID cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int SuperHeroUserInfoStatusID {
get {return _superHeroUserInfoStatusID;}
set{ _superHeroUserInfoStatusID = value;}
}

private int _superHeroUserInfoCompanyID;
/// <summary>
///SuperHeroUserInfoCompanyID
/// </summary>
[Required(ErrorMessage = "This Super Hero User Info Company ID is required.")]
[DisplayName("Super Hero User Info Company ID")]
[Range(1, int.MaxValue, ErrorMessage="Super Hero User Info Company ID cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int SuperHeroUserInfoCompanyID {
get {return _superHeroUserInfoCompanyID;}
set{ _superHeroUserInfoCompanyID = value;}
}

private string _superHero_name;
/// <summary>
///SuperHero_name
/// </summary>
[Required(ErrorMessage = "This Super Hero name is required.")]
[DisplayName("Super Hero name")]
[DataType(DataType.MultilineText)]
[StringLength(200, MinimumLength = 1, ErrorMessage="Super Hero name cannot be null or empty or only have white space or 200 characters maximum.")]
public string SuperHero_name {
get {return _superHero_name;}
set{ _superHero_name = value;}
}

private string _full_name;
/// <summary>
///Full_name
/// </summary>
[Required(ErrorMessage = "This Full name is required.")]
[DisplayName("Full name")]
[DataType(DataType.MultilineText)]
[StringLength(200, MinimumLength = 1, ErrorMessage="Full name cannot be null or empty or only have white space or 200 characters maximum.")]
public string Full_name {
get {return _full_name;}
set{ _full_name = value;}
}

private int _gender_id;
/// <summary>
///Gender_id
/// </summary>
[Required(ErrorMessage = "This Gender id is required.")]
[DisplayName("Gender id")]
[Range(1, int.MaxValue, ErrorMessage="Gender id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Gender_id {
get {return _gender_id;}
set{ _gender_id = value;}
}

private int _eye_colour_id;
/// <summary>
///Eye_colour_id
/// </summary>
[Required(ErrorMessage = "This Eye colour id is required.")]
[DisplayName("Eye colour id")]
[Range(1, int.MaxValue, ErrorMessage="Eye colour id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Eye_colour_id {
get {return _eye_colour_id;}
set{ _eye_colour_id = value;}
}

private int _hair_colour_id;
/// <summary>
///Hair_colour_id
/// </summary>
[Required(ErrorMessage = "This Hair colour id is required.")]
[DisplayName("Hair colour id")]
[Range(1, int.MaxValue, ErrorMessage="Hair colour id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Hair_colour_id {
get {return _hair_colour_id;}
set{ _hair_colour_id = value;}
}

private int _skin_colour_id;
/// <summary>
///Skin_colour_id
/// </summary>
[Required(ErrorMessage = "This Skin colour id is required.")]
[DisplayName("Skin colour id")]
[Range(1, int.MaxValue, ErrorMessage="Skin colour id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Skin_colour_id {
get {return _skin_colour_id;}
set{ _skin_colour_id = value;}
}

private int _race_id;
/// <summary>
///Race_id
/// </summary>
[Required(ErrorMessage = "This Race id is required.")]
[DisplayName("Race id")]
[Range(1, int.MaxValue, ErrorMessage="Race id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Race_id {
get {return _race_id;}
set{ _race_id = value;}
}

private int _publisher_id;
/// <summary>
///Publisher_id
/// </summary>
[Required(ErrorMessage = "This Publisher id is required.")]
[DisplayName("Publisher id")]
[Range(1, int.MaxValue, ErrorMessage="Publisher id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Publisher_id {
get {return _publisher_id;}
set{ _publisher_id = value;}
}

private int _alignment_id;
/// <summary>
///Alignment_id
/// </summary>
[Required(ErrorMessage = "This Alignment id is required.")]
[DisplayName("Alignment id")]
[Range(1, int.MaxValue, ErrorMessage="Alignment id cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Alignment_id {
get {return _alignment_id;}
set{ _alignment_id = value;}
}

private int _height_cm;
/// <summary>
///Height_cm
/// </summary>
[Required(ErrorMessage = "This Height cm is required.")]
[DisplayName("Height cm")]
[Range(1, int.MaxValue, ErrorMessage="Height cm cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Height_cm {
get {return _height_cm;}
set{ _height_cm = value;}
}

private int _weight_kg;
/// <summary>
///Weight_kg
/// </summary>
[Required(ErrorMessage = "This Weight kg is required.")]
[DisplayName("Weight kg")]
[Range(1, int.MaxValue, ErrorMessage="Weight kg cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int Weight_kg {
get {return _weight_kg;}
set{ _weight_kg = value;}
}

private bool _superHeroActiveYesNo;
/// <summary>
///SuperHeroActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Super Hero Active Yes No is required.")]
[DisplayName("Super Hero Active Yes No")]

public bool SuperHeroActiveYesNo {
get {return _superHeroActiveYesNo;}
set{ _superHeroActiveYesNo = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public SuperHero():base()
    {
    _superHeroId = 0;
_superHeroUserInfoStatusID = 0;
_superHeroUserInfoCompanyID = 0;
_superHero_name = string.Empty;
_full_name = string.Empty;
_gender_id = 0;
_eye_colour_id = 0;
_hair_colour_id = 0;
_skin_colour_id = 0;
_race_id = 0;
_publisher_id = 0;
_alignment_id = 0;
_height_cm = 0;
_weight_kg = 0;
_superHeroActiveYesNo = false;

    }
    #endregion

    }
    }
  

    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    public partial class SuperHeroApprove : BaseObject
    {
    #region Properties
    private int _superHeroApproveID;
/// <summary>
///SuperHeroApproveID
/// </summary>
[ScaffoldColumn(false)]
[DisplayName("Super Hero Approve ID")]

public int SuperHeroApproveID {
get {return _superHeroApproveID;}
set{ _superHeroApproveID = value;}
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

private int _userInfoID;
/// <summary>
///UserInfoID
/// </summary>
[Required(ErrorMessage = "This User Info ID is required.")]
[DisplayName("User Info ID")]
[Range(1, int.MaxValue, ErrorMessage="User Info ID cannot be zero.")]
[DisplayFormat(DataFormatString = "{0:d}")]
public int UserInfoID {
get {return _userInfoID;}
set{ _userInfoID = value;}
}

private string _userInfoJobTitle;
/// <summary>
///UserInfoJobTitle
/// </summary>
[Required(ErrorMessage = "This User Info Job Title is required.")]
[DisplayName("User Info Job Title")]
[DataType(DataType.Text)]
[StringLength(50, MinimumLength = 1, ErrorMessage="User Info Job Title cannot be null or empty or only have white space or 50 characters maximum.")]
public string UserInfoJobTitle {
get {return _userInfoJobTitle;}
set{ _userInfoJobTitle = value;}
}


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public SuperHeroApprove():base()
    {
    _superHeroApproveID = 0;
_superHeroId = 0;
_userInfoID = 0;
_userInfoJobTitle = string.Empty;

    }
    #endregion

    }
    }
  
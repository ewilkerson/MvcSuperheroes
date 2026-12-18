
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcSuperheroes.Models;

    namespace MvcSuperheroes.Web.Areas.Admin.Models
    {
    public partial class SuperPowerViewModel
    {
    #region Properties
    private int _superPowerId;
/// <summary>
///SuperPowerId
/// </summary>
[HiddenInput(DisplayValue = false)]
[DisplayName("Super Power Id")]

public int SuperPowerId {
get {return _superPowerId;}
set{ _superPowerId = value;}
}

private string _power_name;
/// <summary>
///Power_name
/// </summary>
[Required(ErrorMessage = "This Power name is required.")]
[DisplayName("Power name")]
[DataType(DataType.MultilineText)]
[StringLength(200, MinimumLength = 1, ErrorMessage="Power name cannot be null or empty or only have white space or 200 characters maximum.")]
public string Power_name {
get {return _power_name;}
set{ _power_name = value;}
}

private bool _superPowerActiveYesNo;
/// <summary>
///SuperPowerActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Super Power Active Yes No is required.")]
[DisplayName("Super Power Active Yes No")]

public bool SuperPowerActiveYesNo {
get {return _superPowerActiveYesNo;}
set{ _superPowerActiveYesNo = value;}
}



    public string UserInfoCompanyIDString { get; set; }

    #endregion

    }
    }
  
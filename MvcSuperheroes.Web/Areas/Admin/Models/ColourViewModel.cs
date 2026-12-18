
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcSuperheroes.Models;

    namespace MvcSuperheroes.Web.Areas.Admin.Models
    {
    public partial class ColourViewModel
    {
    #region Properties
    private int _colourId;
/// <summary>
///ColourId
/// </summary>
[HiddenInput(DisplayValue = false)]
[DisplayName("Colour Id")]

public int ColourId {
get {return _colourId;}
set{ _colourId = value;}
}

private string _colourName;
/// <summary>
///ColourName
/// </summary>
[Required(ErrorMessage = "This Colour Name is required.")]
[DisplayName("Colour Name")]
[DataType(DataType.Text)]
[StringLength(20, MinimumLength = 1, ErrorMessage="Colour Name cannot be null or empty or only have white space or 20 characters maximum.")]
public string ColourName {
get {return _colourName;}
set{ _colourName = value;}
}

private bool _colourActiveYesNo;
/// <summary>
///ColourActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Colour Active Yes No is required.")]
[DisplayName("Colour Active Yes No")]

public bool ColourActiveYesNo {
get {return _colourActiveYesNo;}
set{ _colourActiveYesNo = value;}
}



    public string UserInfoCompanyIDString { get; set; }

    #endregion

    }
    }
  
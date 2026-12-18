
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcSuperheroes.Models;

    namespace MvcSuperheroes.Web.Areas.Admin.Models
    {
    public partial class AlignmentViewModel
    {
    #region Properties
    private int _alignmentId;
/// <summary>
///AlignmentId
/// </summary>
[HiddenInput(DisplayValue = false)]
[DisplayName("Alignment Id")]

public int AlignmentId {
get {return _alignmentId;}
set{ _alignmentId = value;}
}

private string _alignmentName;
/// <summary>
///AlignmentName
/// </summary>
[Required(ErrorMessage = "This Alignment Name is required.")]
[DisplayName("Alignment Name")]
[DataType(DataType.Text)]
[StringLength(10, MinimumLength = 1, ErrorMessage="Alignment Name cannot be null or empty or only have white space or 10 characters maximum.")]
public string AlignmentName {
get {return _alignmentName;}
set{ _alignmentName = value;}
}

private bool _alignmentActiveYesNo;
/// <summary>
///AlignmentActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Alignment Active Yes No is required.")]
[DisplayName("Alignment Active Yes No")]

public bool AlignmentActiveYesNo {
get {return _alignmentActiveYesNo;}
set{ _alignmentActiveYesNo = value;}
}



    public string UserInfoCompanyIDString { get; set; }

    #endregion

    }
    }
  

    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;
    using System.Web.Mvc;
    using MvcSuperheroes.Models;

    namespace MvcSuperheroes.Web.Areas.Admin.Models
    {
    public partial class AttributeViewModel
    {
    #region Properties
    private int _attributeId;
/// <summary>
///AttributeId
/// </summary>
[HiddenInput(DisplayValue = false)]
[DisplayName("Attribute Id")]

public int AttributeId {
get {return _attributeId;}
set{ _attributeId = value;}
}

private string _attributeName;
/// <summary>
///AttributeName
/// </summary>
[Required(ErrorMessage = "This Attribute Name is required.")]
[DisplayName("Attribute Name")]
[DataType(DataType.MultilineText)]
[StringLength(200, MinimumLength = 1, ErrorMessage="Attribute Name cannot be null or empty or only have white space or 200 characters maximum.")]
public string AttributeName {
get {return _attributeName;}
set{ _attributeName = value;}
}

private bool _attributeActiveYesNo;
/// <summary>
///AttributeActiveYesNo
/// </summary>
[Required(ErrorMessage = "This Attribute Active Yes No is required.")]
[DisplayName("Attribute Active Yes No")]

public bool AttributeActiveYesNo {
get {return _attributeActiveYesNo;}
set{ _attributeActiveYesNo = value;}
}



    public string UserInfoCompanyIDString { get; set; }

    #endregion

    }
    }
  
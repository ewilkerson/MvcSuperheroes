
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    public partial class Attribute : BaseObject
    {
    #region Properties
    private int _attributeId;
/// <summary>
///AttributeId
/// </summary>
[ScaffoldColumn(false)]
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


    #endregion

    #region Constants
    
    #endregion

    #region Instance Methods
    public Attribute():base()
    {
    _attributeId = 0;
_attributeName = string.Empty;
_attributeActiveYesNo = false;

    }
    #endregion

    }
    }
  
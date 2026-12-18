
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("AttributeXml")]
    public partial class AttributeXml
    {

    #region AttributesXml

    [XmlArray("AttributeLists")]
    [XmlArrayItem("Attribute")]
    public List<Attribute> AttributeLists;

    public AttributeXml()
    {
    AttributeLists = new List<Attribute>();
    }
    #endregion
    }
    }
  
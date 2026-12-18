
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("HeroAttributeXml")]
    public partial class HeroAttributeXml
    {

    #region HeroAttributesXml

    [XmlArray("HeroAttributeLists")]
    [XmlArrayItem("HeroAttribute")]
    public List<HeroAttribute> HeroAttributeLists;

    public HeroAttributeXml()
    {
    HeroAttributeLists = new List<HeroAttribute>();
    }
    #endregion
    }
    }
  
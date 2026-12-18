
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("SuperHeroApproveXml")]
    public partial class SuperHeroApproveXml
    {

    #region SuperHeroApprovesXml

    [XmlArray("SuperHeroApproveLists")]
    [XmlArrayItem("SuperHeroApprove")]
    public List<SuperHeroApprove> SuperHeroApproveLists;

    public SuperHeroApproveXml()
    {
    SuperHeroApproveLists = new List<SuperHeroApprove>();
    }
    #endregion
    }
    }
  
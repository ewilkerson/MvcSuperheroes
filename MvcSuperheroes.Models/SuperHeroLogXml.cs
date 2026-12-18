
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("SuperHeroLogXml")]
    public partial class SuperHeroLogXml
    {

    #region SuperHeroLogsXml

    [XmlArray("SuperHeroLogLists")]
    [XmlArrayItem("SuperHeroLog")]
    public List<SuperHeroLog> SuperHeroLogLists;

    public SuperHeroLogXml()
    {
    SuperHeroLogLists = new List<SuperHeroLog>();
    }
    #endregion
    }
    }
  
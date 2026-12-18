
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("SuperHeroXml")]
    public partial class SuperHeroXml
    {

    #region SuperHerosXml

    [XmlArray("SuperHeroLists")]
    [XmlArrayItem("SuperHero")]
    public List<SuperHero> SuperHeroLists;

    public SuperHeroXml()
    {
    SuperHeroLists = new List<SuperHero>();
    }
    #endregion
    }
    }
  
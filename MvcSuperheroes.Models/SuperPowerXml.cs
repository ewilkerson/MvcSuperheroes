
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("SuperPowerXml")]
    public partial class SuperPowerXml
    {

    #region SuperPowersXml

    [XmlArray("SuperPowerLists")]
    [XmlArrayItem("SuperPower")]
    public List<SuperPower> SuperPowerLists;

    public SuperPowerXml()
    {
    SuperPowerLists = new List<SuperPower>();
    }
    #endregion
    }
    }
  
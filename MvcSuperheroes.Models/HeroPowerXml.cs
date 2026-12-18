
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("HeroPowerXml")]
    public partial class HeroPowerXml
    {

    #region HeroPowersXml

    [XmlArray("HeroPowerLists")]
    [XmlArrayItem("HeroPower")]
    public List<HeroPower> HeroPowerLists;

    public HeroPowerXml()
    {
    HeroPowerLists = new List<HeroPower>();
    }
    #endregion
    }
    }
  
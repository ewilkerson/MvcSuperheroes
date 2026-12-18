
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("RaceXml")]
    public partial class RaceXml
    {

    #region RacesXml

    [XmlArray("RaceLists")]
    [XmlArrayItem("Race")]
    public List<Race> RaceLists;

    public RaceXml()
    {
    RaceLists = new List<Race>();
    }
    #endregion
    }
    }
  
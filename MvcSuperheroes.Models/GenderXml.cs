
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("GenderXml")]
    public partial class GenderXml
    {

    #region GendersXml

    [XmlArray("GenderLists")]
    [XmlArrayItem("Gender")]
    public List<Gender> GenderLists;

    public GenderXml()
    {
    GenderLists = new List<Gender>();
    }
    #endregion
    }
    }
  
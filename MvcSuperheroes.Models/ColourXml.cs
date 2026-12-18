
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("ColourXml")]
    public partial class ColourXml
    {

    #region ColoursXml

    [XmlArray("ColourLists")]
    [XmlArrayItem("Colour")]
    public List<Colour> ColourLists;

    public ColourXml()
    {
    ColourLists = new List<Colour>();
    }
    #endregion
    }
    }
  
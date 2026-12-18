
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("AlignmentXml")]
    public partial class AlignmentXml
    {

    #region AlignmentsXml

    [XmlArray("AlignmentLists")]
    [XmlArrayItem("Alignment")]
    public List<Alignment> AlignmentLists;

    public AlignmentXml()
    {
    AlignmentLists = new List<Alignment>();
    }
    #endregion
    }
    }
  
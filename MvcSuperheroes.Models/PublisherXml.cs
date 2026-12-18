
    using System;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using System.Xml.Serialization;

    namespace MvcSuperheroes.Models
    {
    [XmlRoot("PublisherXml")]
    public partial class PublisherXml
    {

    #region PublishersXml

    [XmlArray("PublisherLists")]
    [XmlArrayItem("Publisher")]
    public List<Publisher> PublisherLists;

    public PublisherXml()
    {
    PublisherLists = new List<Publisher>();
    }
    #endregion
    }
    }
  
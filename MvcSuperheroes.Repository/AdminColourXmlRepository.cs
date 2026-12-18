
    using System;
    using System.Collections.Generic;
    using System.Data;
    using Dapper;
    using System.IO;
    using System.Web;
    using System.Xml.Serialization;
    using System.Linq;
    using MvcSuperheroes.Models;
    using MvcSuperheroes.Models.Interface;

    namespace MvcSuperheroes.Repository
    {

    
    public partial class AdminColourXmlRepository : SerializeDeserializeXmlRepository, IColourRepository
    {

    #region AdminColourXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlColour;

    public AdminColourXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlColour = xmlFolder + "\\ColourXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlColour))
    {
    File.WriteAllText(xmlColour, "<?xml version=\"1.0\" encoding=\"utf-8\"?><ColourXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><ColourLists></ColourLists></ColourXml>");
    }


    }

    public IEnumerable<Colour> GetColours()
    {
    List<Colour> colourLists = new List<Colour>();

    try
    {
    ColourXml colourXml = XmlDeserialize<ColourXml>(xmlColour);
    colourLists = colourXml.ColourLists;
    colourLists.Sort((u1, u2) => u1.ColourId.CompareTo(u2.ColourId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return colourLists;
    }

    public Colour GetColourById(int colourId)
    {
    Colour colour = new Colour();

    try
    {

    if(colourId != 0)
    {

    List<Colour> colourLists = new List<Colour>();

    ColourXml colourXml = XmlDeserialize<ColourXml>(xmlColour);
    colourLists = colourXml.ColourLists.Where(a => a.ColourId == colourId).ToList();
    colourLists.Sort((u1, u2) => u1.ColourId.CompareTo(u2.ColourId));
    colour = colourLists.FirstOrDefault();

    }
    else
    {
    colour.ErrID = 1;
    colour.ErrText = "colourId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(colour);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return colour;
    }

    public Colour InsertColour(Colour colour)
    {

    try
    {
    if(colour != null)
    {
    if(colour.ColourId != 0)
    {

    ColourXml colourXml = XmlDeserialize<ColourXml>(xmlColour);

    if (colourXml.ColourLists == null)
    {
    colourXml.ColourLists = new List<Colour>();
    }

    colourXml.ColourLists.Sort((u1, u2) => u1.ColourId.CompareTo(u2.ColourId));
    colour.ColourId = colourXml.ColourLists.Count == 0 ? 1 : colourXml.ColourLists.Max(x => x.ColourId) + 1;
    colourXml.ColourLists.Add(colour);
    XmlSerialize(colourXml, xmlColour);

    }
    else
    {
    colour.ErrID = 1;
    colour.ErrText = "ColourId cannot be zero.";
    }

    }
    else
    {
    colour = new Colour(){
    ErrID = 1,
    ErrText = "Colour cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(colour);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return colour;
    }

    public Colour UpdateColour(Colour colour)
    {

    try
    {
    if(colour != null)
    {
    if(colour.ColourId != 0)
    {

    ColourXml colourXml = XmlDeserialize<ColourXml>(xmlColour);

    if (colourXml.ColourLists == null)
    {
    colourXml.ColourLists = new List<Colour>();
    }

    foreach (Colour _colour in colourXml.ColourLists)
    {
    if (_colour.ColourId == colour.ColourId)
    {
    _colour.ColourName = colour.ColourName;
_colour.ColourActiveYesNo = colour.ColourActiveYesNo;

    _colour.UpdateUserName = colour.UpdateUserName;
    _colour.UpdateFullName = colour.UpdateFullName;
    _colour.UpdateDate = colour.UpdateDate;
    XmlSerialize(colourXml, xmlColour);
    break;
    }
    }

    }
    else
    {
    colour.ErrID = 1;
    colour.ErrText = "ColourId cannot be zero.";
    }

    }
    else
    {
    colour = new Colour(){
    ErrID = 1,
    ErrText = "Colour cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(colour);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return colour;
    }

    public Colour DeleteColour(int colourId, Colour colour)
    {

    try
    {

    if(colour != null)
    {
    if(colourId != 0)
    {

    ColourXml colourXml = XmlDeserialize<ColourXml>(xmlColour);

    if (colourXml.ColourLists == null)
    {
    colourXml.ColourLists = new List<Colour>();
    }

    colourXml.ColourLists.RemoveAll(x => x.ColourId == colourId);
    XmlSerialize(colourXml, xmlColour);

    colour.DeleteTrueFalse = true;

    }
    else
    {
    colour.ErrID = 1;
    colour.ErrText = "colourId cannot be zero.";
    }
    }
    else
    {
    colour = new Colour(){
    ErrID = 1,
    ErrText = "Colour cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(colour);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return colour;
    }

    private void XmlErrors(Colour colour)
    {
    colour.ErrID = 1;
    colour.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  
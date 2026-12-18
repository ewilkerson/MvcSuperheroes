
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

    
    public partial class AdminAlignmentXmlRepository : SerializeDeserializeXmlRepository, IAlignmentRepository
    {

    #region AdminAlignmentXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlAlignment;

    public AdminAlignmentXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlAlignment = xmlFolder + "\\AlignmentXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlAlignment))
    {
    File.WriteAllText(xmlAlignment, "<?xml version=\"1.0\" encoding=\"utf-8\"?><AlignmentXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><AlignmentLists></AlignmentLists></AlignmentXml>");
    }


    }

    public IEnumerable<Alignment> GetAlignments()
    {
    List<Alignment> alignmentLists = new List<Alignment>();

    try
    {
    AlignmentXml alignmentXml = XmlDeserialize<AlignmentXml>(xmlAlignment);
    alignmentLists = alignmentXml.AlignmentLists;
    alignmentLists.Sort((u1, u2) => u1.AlignmentId.CompareTo(u2.AlignmentId));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return alignmentLists;
    }

    public Alignment GetAlignmentById(int alignmentId)
    {
    Alignment alignment = new Alignment();

    try
    {

    if(alignmentId != 0)
    {

    List<Alignment> alignmentLists = new List<Alignment>();

    AlignmentXml alignmentXml = XmlDeserialize<AlignmentXml>(xmlAlignment);
    alignmentLists = alignmentXml.AlignmentLists.Where(a => a.AlignmentId == alignmentId).ToList();
    alignmentLists.Sort((u1, u2) => u1.AlignmentId.CompareTo(u2.AlignmentId));
    alignment = alignmentLists.FirstOrDefault();

    }
    else
    {
    alignment.ErrID = 1;
    alignment.ErrText = "alignmentId cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(alignment);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return alignment;
    }

    public Alignment InsertAlignment(Alignment alignment)
    {

    try
    {
    if(alignment != null)
    {
    if(alignment.AlignmentId != 0)
    {

    AlignmentXml alignmentXml = XmlDeserialize<AlignmentXml>(xmlAlignment);

    if (alignmentXml.AlignmentLists == null)
    {
    alignmentXml.AlignmentLists = new List<Alignment>();
    }

    alignmentXml.AlignmentLists.Sort((u1, u2) => u1.AlignmentId.CompareTo(u2.AlignmentId));
    alignment.AlignmentId = alignmentXml.AlignmentLists.Count == 0 ? 1 : alignmentXml.AlignmentLists.Max(x => x.AlignmentId) + 1;
    alignmentXml.AlignmentLists.Add(alignment);
    XmlSerialize(alignmentXml, xmlAlignment);

    }
    else
    {
    alignment.ErrID = 1;
    alignment.ErrText = "AlignmentId cannot be zero.";
    }

    }
    else
    {
    alignment = new Alignment(){
    ErrID = 1,
    ErrText = "Alignment cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(alignment);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return alignment;
    }

    public Alignment UpdateAlignment(Alignment alignment)
    {

    try
    {
    if(alignment != null)
    {
    if(alignment.AlignmentId != 0)
    {

    AlignmentXml alignmentXml = XmlDeserialize<AlignmentXml>(xmlAlignment);

    if (alignmentXml.AlignmentLists == null)
    {
    alignmentXml.AlignmentLists = new List<Alignment>();
    }

    foreach (Alignment _alignment in alignmentXml.AlignmentLists)
    {
    if (_alignment.AlignmentId == alignment.AlignmentId)
    {
    _alignment.AlignmentName = alignment.AlignmentName;
_alignment.AlignmentActiveYesNo = alignment.AlignmentActiveYesNo;

    _alignment.UpdateUserName = alignment.UpdateUserName;
    _alignment.UpdateFullName = alignment.UpdateFullName;
    _alignment.UpdateDate = alignment.UpdateDate;
    XmlSerialize(alignmentXml, xmlAlignment);
    break;
    }
    }

    }
    else
    {
    alignment.ErrID = 1;
    alignment.ErrText = "AlignmentId cannot be zero.";
    }

    }
    else
    {
    alignment = new Alignment(){
    ErrID = 1,
    ErrText = "Alignment cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(alignment);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return alignment;
    }

    public Alignment DeleteAlignment(int alignmentId, Alignment alignment)
    {

    try
    {

    if(alignment != null)
    {
    if(alignmentId != 0)
    {

    AlignmentXml alignmentXml = XmlDeserialize<AlignmentXml>(xmlAlignment);

    if (alignmentXml.AlignmentLists == null)
    {
    alignmentXml.AlignmentLists = new List<Alignment>();
    }

    alignmentXml.AlignmentLists.RemoveAll(x => x.AlignmentId == alignmentId);
    XmlSerialize(alignmentXml, xmlAlignment);

    alignment.DeleteTrueFalse = true;

    }
    else
    {
    alignment.ErrID = 1;
    alignment.ErrText = "alignmentId cannot be zero.";
    }
    }
    else
    {
    alignment = new Alignment(){
    ErrID = 1,
    ErrText = "Alignment cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(alignment);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return alignment;
    }

    private void XmlErrors(Alignment alignment)
    {
    alignment.ErrID = 1;
    alignment.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  
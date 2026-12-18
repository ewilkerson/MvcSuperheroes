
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

    
    public partial class AdminSuperHeroLogXmlRepository : SerializeDeserializeXmlRepository, ISuperHeroLogRepository
    {

    #region AdminSuperHeroLogXmlRepository

    private readonly string urlMapPath = HttpContext.Current.Server.MapPath("~");
    private string xmlSuperHeroLog;

    public AdminSuperHeroLogXmlRepository()
    {
    string xmlFolder = urlMapPath + "\\Xml";
    xmlSuperHeroLog = xmlFolder + "\\SuperHeroLogXml.xml";

    if (!Directory.Exists(xmlFolder))
    Directory.CreateDirectory(xmlFolder);

    if (!File.Exists(xmlSuperHeroLog))
    {
    File.WriteAllText(xmlSuperHeroLog, "<?xml version=\"1.0\" encoding=\"utf-8\"?><SuperHeroLogXml xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" ><SuperHeroLogLists></SuperHeroLogLists></SuperHeroLogXml>");
    }


    }

    public IEnumerable<SuperHeroLog> GetSuperHeroLogs()
    {
    List<SuperHeroLog> superHeroLogLists = new List<SuperHeroLog>();

    try
    {
    SuperHeroLogXml superHeroLogXml = XmlDeserialize<SuperHeroLogXml>(xmlSuperHeroLog);
    superHeroLogLists = superHeroLogXml.SuperHeroLogLists;
    superHeroLogLists.Sort((u1, u2) => u1.SuperHeroLogID.CompareTo(u2.SuperHeroLogID));
    }
    catch (Exception exception)
    {
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroLogLists;
    }

    public SuperHeroLog GetSuperHeroLogById(int superHeroLogID)
    {
    SuperHeroLog superHeroLog = new SuperHeroLog();

    try
    {

    if(superHeroLogID != 0)
    {

    List<SuperHeroLog> superHeroLogLists = new List<SuperHeroLog>();

    SuperHeroLogXml superHeroLogXml = XmlDeserialize<SuperHeroLogXml>(xmlSuperHeroLog);
    superHeroLogLists = superHeroLogXml.SuperHeroLogLists.Where(a => a.SuperHeroLogID == superHeroLogID).ToList();
    superHeroLogLists.Sort((u1, u2) => u1.SuperHeroLogID.CompareTo(u2.SuperHeroLogID));
    superHeroLog = superHeroLogLists.FirstOrDefault();

    }
    else
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "superHeroLogID cannot be zero.";
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superHeroLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroLog;
    }

    public SuperHeroLog InsertSuperHeroLog(SuperHeroLog superHeroLog)
    {

    try
    {
    if(superHeroLog != null)
    {
    if(superHeroLog.SuperHeroLogID != 0)
    {

    SuperHeroLogXml superHeroLogXml = XmlDeserialize<SuperHeroLogXml>(xmlSuperHeroLog);

    if (superHeroLogXml.SuperHeroLogLists == null)
    {
    superHeroLogXml.SuperHeroLogLists = new List<SuperHeroLog>();
    }

    superHeroLogXml.SuperHeroLogLists.Sort((u1, u2) => u1.SuperHeroLogID.CompareTo(u2.SuperHeroLogID));
    superHeroLog.SuperHeroLogID = superHeroLogXml.SuperHeroLogLists.Count == 0 ? 1 : superHeroLogXml.SuperHeroLogLists.Max(x => x.SuperHeroLogID) + 1;
    superHeroLogXml.SuperHeroLogLists.Add(superHeroLog);
    XmlSerialize(superHeroLogXml, xmlSuperHeroLog);

    }
    else
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "SuperHeroLogID cannot be zero.";
    }

    }
    else
    {
    superHeroLog = new SuperHeroLog(){
    ErrID = 1,
    ErrText = "SuperHeroLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superHeroLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroLog;
    }

    public SuperHeroLog UpdateSuperHeroLog(SuperHeroLog superHeroLog)
    {

    try
    {
    if(superHeroLog != null)
    {
    if(superHeroLog.SuperHeroLogID != 0)
    {

    SuperHeroLogXml superHeroLogXml = XmlDeserialize<SuperHeroLogXml>(xmlSuperHeroLog);

    if (superHeroLogXml.SuperHeroLogLists == null)
    {
    superHeroLogXml.SuperHeroLogLists = new List<SuperHeroLog>();
    }

    foreach (SuperHeroLog _superHeroLog in superHeroLogXml.SuperHeroLogLists)
    {
    if (_superHeroLog.SuperHeroLogID == superHeroLog.SuperHeroLogID)
    {
    _superHeroLog.SuperHeroId = superHeroLog.SuperHeroId;
_superHeroLog.LogMessage = superHeroLog.LogMessage;

    _superHeroLog.UpdateUserName = superHeroLog.UpdateUserName;
    _superHeroLog.UpdateFullName = superHeroLog.UpdateFullName;
    _superHeroLog.UpdateDate = superHeroLog.UpdateDate;
    XmlSerialize(superHeroLogXml, xmlSuperHeroLog);
    break;
    }
    }

    }
    else
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "SuperHeroLogID cannot be zero.";
    }

    }
    else
    {
    superHeroLog = new SuperHeroLog(){
    ErrID = 1,
    ErrText = "SuperHeroLog cannot be null."
    };
    }


    }
    catch (Exception exception)
    {
    XmlErrors(superHeroLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroLog;
    }

    public SuperHeroLog DeleteSuperHeroLog(int superHeroLogID, SuperHeroLog superHeroLog)
    {

    try
    {

    if(superHeroLog != null)
    {
    if(superHeroLogID != 0)
    {

    SuperHeroLogXml superHeroLogXml = XmlDeserialize<SuperHeroLogXml>(xmlSuperHeroLog);

    if (superHeroLogXml.SuperHeroLogLists == null)
    {
    superHeroLogXml.SuperHeroLogLists = new List<SuperHeroLog>();
    }

    superHeroLogXml.SuperHeroLogLists.RemoveAll(x => x.SuperHeroLogID == superHeroLogID);
    XmlSerialize(superHeroLogXml, xmlSuperHeroLog);

    superHeroLog.DeleteTrueFalse = true;

    }
    else
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "superHeroLogID cannot be zero.";
    }
    }
    else
    {
    superHeroLog = new SuperHeroLog(){
    ErrID = 1,
    ErrText = "SuperHeroLog cannot be null."
    };
    }

    }
    catch (Exception exception)
    {
    XmlErrors(superHeroLog);
    Log4ExceptionConnDb.ExXml(exception);
    }

    return superHeroLog;
    }

    private void XmlErrors(SuperHeroLog superHeroLog)
    {
    superHeroLog.ErrID = 1;
    superHeroLog.ErrText = "Unable to save changes. Try again, and if the problem persists see your system administrator.";
    }
    #endregion
    }
  

    }
  